using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace ConfigurarServidor;

internal static class Program
{
    /// <summary>
    /// Sin argumentos abre la ventana de configuración. Con <c>--produccion</c>, <c>--pruebas</c> u <c>--original</c>
    /// aplica el entorno en silencio (útil para despliegues masivos) y termina con código 0 (correcto) o distinto de 0 (error).
    /// </summary>
    [STAThread]
    private static int Main(string[] args)
    {
        if (args.Length > 0)
        {
            string modo = (args[0] ?? string.Empty).Trim().TrimStart('-', '/').ToLowerInvariant();
            if (args.Length == 1 && modo is "produccion" or "pruebas" or "original")
            {
                return AplicarSilencioso(modo);
            }
            if (args.Length == 1 && modo is "help" or "h" or "?")
            {
                Console.WriteLine("Uso: Configurar Servidor SQL.exe [--produccion | --pruebas | --original]");
                return 0;
            }
            Console.Error.WriteLine($"Parámetro no reconocido: '{string.Join(" ", args)}'. Opciones válidas: --produccion, --pruebas, --original.");
            return 2;
        }

        ApplicationConfiguration.Initialize();
        Application.Run(new FormConfiguracion());
        return 0;
    }

    private static int AplicarSilencioso(string modo)
    {
        try
        {
            string cadena;
            if (modo == "original")
            {
                cadena = ConfigStore.CadenaPredeterminada;
            }
            else
            {
                string vigente = ConfigStore.LeerConEstado(out bool habiaArchivoIlegible);
                if (habiaArchivoIlegible)
                {
                    Console.Error.WriteLine("No se pudo descifrar o validar la configuración existente. Ejecute en modo interactivo o use --original.");
                    return 1;
                }
                var sb = new SqlConnectionStringBuilder(vigente)
                {
                    InitialCatalog = modo == "produccion" ? ConfigStore.CatalogoProduccion : ConfigStore.CatalogoPruebas
                };
                cadena = sb.ConnectionString;
            }
            ConfigStore.Guardar(cadena);
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("Error al aplicar configuración SQL: " + ex.Message);
            return 1;
        }
    }
}
