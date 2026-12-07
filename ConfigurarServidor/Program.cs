using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace ConfigurarServidor;

internal static class Program
{
    /// <summary>
    /// Sin argumentos abre la ventana de configuración. Con <c>--produccion</c>, <c>--pruebas</c> u <c>--original</c>
    /// aplica el entorno en silencio (útil para despliegues masivos) y termina con código 0 (correcto) o 1 (error).
    /// </summary>
    [STAThread]
    private static int Main(string[] args)
    {
        string modo = args.Length > 0 ? args[0].Trim().TrimStart('-', '/').ToLowerInvariant() : string.Empty;
        if (modo is "produccion" or "pruebas" or "original")
        {
            return AplicarSilencioso(modo);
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
                var sb = new SqlConnectionStringBuilder(ConfigStore.Leer())
                {
                    InitialCatalog = modo == "produccion" ? ConfigStore.CatalogoProduccion : ConfigStore.CatalogoPruebas
                };
                cadena = sb.ConnectionString;
            }
            ConfigStore.Guardar(cadena);
            return 0;
        }
        catch (Exception)
        {
            return 1;
        }
    }
}
