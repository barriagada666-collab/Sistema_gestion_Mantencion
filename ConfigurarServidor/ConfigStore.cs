using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace ConfigurarServidor;

/// <summary>
/// Lectura y escritura de la cadena de conexión cifrada con Windows DPAPI (mismo formato y ubicación que usa la aplicación).
/// </summary>
internal static class ConfigStore
{
    private const string Prefijo = "DPAPI:";
    private const string ArchivoDpapi = "conexion_servidor.dpapi.cfg";
    private const string ArchivoLegado = "conexion_servidor.cfg";

    internal const string CatalogoProduccion = "mantencion";
    internal const string CatalogoPruebas = "mantencion_debug";

    /// <summary>Servidor por defecto de la organización (apunta a la base de pruebas).</summary>
    internal const string CadenaPredeterminada =
        "Data Source=SrvMagicInfo;Initial Catalog=mantencion_debug;User Id=mantencion;Password=cambiaso;Encrypt=Optional;TrustServerCertificate=True";

    private static string DirBase => AppContext.BaseDirectory;

    private static string DirUsuario => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SistemaMantencion");

    /// <summary>Indica si se ejecuta desde el paquete portable (marcador portable.mode junto al ejecutable).</summary>
    internal static bool EsPortable => File.Exists(Path.Combine(DirBase, "portable.mode"));

    /// <summary>Ruta donde se guarda la configuración según el modo de ejecución.</summary>
    internal static string RutaDestino => Path.Combine(EsPortable ? DirBase : DirUsuario, ArchivoDpapi);

    private static string Cifrar(string textoPlano)
    {
        byte[] cifrado = ProtectedData.Protect(Encoding.UTF8.GetBytes(textoPlano), null, DataProtectionScope.CurrentUser);
        return Prefijo + Convert.ToBase64String(cifrado);
    }

    private static string Descifrar(string contenido)
    {
        string limpio = (contenido ?? string.Empty).Trim().TrimStart('\uFEFF');
        if (limpio.StartsWith(Prefijo, StringComparison.Ordinal))
        {
            byte[] cifrado = Convert.FromBase64String(limpio.Substring(Prefijo.Length).Trim());
            byte[] plano = ProtectedData.Unprotect(cifrado, null, DataProtectionScope.CurrentUser);
            return Encoding.UTF8.GetString(plano).Trim();
        }
        return limpio;
    }

    /// <summary>Normaliza la cadena preservando explícitamente los parámetros TLS definidos por el usuario.</summary>
    internal static SqlConnectionStringBuilder Normalizar(string cadena)
    {
        string raw = cadena ?? string.Empty;
        var sb = new SqlConnectionStringBuilder(raw);
        if (!Regex.IsMatch(raw, @"(?i)(^|;)\s*Encrypt\s*="))
            sb.Encrypt = SqlConnectionEncryptOption.Optional;
        if (!Regex.IsMatch(raw, @"(?i)(^|;)\s*Trust\s*Server\s*Certificate\s*="))
            sb.TrustServerCertificate = true;
        if (string.IsNullOrEmpty(sb.ApplicationName) ||
            sb.ApplicationName == ".Net SqlClient Data Provider" ||
            sb.ApplicationName == "Core Microsoft SqlClient Data Provider")
            sb.ApplicationName = "Sistema de Gestion Mantencion";
        return sb;
    }

    /// <summary>Devuelve la configuración vigente junto con indicador si se halló un archivo existente ilegible/dañado.</summary>
    internal static string LeerConEstado(out bool habiaArchivoIlegible)
    {
        habiaArchivoIlegible = false;
        string[] candidatos = EsPortable
            ? new[] { Path.Combine(DirBase, ArchivoDpapi), Path.Combine(DirUsuario, ArchivoDpapi), Path.Combine(DirBase, ArchivoLegado), Path.Combine(DirUsuario, ArchivoLegado) }
            : new[] { Path.Combine(DirUsuario, ArchivoDpapi), Path.Combine(DirBase, ArchivoDpapi), Path.Combine(DirUsuario, ArchivoLegado), Path.Combine(DirBase, ArchivoLegado) };

        foreach (string ruta in candidatos)
        {
            if (!File.Exists(ruta)) continue;
            try
            {
                string contenido = Descifrar(File.ReadAllText(ruta, Encoding.UTF8));
                if (string.IsNullOrWhiteSpace(contenido))
                {
                    habiaArchivoIlegible = true;
                    continue;
                }
                _ = new SqlConnectionStringBuilder(contenido);
                habiaArchivoIlegible = false;
                return contenido;
            }
            catch (Exception exCfg)
            {
                // Archivo dañado, de otro usuario o formato inválido: registrar advertencia y probar siguiente candidato.
                RegistrarLog("WARN", "No se pudo leer configuración en '" + ruta + "': " + exCfg.Message);
                habiaArchivoIlegible = true;
            }
        }
        return CadenaPredeterminada;
    }

    /// <summary>Devuelve la configuración vigente (o la predeterminada si no existe o está dañada).</summary>
    internal static string Leer() => LeerConEstado(out _);

    private static void RegistrarLog(string severidad, string mensaje)
    {
        try
        {
            string dirLogs = EsPortable
                ? Path.Combine(DirBase, "logs")
                : Path.Combine(DirUsuario, "logs");
            Directory.CreateDirectory(dirLogs);
            string ruta = Path.Combine(dirLogs, $"config_servidor_{DateTime.Now:yyyyMM}.log");
            string linea = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] [{severidad}] {mensaje}{Environment.NewLine}";
            File.AppendAllText(ruta, linea, Encoding.UTF8);
        }
        catch
        {
        }
    }

    /// <summary>Valida, cifra con DPAPI y guarda la configuración (con respaldo de la anterior).</summary>
    internal static void Guardar(string cadena)
    {
        SqlConnectionStringBuilder sb = Normalizar(cadena);
        if (string.IsNullOrWhiteSpace(sb.DataSource))
            throw new InvalidOperationException("La cadena de conexión debe incluir un Servidor / Host válido.");
        if (string.IsNullOrWhiteSpace(sb.InitialCatalog))
            throw new InvalidOperationException("La cadena de conexión debe incluir una Base de Datos / Catálogo válido.");

        string cifrado = Cifrar(sb.ConnectionString);
        string destino = RutaDestino;
        string carpeta = Path.GetDirectoryName(destino);
        if (!string.IsNullOrEmpty(carpeta)) Directory.CreateDirectory(carpeta);
        RegistrarLog("INFO", $"Configuración SQL actualizada: Servidor='{sb.DataSource}', BD='{sb.InitialCatalog}', Timeout={sb.ConnectTimeout}s.");

        if (File.Exists(destino))
        {
            string respaldo = destino + "." + DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + ".bak";
            File.Copy(destino, respaldo, true);
            foreach (string antiguo in Directory.GetFiles(carpeta, Path.GetFileName(destino) + ".*.bak")
                         .Where(p => !p.EndsWith(".original.bak", StringComparison.OrdinalIgnoreCase))
                         .OrderByDescending(File.GetLastWriteTimeUtc).Skip(3))
            {
                try { File.Delete(antiguo); } catch (IOException) { }
            }
        }
        File.WriteAllText(destino, cifrado, Encoding.UTF8);
    }
}
