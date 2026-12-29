Imports Microsoft.Data.SqlClient
Imports System.Diagnostics
Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Text
Imports System.Windows.Forms

''' <summary>
''' Sistema centralizado de captura, almacenamiento y traducción amigable de errores.
''' Registra todo fallo en disco para depuración y muestra explicaciones comprensibles al usuario.
''' </summary>
Public NotInheritable Class RegistroErrores

    Private Shared ReadOnly SyncLockObj As New Object()
    Private Shared _ultimoHashError As String = String.Empty
    Private Shared _ultimaExcepcionRef As WeakReference(Of Exception) = Nothing
    Private Shared _ultimaFechaDialogo As DateTime = DateTime.MinValue
    Private Shared _ultimaDepuracionLogs As DateTime = DateTime.MinValue
    Private Shared _ultimoIdCorrelacion As String = String.Empty
    Public Const MaxTamanoLogBytes As Long = 5L * 1024L * 1024L

    Private Sub New()
    End Sub

    Public Shared Function GenerarIdCorrelacion() As String
        Return Guid.NewGuid().ToString("N").Substring(0, 12).ToUpperInvariant()
    End Function

    Public Shared ReadOnly Property UltimoIdCorrelacion As String
        Get
            Return _ultimoIdCorrelacion
        End Get
    End Property

    ''' <summary>
    ''' Carpeta persistente y siempre escribible donde se guardan los registros de depuración.
    ''' </summary>
    Public Shared Function ObtenerCarpetaLogs() As String
        If Utilitarios.EsModoPortable() Then
            Try
                Dim carpetaPortable As String = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs")
                If Not Directory.Exists(carpetaPortable) Then Directory.CreateDirectory(carpetaPortable)
                Return carpetaPortable
            Catch
            End Try
        End If

        Dim baseLocal As String = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)
        If String.IsNullOrWhiteSpace(baseLocal) Then
            baseLocal = AppDomain.CurrentDomain.BaseDirectory
        End If
        Dim carpeta As String = Path.Combine(baseLocal, "SistemaMantencion", "logs")
        Try
            If Not Directory.Exists(carpeta) Then
                Directory.CreateDirectory(carpeta)
            End If
        Catch
            carpeta = Path.Combine(Path.GetTempPath(), "SistemaMantencion_logs")
            Try
                If Not Directory.Exists(carpeta) Then Directory.CreateDirectory(carpeta)
            Catch
            End Try
        End Try
        Return carpeta
    End Function

    ''' <summary>
    ''' Ruta del archivo de registro diario correspondiente a la fecha actual.
    ''' </summary>
    Public Shared Function ObtenerRutaLogActual() As String
        Return Path.Combine(ObtenerCarpetaLogs(), "errores_" & DateTime.Now.ToString("yyyyMMdd") & ".log")
    End Function

    ''' <summary>
    ''' Detecta si la excepción corresponde a un fallo de red, resolución DNS, puerto o instancia SQL Server.
    ''' </summary>
    Public Shared Function EsErrorDeConexionSql(ByVal ex As Exception) As Boolean
        Dim sqlEx As SqlException = BuscarSqlException(ex)
        If sqlEx IsNot Nothing Then
            For Each err As SqlError In sqlEx.Errors
                Select Case err.Number
                    Case -1, -2, 2, 40, 53, 233, 258, 10053, 10054, 10060, 10061, 11001, 11004
                        Return True
                End Select
            Next
        End If

        Dim texto As String = ObtenerMensajesEncadenados(ex).ToLowerInvariant()
        Dim esCadenaInvalida As Boolean = (BuscarExcepcionTipo(Of ArgumentException)(ex) IsNot Nothing OrElse
                                           BuscarExcepcionTipo(Of FormatException)(ex) IsNot Nothing OrElse
                                           BuscarExcepcionTipo(Of System.Security.Cryptography.CryptographicException)(ex) IsNot Nothing) AndAlso
                                          (texto.Contains("initialization string") OrElse
                                           texto.Contains("connectionstring") OrElse
                                           texto.Contains("keyword not supported") OrElse
                                           texto.Contains("cadena de conexión"))
        If esCadenaInvalida Then Return True

        Return texto.Contains("named pipes provider") OrElse
               texto.Contains("tcp provider") OrElse
               texto.Contains("network-related") OrElse
               texto.Contains("server was not found") OrElse
               texto.Contains("could not open a connection") OrElse
               texto.Contains("error: 40") OrElse
               texto.Contains("error: 26") OrElse
               texto.Contains("connection timeout") OrElse
               texto.Contains("timeout expired") OrElse
               texto.Contains("no such host") OrElse
               texto.Contains("connection refused")
    End Function

    Private Shared Function EnumerarExcepciones(ByVal ex As Exception) As List(Of Exception)
        Dim resultado As New List(Of Exception)()
        If ex Is Nothing Then Return resultado
        Dim visitadas As New HashSet(Of Exception)()
        Dim cola As New Queue(Of Exception)()
        cola.Enqueue(ex)
        While cola.Count > 0
            Dim actual As Exception = cola.Dequeue()
            If actual Is Nothing OrElse Not visitadas.Add(actual) Then Continue While
            resultado.Add(actual)
            Dim agg = TryCast(actual, AggregateException)
            If agg IsNot Nothing AndAlso agg.InnerExceptions IsNot Nothing Then
                For Each innerEx As Exception In agg.InnerExceptions
                    If innerEx IsNot Nothing AndAlso Not visitadas.Contains(innerEx) Then
                        cola.Enqueue(innerEx)
                    End If
                Next
            End If
            If actual.InnerException IsNot Nothing AndAlso Not visitadas.Contains(actual.InnerException) Then
                cola.Enqueue(actual.InnerException)
            End If
        End While
        Return resultado
    End Function

    Private Shared Function BuscarExcepcionTipo(Of T As Exception)(ByVal ex As Exception) As T
        For Each actual As Exception In EnumerarExcepciones(ex)
            Dim match = TryCast(actual, T)
            If match IsNot Nothing Then Return match
        Next
        Return Nothing
    End Function

    ''' <summary>
    ''' Guarda el detalle completo del error en disco para depuración y reparación con identificador de correlación.
    ''' Devuelve la ruta real escrita o cadena vacía si no fue posible persistir el archivo.
    ''' </summary>
    Public Shared Function RegistrarError(ByVal ex As Exception, Optional ByVal contexto As String = "General", Optional ByVal detalleExtra As String = "") As String
        Dim rutaLog As String = ObtenerRutaLogActual()
        Dim logEscrito As Boolean = False
        Dim corrId As String = GenerarIdCorrelacion()
        Try
            Dim infoSql As String = ObtenerResumenServidorSeguro()
            Dim usuarioSistema As String = ObtenerUsuarioActivo()
            Dim detalleLimpio As String = SeguridadHelper.OcultarSecretosTexto(detalleExtra)

            Dim sb As New StringBuilder()
            sb.AppendLine("================================================================================")
            sb.AppendFormat("[{0:yyyy-MM-dd HH:mm:ss.fff}] [ERROR] [CORR={1}] Módulo: {2}{3}", DateTime.Now, corrId, If(String.IsNullOrWhiteSpace(contexto), "General", contexto), Environment.NewLine)
            sb.AppendFormat("Equipo: {0} | Usuario SO: {1} | Usuario App: {2}{3}", Environment.MachineName, Environment.UserName, usuarioSistema, Environment.NewLine)
            sb.AppendFormat("SO: {0} | Arq: {1} | .NET: {2}{3}", RuntimeInformation.OSDescription, RuntimeInformation.ProcessArchitecture, Environment.Version, Environment.NewLine)
            sb.AppendFormat("Destino SQL: {0}{1}", infoSql, Environment.NewLine)
            If Not String.IsNullOrWhiteSpace(detalleLimpio) Then
                sb.AppendFormat("Detalle adicional: {0}{1}", detalleLimpio, Environment.NewLine)
            End If

            Dim excepciones As List(Of Exception) = EnumerarExcepciones(ex)
            For nivel As Integer = 0 To excepciones.Count - 1
                Dim actual As Exception = excepciones(nivel)
                Dim prefijo As String = If(nivel = 0, "Excepción", "Excepción Interna #" & nivel.ToString())
                sb.AppendFormat("{0}: {1} (HResult=0x{2:X8}){3}", prefijo, actual.GetType().FullName, actual.HResult, Environment.NewLine)
                sb.AppendFormat("Mensaje: {0}{1}", SeguridadHelper.OcultarSecretosTexto(actual.Message), Environment.NewLine)

                Dim sqlEx = TryCast(actual, SqlException)
                If sqlEx IsNot Nothing Then
                    sb.AppendFormat("SqlException Number={0}, State={1}, Class={2}, Server='{3}', Procedure='{4}', Line={5}{6}",
                                    sqlEx.Number, sqlEx.State, sqlEx.Class, sqlEx.Server, sqlEx.Procedure, sqlEx.LineNumber, Environment.NewLine)
                    For Each err As SqlError In sqlEx.Errors
                        sb.AppendFormat("  -> SqlError #{0}: {1} (Proc: {2}, Línea: {3}){4}", err.Number, err.Message, err.Procedure, err.LineNumber, Environment.NewLine)
                    Next
                End If

                If Not String.IsNullOrWhiteSpace(actual.StackTrace) Then
                    sb.AppendLine("StackTrace:")
                    sb.AppendLine(actual.StackTrace)
                End If
            Next
            sb.AppendLine()

            Dim textoLog As String = sb.ToString()
            SyncLock SyncLockObj
                _ultimoIdCorrelacion = corrId
                Dim depurarAhora As Boolean = (DateTime.UtcNow - _ultimaDepuracionLogs).TotalHours >= 6.0R
                If depurarAhora Then _ultimaDepuracionLogs = DateTime.UtcNow

                RotarArchivoSiExcedeLimite(rutaLog)
                File.AppendAllText(rutaLog, textoLog, Encoding.UTF8)
                logEscrito = True
                If depurarAhora Then
                    DepurarLogsAntiguos(ObtenerCarpetaLogs())
                End If

                ' En modo portable (carpeta ejecutable designada como portable), mantener respaldo junto al exe si es distinto
                If Utilitarios.EsModoPortable() Then
                    Try
                        Dim dirAppLogs As String = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs")
                        Dim rutaAppLog As String = Path.Combine(dirAppLogs, Path.GetFileName(rutaLog))
                        If Not String.Equals(Path.GetFullPath(rutaAppLog), Path.GetFullPath(rutaLog), StringComparison.OrdinalIgnoreCase) Then
                            If Not Directory.Exists(dirAppLogs) Then Directory.CreateDirectory(dirAppLogs)
                            RotarArchivoSiExcedeLimite(rutaAppLog)
                            File.AppendAllText(rutaAppLog, textoLog, Encoding.UTF8)
                            If depurarAhora Then
                                DepurarLogsAntiguos(dirAppLogs)
                            End If
                        End If
                    Catch
                    End Try
                End If
            End SyncLock
        Catch
            logEscrito = False
        End Try
        Return If(logEscrito, rutaLog, String.Empty)
    End Function

    ''' <summary>
    ''' Registra eventos operativos, advertencias y métricas de tiempo de operaciones críticas sin exponer credenciales.
    ''' </summary>
    Public Shared Function RegistrarEvento(ByVal severidad As String,
                                           ByVal modulo As String,
                                           ByVal operacion As String,
                                           ByVal descripcion As String,
                                           Optional ByVal detalleExtra As String = "",
                                           Optional ByVal duracionMs As Long = -1) As String
        Dim corrId As String = GenerarIdCorrelacion()
        Dim rutaLog As String = ObtenerRutaLogActual()
        Try
            Dim sev As String = If(String.IsNullOrWhiteSpace(severidad), "INFO", severidad.Trim().ToUpperInvariant())
            Dim sb As New StringBuilder()
            sb.AppendFormat("[{0:yyyy-MM-dd HH:mm:ss.fff}] [{1}] [CORR={2}] Módulo: {3} | Operación: {4} | Usuario: {5}",
                            DateTime.Now,
                            sev,
                            corrId,
                            If(String.IsNullOrWhiteSpace(modulo), "General", modulo),
                            If(String.IsNullOrWhiteSpace(operacion), "-", operacion),
                            ObtenerUsuarioActivo())
            If duracionMs >= 0 Then
                sb.AppendFormat(" | Tiempo: {0} ms", duracionMs)
            End If
            sb.AppendLine()
            sb.AppendFormat("  Mensaje: {0}{1}", SeguridadHelper.OcultarSecretosTexto(If(descripcion, String.Empty)), Environment.NewLine)
            If Not String.IsNullOrWhiteSpace(detalleExtra) Then
                sb.AppendFormat("  Contexto: {0}{1}", SeguridadHelper.OcultarSecretosTexto(detalleExtra), Environment.NewLine)
            End If

            Dim linea As String = sb.ToString()
            SyncLock SyncLockObj
                _ultimoIdCorrelacion = corrId
                RotarArchivoSiExcedeLimite(rutaLog)
                File.AppendAllText(rutaLog, linea, Encoding.UTF8)
            End SyncLock
        Catch
        End Try
        Return corrId
    End Function

    Public Shared Function RegistrarAdvertencia(ByVal modulo As String, ByVal operacion As String, ByVal descripcion As String, Optional ByVal detalleExtra As String = "") As String
        Return RegistrarEvento("WARN", modulo, operacion, descripcion, detalleExtra)
    End Function

    Public Shared Function RegistrarOperacionCritica(ByVal modulo As String, ByVal operacion As String, ByVal descripcion As String, Optional ByVal duracionMs As Long = -1, Optional ByVal detalleExtra As String = "") As String
        Return RegistrarEvento("AUDIT", modulo, operacion, descripcion, detalleExtra, duracionMs)
    End Function

    ''' <summary>
    ''' Ejecuta una operación SQL idempotente o de lectura con reintento automático ante fallos transitorios de red o bloqueo (deadlock 1205).
    ''' </summary>
    Public Shared Function EjecutarConReintentoSql(Of T)(ByVal accion As Func(Of T), ByVal contexto As String, Optional ByVal maxIntentos As Integer = 3) As T
        If accion Is Nothing Then Throw New ArgumentNullException(NameOf(accion))
        Dim intentosMax As Integer = Math.Max(1, Math.Min(maxIntentos, 5))
        Dim intento As Integer = 0
        While True
            intento += 1
            Try
                Return accion()
            Catch ex As SqlException When intento < intentosMax AndAlso EsErrorTransitorioSql(ex)
                RegistrarAdvertencia(contexto, "ReintentoSQL",
                                     String.Format("Intento {0}/{1} por error SQL transitorio #{2}: {3}", intento, intentosMax, ex.Number, ex.Message))
                System.Threading.Thread.Sleep(150 * intento)
            End Try
        End While
        Return Nothing
    End Function

    Private Shared Function EsErrorTransitorioSql(ByVal ex As SqlException) As Boolean
        If ex Is Nothing Then Return False
        For Each err As SqlError In ex.Errors
            Select Case err.Number
                Case -2, 1205, 10053, 10054, 10060
                    Return True
            End Select
        Next
        Return False
    End Function

    ''' <summary>
    ''' Traduce una excepción técnica a un mensaje claro y entendible en español indicando causa y solución.
    ''' </summary>
    Public Shared Function FormatearMensajeAmigable(ByVal ex As Exception, ByVal contexto As String, ByVal rutaLog As String) As (Titulo As String, Mensaje As String, EsErrorRedSql As Boolean, Icono As MessageBoxIcon)
        Dim servidor As String = "(servidor configurado)"
        Dim baseDatos As String = "(base de datos)"
        Try
            Dim builder = Conexion.ObtenerParametrosActuales()
            If builder IsNot Nothing Then
                If Not String.IsNullOrWhiteSpace(builder.DataSource) Then servidor = builder.DataSource
                If Not String.IsNullOrWhiteSpace(builder.InitialCatalog) Then baseDatos = builder.InitialCatalog
            End If
        Catch
        End Try

        Dim sqlEx As SqlException = BuscarSqlException(ex)
        Dim msgLower As String = ObtenerMensajesEncadenados(ex).ToLowerInvariant()
        Dim esAdmin As Boolean = Usuario.EsAdministrador
        Dim corrAviso As String = If(Not String.IsNullOrWhiteSpace(_ultimoIdCorrelacion),
                                     " [ID: " & _ultimoIdCorrelacion & "]",
                                     String.Empty)
        Dim rutaAviso As String = If(Not String.IsNullOrWhiteSpace(rutaLog),
                                     Environment.NewLine & Environment.NewLine & "Registro guardado para diagnóstico" & corrAviso & ":" & Environment.NewLine & rutaLog,
                                     Environment.NewLine & Environment.NewLine & "No se pudo guardar el archivo de diagnóstico en disco" & corrAviso & ".")
        Dim notaConfig As String = If(Usuario.UsuarioAutenticado AndAlso esAdmin,
                                      "Revise o cambie el servidor/IP en 'Configuración de Servidor SQL'.",
                                      "Contacte a un Administrador o utilice 'Configurar Servidor SQL.exe' en la carpeta del sistema.")

        ' 1. Errores de red / instancia / Named Pipes / Timeout SQL
        If EsErrorDeConexionSql(ex) Then
            Dim esTimeout As Boolean = (sqlEx IsNot Nothing AndAlso sqlEx.Number = -2) OrElse msgLower.Contains("timeout")
            If esTimeout Then
                Dim msgTimeout As String = String.Format(
                    "El servidor de base de datos '{0}' (BD '{1}') tardó demasiado en responder y se agotó el tiempo de espera.{2}{2}" &
                    "¿Por qué ocurre esto?{2}" &
                    "• La red corporativa o VPN está lenta o inestable.{2}" &
                    "• El servidor SQL Server está temporalmente sobrecargado.{2}{2}" &
                    "Qué puede hacer:{2}" &
                    "• Verifique su conexión de red/VPN e intente nuevamente. {3}{4}",
                    servidor, baseDatos, Environment.NewLine, notaConfig, rutaAviso)
                Return ("Tiempo de Espera Agotado (SQL Server)", msgTimeout, True, MessageBoxIcon.Warning)
            End If

            Dim msgRed As String = String.Format(
                "No se pudo conectar con el servidor SQL Server '{0}' (Base de datos: '{1}').{2}{2}" &
                "¿Por qué aparece este mensaje?{2}" &
                "• Su equipo no tiene acceso en este momento a la red interna de la empresa o la VPN está desconectada.{2}" &
                "• El nombre o dirección del servidor '{0}' no responde o no se resuelve en su red.{2}" &
                "• El servicio SQL Server está detenido o el firewall bloquea el puerto 1433.{2}{2}" &
                "¿Cómo solucionarlo?{2}" &
                "• Verifique que esté conectado a la red/VPN corporativa.{2}" &
                "• {3}{4}",
                servidor, baseDatos, Environment.NewLine, notaConfig, rutaAviso)
            Return ("Sin Conexión con SQL Server", msgRed, True, MessageBoxIcon.Warning)
        End If

        ' 2. Otros códigos específicos de SQL Server
        If sqlEx IsNot Nothing Then
            Select Case sqlEx.Number
                Case 18456
                    Return ("Credenciales de Base de Datos Incorrectas",
                            String.Format("El servidor '{0}' rechazó el acceso porque el usuario o contraseña configurados para SQL Server no son válidos.{1}{1}{2}{3}",
                                          servidor, Environment.NewLine, notaConfig, rutaAviso),
                            True, MessageBoxIcon.Error)
                Case 4060
                    Return ("Base de Datos No Disponible",
                            String.Format("Se alcanzó el servidor '{0}', pero no fue posible abrir la base de datos '{1}' (puede no existir o faltarle permisos al usuario SQL).{2}",
                                          servidor, baseDatos, rutaAviso),
                            True, MessageBoxIcon.Error)
                Case 2627, 2601
                    Return ("Registro Duplicado",
                            String.Format("No se pudo guardar en '{0}' porque ya existe un registro con el mismo código o identificador único.{1}",
                                          contexto, rutaAviso),
                            False, MessageBoxIcon.Warning)
                Case 547
                    Return ("Registro en Uso",
                            String.Format("No se pudo completar la operación en '{0}' porque el registro está vinculado a otros datos activos (OTs, máquinas o pautas).{1}",
                                          contexto, rutaAviso),
                            False, MessageBoxIcon.Warning)
                Case 229, 230
                    Return ("Permisos Insuficientes en SQL Server",
                            String.Format("El usuario SQL configurado no tiene permisos suficientes para ejecutar '{0}'.{1}",
                                          contexto, rutaAviso),
                            False, MessageBoxIcon.Error)
                Case 208, 2812
                    Dim detObj As String = If(esAdmin, Environment.NewLine & "Detalle técnico: " & sqlEx.Message, String.Empty)
                    Return ("Objeto de Base de Datos Faltante",
                            String.Format("La base de datos '{0}' no contiene una tabla o procedimiento requerido por '{1}'.{2}{3}",
                                          baseDatos, contexto, detObj, rutaAviso),
                            False, MessageBoxIcon.Error)
                Case Else
                    Dim detSql As String = If(esAdmin, sqlEx.Message, "Consulte el archivo de diagnóstico o contacte al administrador del sistema.")
                    Return ("Error de Base de Datos (" & contexto & ")",
                            String.Format("Ocurrió un problema en la base de datos al ejecutar '{0}':{1}{2}{3}",
                                          contexto, Environment.NewLine, detSql, rutaAviso),
                            False, MessageBoxIcon.Error)
            End Select
        End If

        ' 3. Archivos y permisos
        If TypeOf ex Is UnauthorizedAccessException OrElse TypeOf ex Is IOException Then
            Dim detIo As String = If(esAdmin AndAlso ex IsNot Nothing, Environment.NewLine & Environment.NewLine & "Detalle: " & ex.Message, String.Empty)
            Return ("Error de Acceso a Archivo (" & contexto & ")",
                    String.Format("No se pudo leer o guardar el archivo requerido en '{0}'.{1}" &
                                  "Verifique que el archivo no esté abierto en Excel u otro programa y que cuente con permisos de escritura.{2}{3}",
                                  contexto, Environment.NewLine, detIo, rutaAviso),
                    False, MessageBoxIcon.Warning)
        End If

        ' 4. Excel / COM
        If TypeOf ex Is COMException Then
            Dim detCom As String = If(esAdmin AndAlso ex IsNot Nothing, Environment.NewLine & Environment.NewLine & "Detalle: " & ex.Message, String.Empty)
            Return ("Error de Comunicación con Excel (" & contexto & ")",
                    String.Format("No se pudo completar la automatización con Microsoft Excel en '{0}'.{1}" &
                                  "Cierre ventanas pendientes de Excel e intente nuevamente; el sistema cuenta además con exportación nativa sin Excel.{2}{3}",
                                  contexto, Environment.NewLine, detCom, rutaAviso),
                    False, MessageBoxIcon.Warning)
        End If

        ' 5. Error genérico controlado
        Dim mensajeBase As String = If(esAdmin AndAlso ex IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(ex.Message),
                                       ex.Message,
                                       "Se produjo un error inesperado al procesar la operación. Revise el registro de diagnóstico.")
        Return ("Error en " & If(String.IsNullOrWhiteSpace(contexto), "el Sistema", contexto),
                String.Format("Se produjo un inconveniente en '{0}':{1}{2}{3}", contexto, Environment.NewLine, mensajeBase, rutaAviso),
                False, MessageBoxIcon.Error)
    End Function

    ''' <summary>
    ''' Captura y guarda el error en el archivo de depuración y, si corresponde, muestra un mensaje claro al usuario.
    ''' Si detecta fallo de red SQL y se permite, ofrece abrir el Asistente de Configuración de Servidor SQL.
    ''' </summary>
    Public Shared Function MostrarYRegistrar(ByVal ex As Exception,
                                             Optional ByVal contexto As String = "Operación del Sistema",
                                             Optional ByVal mostrarDialogo As Boolean = True,
                                             Optional ByVal owner As IWin32Window = Nothing,
                                             Optional ByVal permitirAbrirConfigSql As Boolean = True) As Boolean
        Dim rutaLog As String = RegistrarError(ex, contexto)
        If Not mostrarDialogo Then Return EsErrorDeConexionSql(ex)

        Dim diag = FormatearMensajeAmigable(ex, contexto, rutaLog)

        ' Evitar ráfagas o doble captura del mismo error entre ThreadException y MyApplication.UnhandledException
        Dim tipoEx As String = If(ex IsNot Nothing, ex.GetType().FullName, String.Empty)
        Dim msgEx As String = If(ex IsNot Nothing, ex.Message, String.Empty)
        Dim firma As String = tipoEx & "|" & msgEx
        SyncLock SyncLockObj
            Dim prevEx As Exception = Nothing
            Dim mismaInstancia As Boolean = (ex IsNot Nothing AndAlso _ultimaExcepcionRef IsNot Nothing AndAlso
                                             _ultimaExcepcionRef.TryGetTarget(prevEx) AndAlso Object.ReferenceEquals(prevEx, ex))
            If (mismaInstancia OrElse String.Equals(firma, _ultimoHashError, StringComparison.Ordinal)) AndAlso
               (DateTime.UtcNow - _ultimaFechaDialogo).TotalSeconds < 2.0R Then
                Return diag.EsErrorRedSql
            End If
            _ultimoHashError = firma
            _ultimaExcepcionRef = If(ex IsNot Nothing, New WeakReference(Of Exception)(ex), Nothing)
            _ultimaFechaDialogo = DateTime.UtcNow
        End SyncLock

        Dim invokerCtrl As Control = TryCast(owner, Control)
        If invokerCtrl Is Nothing Then
            Try
                For Each openFrm As Form In Application.OpenForms
                    If openFrm IsNot Nothing AndAlso Not openFrm.IsDisposed AndAlso openFrm.IsHandleCreated Then
                        invokerCtrl = openFrm
                        Exit For
                    End If
                Next
            Catch
            End Try
        End If
        If invokerCtrl IsNot Nothing AndAlso invokerCtrl.InvokeRequired Then
            Try
                Return CBool(invokerCtrl.Invoke(New Func(Of Boolean)(Function() MostrarDialogoEnUi(diag, owner, permitirAbrirConfigSql))))
            Catch
                Return diag.EsErrorRedSql
            End Try
        End If

        Return MostrarDialogoEnUi(diag, owner, permitirAbrirConfigSql)
    End Function

    Private Shared Function MostrarDialogoEnUi(ByVal diag As (Titulo As String, Mensaje As String, EsErrorRedSql As Boolean, Icono As MessageBoxIcon),
                                               ByVal owner As IWin32Window,
                                               ByVal permitirAbrirConfigSql As Boolean) As Boolean
        If owner Is Nothing Then
            Try
                Dim activeFrm As Form = Form.ActiveForm
                If activeFrm IsNot Nothing AndAlso Not activeFrm.IsDisposed AndAlso activeFrm.IsHandleCreated AndAlso Not activeFrm.InvokeRequired Then
                    owner = activeFrm
                End If
            Catch
            End Try
        End If

        Dim yaEnConfig As Boolean = False
        Try
            For Each frm As Form In Application.OpenForms
                If TypeOf frm Is FrmConfiguracionServidor AndAlso frm.Visible Then
                    yaEnConfig = True
                    Exit For
                End If
            Next
        Catch
        End Try

        Dim puedeAbrirConfigSql As Boolean = Usuario.UsuarioAutenticado AndAlso Usuario.EsAdministrador
        If diag.EsErrorRedSql AndAlso permitirAbrirConfigSql AndAlso puedeAbrirConfigSql AndAlso Not yaEnConfig Then
            Dim textoPregunta As String = diag.Mensaje & Environment.NewLine & Environment.NewLine &
                                          "¿Desea abrir ahora la ventana 'Configurar Servidor SQL' para revisar o cambiar el host/IP?"
            Dim resp As DialogResult
            If owner IsNot Nothing Then
                resp = MessageBox.Show(owner, textoPregunta, diag.Titulo, MessageBoxButtons.YesNo, diag.Icono)
            Else
                resp = MessageBox.Show(textoPregunta, diag.Titulo, MessageBoxButtons.YesNo, diag.Icono)
            End If

            If resp = DialogResult.Yes Then
                Try
                    Using frmCfg As New FrmConfiguracionServidor()
                        If owner IsNot Nothing Then
                            frmCfg.ShowDialog(owner)
                        Else
                            frmCfg.ShowDialog()
                        End If
                    End Using
                    Conexion.PrecalentarPool()
                Catch exCfg As Exception
                    RegistrarError(exCfg, "Abrir FrmConfiguracionServidor desde error")
                End Try
            End If
        Else
            If owner IsNot Nothing Then
                MessageBox.Show(owner, diag.Mensaje, diag.Titulo, MessageBoxButtons.OK, diag.Icono)
            Else
                MessageBox.Show(diag.Mensaje, diag.Titulo, MessageBoxButtons.OK, diag.Icono)
            End If
        End If

        Return diag.EsErrorRedSql
    End Function

    ''' <summary>
    ''' Abre la carpeta de archivos de registro (.log) en el Explorador de Windows.
    ''' </summary>
    Public Shared Sub AbrirCarpetaLogs()
        Dim carpeta As String = ObtenerCarpetaLogs()
        Try
            Process.Start(New ProcessStartInfo() With {
                .FileName = carpeta,
                .UseShellExecute = True
            })
        Catch ex As Exception
            RegistrarError(ex, "Abrir Carpeta de Logs")
            MessageBox.Show("Los archivos de registro se guardan en:" & Environment.NewLine & carpeta,
                            "Carpeta de Diagnóstico", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End Try
    End Sub

    Private Shared Function BuscarSqlException(ByVal ex As Exception) As SqlException
        Return BuscarExcepcionTipo(Of SqlException)(ex)
    End Function

    Private Shared Function ObtenerMensajesEncadenados(ByVal ex As Exception) As String
        Dim sb As New StringBuilder()
        For Each actual As Exception In EnumerarExcepciones(ex)
            If Not String.IsNullOrEmpty(actual.Message) Then
                sb.AppendLine(actual.Message)
            End If
        Next
        Return sb.ToString()
    End Function

    Private Shared Function ObtenerResumenServidorSeguro() As String
        Try
            Dim b = Conexion.ObtenerParametrosActuales()
            If b IsNot Nothing Then
                Return String.Format("Servidor='{0}', BD='{1}', Timeout={2}s", b.DataSource, b.InitialCatalog, b.ConnectTimeout)
            End If
        Catch
        End Try
        Return "No disponible"
    End Function

    Private Shared Function ObtenerUsuarioActivo() As String
        If Not String.IsNullOrWhiteSpace(Usuario.NombreUsuarioActual) Then
            Return Usuario.NombreUsuarioActual.Trim()
        End If
        Return "(Sin sesión)"
    End Function

    Private Shared Sub RotarArchivoSiExcedeLimite(ByVal rutaLog As String)
        Try
            If String.IsNullOrWhiteSpace(rutaLog) OrElse Not File.Exists(rutaLog) Then Exit Sub
            Dim info As New FileInfo(rutaLog)
            If info.Length >= MaxTamanoLogBytes Then
                Dim dir As String = Path.GetDirectoryName(rutaLog)
                Dim nombreSinExt As String = Path.GetFileNameWithoutExtension(rutaLog)
                Dim archivoRotado As String = Path.Combine(dir, String.Format("{0}_{1:HHmmss}_{2}.log", nombreSinExt, DateTime.Now, Guid.NewGuid().ToString("N").Substring(0, 4)))
                File.Move(rutaLog, archivoRotado)
            End If
        Catch
        End Try
    End Sub

    Private Shared Sub DepurarLogsAntiguos(ByVal carpeta As String)
        Try
            Dim limite As DateTime = DateTime.Now.AddDays(-30)
            For Each archivo As String In Directory.GetFiles(carpeta, "errores_*.log")
                Try
                    If File.GetLastWriteTime(archivo) < limite Then
                        File.Delete(archivo)
                    End If
                Catch
                End Try
            Next
        Catch
        End Try
    End Sub

End Class
