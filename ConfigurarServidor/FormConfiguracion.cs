using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace ConfigurarServidor;

/// <summary>Ventana compacta para elegir servidor / base de datos y guardarlos cifrados (DPAPI).</summary>
internal sealed class FormConfiguracion : Form
{
    private static readonly Color ColorPrimario = Color.FromArgb(2, 94, 135);
    private static readonly Color ColorTexto = Color.FromArgb(15, 45, 68);

    private readonly List<IDisposable> _recursos = new();
    private Icon _iconoVentana;
    private string _passwordGuardada = string.Empty;

    private readonly TextBox _txtServidor = new();
    private readonly TextBox _txtBase = new();
    private readonly TextBox _txtUsuario = new();
    private readonly TextBox _txtClave = new();
    private readonly CheckBox _chkMostrar = new();
    private readonly NumericUpDown _numTimeout = new();
    private readonly Label _lblEstado = new();
    private readonly Button _btnProduccion = new();
    private readonly Button _btnPruebas = new();
    private readonly Button _btnOriginal = new();
    private readonly Button _btnProbar = new();
    private readonly Button _btnGuardar = new();
    private readonly Button _btnCerrar = new();
    private readonly ToolTip _tip = new();

    internal FormConfiguracion()
    {
        Text = "Configurar Servidor SQL — Sistema de Mantención";
        ClientSize = new Size(560, 450);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Font = CrearFuente("Segoe UI", 9F, FontStyle.Regular);
        BackColor = Color.FromArgb(242, 246, 246);
        AcceptButton = _btnGuardar;
        CancelButton = _btnCerrar;
        _iconoVentana = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        if (_iconoVentana != null) Icon = _iconoVentana;

        ConstruirEncabezado();
        ConstruirCampos();
        ConstruirBotones();
        CargarActual();
    }

    private Font CrearFuente(string familia, float tamano, FontStyle estilo = FontStyle.Regular)
    {
        var f = new Font(familia, tamano, estilo);
        _recursos.Add(f);
        return f;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _tip.Dispose();
            _iconoVentana?.Dispose();
            _iconoVentana = null;
            foreach (IDisposable r in _recursos)
            {
                try { r.Dispose(); } catch { }
            }
            _recursos.Clear();
        }
        base.Dispose(disposing);
    }

    private void ConstruirEncabezado()
    {
        var panel = new Panel { Dock = DockStyle.Top, Height = 68, BackColor = ColorPrimario };
        var titulo = new Label
        {
            Text = "Servidor de Base de Datos — Cambiaso Hnos. S.A.C.",
            ForeColor = Color.White,
            Font = CrearFuente("Segoe UI", 12F, FontStyle.Bold),
            Location = new Point(16, 10),
            AutoSize = true
        };
        string modo = ConfigStore.EsPortable
            ? "Modo portable: la configuración se guarda cifrada junto al ejecutable."
            : "Modo instalado: la configuración se guarda cifrada (DPAPI) en su perfil de usuario.";
        var sub = new Label
        {
            Text = modo,
            ForeColor = Color.FromArgb(224, 244, 246),
            Font = CrearFuente("Segoe UI", 8.5F),
            Location = new Point(17, 38),
            AutoSize = true
        };
        panel.Controls.Add(titulo);
        panel.Controls.Add(sub);
        Controls.Add(panel);
    }

    private void AgregarFila(string etiqueta, Control campo, int y, int ancho)
    {
        Controls.Add(new Label
        {
            Text = etiqueta,
            ForeColor = ColorTexto,
            Font = CrearFuente("Segoe UI", 9F, FontStyle.Bold),
            Location = new Point(20, y + 3),
            Size = new Size(125, 20)
        });
        campo.Location = new Point(150, y);
        campo.Size = new Size(ancho, 24);
        Controls.Add(campo);
    }

    private void ConstruirCampos()
    {
        AgregarFila("Servidor / Host:", _txtServidor, 86, 385);
        AgregarFila("Base de Datos:", _txtBase, 122, 385);
        AgregarFila("Usuario SQL:", _txtUsuario, 158, 385);
        AgregarFila("Contraseña SQL:", _txtClave, 194, 290);
        _txtClave.UseSystemPasswordChar = true;
        _txtClave.PlaceholderText = "(sin cambios — escribir para reemplazar)";

        _chkMostrar.Text = "Mostrar";
        _chkMostrar.Location = new Point(448, 195);
        _chkMostrar.Size = new Size(85, 22);
        _chkMostrar.CheckedChanged += (_, _) => _txtClave.UseSystemPasswordChar = !_chkMostrar.Checked;
        Controls.Add(_chkMostrar);

        _numTimeout.Minimum = 5;
        _numTimeout.Maximum = 120;
        _numTimeout.Value = 15;
        AgregarFila("Timeout (segundos):", _numTimeout, 230, 80);

        Controls.Add(new Label
        {
            Text = "Entorno:",
            ForeColor = ColorTexto,
            Font = CrearFuente("Segoe UI", 9F, FontStyle.Bold),
            Location = new Point(20, 276),
            Size = new Size(125, 20)
        });
        ConfigurarBoton(_btnProduccion, "Producción", 150, 272, 125, false);
        ConfigurarBoton(_btnPruebas, "Pruebas", 281, 272, 125, false);
        ConfigurarBoton(_btnOriginal, "Original", 412, 272, 123, false);
        _tip.SetToolTip(_btnProduccion, "Cargar la base de datos de producción conservando servidor y credenciales");
        _tip.SetToolTip(_btnPruebas, "Cargar la base de datos de pruebas conservando servidor y credenciales");
        _tip.SetToolTip(_btnOriginal, "Restablecer los valores predeterminados de la organización");
        _btnProduccion.Click += (_, _) => CambiarBase(ConfigStore.CatalogoProduccion, "Producción");
        _btnPruebas.Click += (_, _) => CambiarBase(ConfigStore.CatalogoPruebas, "Pruebas");
        _btnOriginal.Click += (_, _) => Cargar(ConfigStore.CadenaPredeterminada, "Valores predeterminados cargados. Presione 'Guardar y Aplicar' para confirmar.");

        _lblEstado.Location = new Point(20, 322);
        _lblEstado.Size = new Size(515, 54);
        _lblEstado.BorderStyle = BorderStyle.FixedSingle;
        _lblEstado.BackColor = Color.White;
        _lblEstado.Padding = new Padding(6, 4, 6, 4);
        _lblEstado.Font = CrearFuente("Segoe UI", 8.75F, FontStyle.Bold);
        _lblEstado.AutoEllipsis = true;
        _lblEstado.UseMnemonic = false;
        _lblEstado.ForeColor = ColorTexto;
        _lblEstado.Text = "Elija el servidor y presione 'Probar Conexión' o 'Guardar y Aplicar'.";
        Controls.Add(_lblEstado);
    }

    private void ConfigurarBoton(Button b, string texto, int x, int y, int ancho, bool principal)
    {
        b.Text = texto;
        b.Location = new Point(x, y);
        b.Size = new Size(ancho, 30);
        b.FlatStyle = FlatStyle.Flat;
        b.UseVisualStyleBackColor = false;
        b.BackColor = principal ? ColorPrimario : Color.White;
        b.ForeColor = principal ? Color.White : ColorTexto;
        b.FlatAppearance.BorderColor = ColorPrimario;
        b.Font = CrearFuente("Segoe UI", 8.75F, principal ? FontStyle.Bold : FontStyle.Regular);
    }

    private void ConstruirBotones()
    {
        ConfigurarBoton(_btnProbar, "Probar Conexión", 20, 396, 150, false);
        ConfigurarBoton(_btnGuardar, "Guardar y Aplicar", 270, 396, 150, true);
        ConfigurarBoton(_btnCerrar, "Cerrar", 426, 396, 109, false);
        _btnProbar.Click += async (_, _) => await ProbarAsync();
        _btnGuardar.Click += (_, _) => Guardar();
        _btnCerrar.Click += (_, _) => Close();
        Controls.Add(_btnProbar);
        Controls.Add(_btnGuardar);
        Controls.Add(_btnCerrar);
    }

    private void CargarActual() => Cargar(ConfigStore.Leer(), null);

    private void Cargar(string cadena, string mensaje)
    {
        var sb = new SqlConnectionStringBuilder(cadena);
        _txtServidor.Text = sb.DataSource;
        _txtBase.Text = sb.InitialCatalog;
        _txtUsuario.Text = sb.UserID;
        _passwordGuardada = sb.Password ?? string.Empty;
        _txtClave.Text = string.Empty;
        _numTimeout.Value = Math.Clamp(sb.ConnectTimeout, (int)_numTimeout.Minimum, (int)_numTimeout.Maximum);
        if (mensaje != null) Estado(mensaje, ColorTexto, Color.FromArgb(224, 244, 246));
    }

    private void CambiarBase(string catalogo, string nombre)
    {
        _txtBase.Text = catalogo;
        Estado($"Entorno {nombre} cargado ('{catalogo}'). Presione 'Probar Conexión' o 'Guardar y Aplicar'.", ColorTexto, Color.FromArgb(224, 244, 246));
    }

    private void Estado(string texto, Color fuente, Color fondo)
    {
        _lblEstado.Text = texto;
        _lblEstado.ForeColor = fuente;
        _lblEstado.BackColor = fondo;
    }

    private string Construir()
    {
        if (string.IsNullOrWhiteSpace(_txtServidor.Text)) throw new InvalidOperationException("Debe indicar el Servidor / Host.");
        if (string.IsNullOrWhiteSpace(_txtBase.Text)) throw new InvalidOperationException("Debe indicar la Base de Datos.");
        string claveEfectiva = !string.IsNullOrEmpty(_txtClave.Text) ? _txtClave.Text : _passwordGuardada;
        var sb = new SqlConnectionStringBuilder
        {
            DataSource = _txtServidor.Text.Trim(),
            InitialCatalog = _txtBase.Text.Trim(),
            UserID = _txtUsuario.Text.Trim(),
            Password = claveEfectiva,
            ConnectTimeout = (int)_numTimeout.Value
        };
        return sb.ConnectionString;
    }

    private void EstablecerControlesOperacion(bool habilitado)
    {
        _txtServidor.Enabled = habilitado;
        _txtBase.Enabled = habilitado;
        _txtUsuario.Enabled = habilitado;
        _txtClave.Enabled = habilitado;
        _chkMostrar.Enabled = habilitado;
        _numTimeout.Enabled = habilitado;
        _btnProduccion.Enabled = habilitado;
        _btnPruebas.Enabled = habilitado;
        _btnOriginal.Enabled = habilitado;
        _btnProbar.Enabled = habilitado;
        _btnGuardar.Enabled = habilitado;
    }

    private async Task ProbarAsync()
    {
        EstablecerControlesOperacion(false);
        Cursor = Cursors.WaitCursor;
        Estado("Probando conexión con el servidor SQL...", Color.FromArgb(146, 64, 14), Color.FromArgb(254, 243, 199));
        try
        {
            SqlConnectionStringBuilder sb = ConfigStore.Normalizar(Construir());
            await Task.Run(() =>
            {
                using var cn = new SqlConnection(sb.ConnectionString);
                cn.Open();
            });
            if (IsDisposed) return;
            Estado($"[OK] Conexión correcta con '{sb.DataSource}' (BD '{sb.InitialCatalog}').", Color.FromArgb(22, 101, 52), Color.FromArgb(220, 252, 231));
        }
        catch (Exception ex)
        {
            if (IsDisposed) return;
            Estado("[ERROR] " + ex.Message, Color.FromArgb(153, 27, 27), Color.FromArgb(254, 226, 226));
        }
        finally
        {
            if (!IsDisposed)
            {
                Cursor = Cursors.Default;
                EstablecerControlesOperacion(true);
            }
        }
    }

    private void Guardar()
    {
        try
        {
            ConfigStore.Guardar(Construir());
            Estado("[OK] Configuración guardada de forma protegida (DPAPI). Si el sistema está abierto, ciérrelo y vuelva a abrirlo.",
                Color.FromArgb(22, 101, 52), Color.FromArgb(220, 252, 231));
            MessageBox.Show(this,
                "La configuración fue guardada de forma protegida (DPAPI).\r\n\r\nSi el Sistema de Mantención está abierto, ciérrelo y vuelva a abrirlo para aplicar el cambio.",
                "Configuración guardada", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            Estado("[ERROR] " + ex.Message, Color.FromArgb(153, 27, 27), Color.FromArgb(254, 226, 226));
            MessageBox.Show(this, ex.Message, "No se pudo guardar", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
