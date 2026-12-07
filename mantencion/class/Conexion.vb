Imports Microsoft.Data.SqlClient
Imports System.Collections.Concurrent
Imports System.Configuration
Imports System.IO
Imports System.Security.Cryptography
Imports System.Text
Imports System.Text.RegularExpressions

Public Class Conexion

    Private Const PrefijoDpapi As String = "DPAPI:"
    Private Const ArchivoConfigDpapi As String = "conexion_servidor.dpapi.cfg"
    Private Const ArchivoConfigLegado As String = "conexion_servidor.cfg"
    Private Const BaseCatalogoProduccion As String = "mantencion"
    Private Const BaseCatalogoPruebas As String = "mantencion_debug"
    Private Shared ReadOnly DefaultConnectionString As String = "Data Source=SrvMagicInfo;Initial Catalog=mantencion_debug;User Id=mantencion;Password=cambiaso;Encrypt=Optional;TrustServerCertificate=True"
    Private Shared ReadOnly _estadoLock As New Object()
    Private Shared ReadOnly _duracionCacheCatalogos As TimeSpan = TimeSpan.FromMinutes(5)
    <ThreadStatic>
    Private Shared _registrandoErrorConfig As Boolean = False

    Private Shared _connectionStringCache As String = Nothing

    Private NotInheritable Class CatalogoCacheEntry
        Public ReadOnly Table As DataTable
        Public ReadOnly ExpiraUtc As DateTime

        Public Sub New(ByVal table As DataTable, ByVal expiraUtc As DateTime)
            Me.Table = table
            Me.ExpiraUtc = expiraUtc
        End Sub
    End Class

    Private Shared Function CifrarTextoConfig(ByVal textoPlano As String) As String
        If String.IsNullOrEmpty(textoPlano) Then Return String.Empty
        Try
            Dim bytesPlano As Byte() = Encoding.UTF8.GetBytes(textoPlano)
            Dim bytesCifrados As Byte() = ProtectedData.Protect(bytesPlano, Nothing, DataProtectionScope.CurrentUser)
            Return PrefijoDpapi & Convert.ToBase64String(bytesCifrados)
        Catch ex As Exception
            If Not _registrandoErrorConfig Then
                _registrandoErrorConfig = True
                Try
                    RegistroErrores.RegistrarError(ex, "Cifrado DPAPI de Configuración")
                Finally
                    _registrandoErrorConfig = False
                End Try
            End If
            Return textoPlano
        End Try
    End Function

    Private Shared Function DescifrarTextoConfig(ByVal contenido As String, ByRef eraTextoPlano As Boolean) As String
        eraTextoPlano = False
        If String.IsNullOrWhiteSpace(contenido) Then Return String.Empty
        Dim limpio As String = contenido.Trim()
        If limpio.StartsWith(PrefijoDpapi, StringComparison.Ordinal) Then
            Dim payload As String = limpio.Substring(PrefijoDpapi.Length).Trim()
            Dim bytesCifrados As Byte() = Convert.FromBase64String(payload)
            Dim bytesPlano As Byte() = ProtectedData.Unprotect(bytesCifrados, Nothing, DataProtectionScope.CurrentUser)
            Return Encoding.UTF8.GetString(bytesPlano).Trim()
        End If
        eraTextoPlano = True
        Return limpio
    End Function

    ''' <summary>
    ''' Normaliza un SqlConnectionStringBuilder preservando configuraciones TLS explícitas cuando existan.
    ''' </summary>
    Private Shared Function NormalizarBuilder(ByVal cadena As String, Optional ByVal aplicarPool As Boolean = True) As SqlConnectionStringBuilder
        Dim raw As String = If(cadena, String.Empty)
        Dim sb As New SqlConnectionStringBuilder(raw)
        Dim tieneEncryptExplicito As Boolean = Regex.IsMatch(raw, "(?i)(^|;)\s*Encrypt\s*=")
        Dim tieneTrustExplicito As Boolean = Regex.IsMatch(raw, "(?i)(^|;)\s*Trust\s*Server\s*Certificate\s*=")

        If Not tieneEncryptExplicito Then
            sb.Encrypt = SqlConnectionEncryptOption.Optional
        End If
        If Not tieneTrustExplicito Then
            sb.TrustServerCertificate = True
        End If

        If aplicarPool Then
            sb.Pooling = True
            If sb.MinPoolSize < 5 Then sb.MinPoolSize = 5
            If sb.MaxPoolSize < 100 Then sb.MaxPoolSize = 100
            If sb.ConnectTimeout < 5 Then
                sb.ConnectTimeout = 10
            ElseIf sb.ConnectTimeout > 120 Then
                sb.ConnectTimeout = 120
            End If
            sb.Enlist = False
            sb.PacketSize = 8192
            sb.MultipleActiveResultSets = True
            sb.LoadBalanceTimeout = 0
        End If
        If String.IsNullOrEmpty(sb.ApplicationName) OrElse
           sb.ApplicationName = ".Net SqlClient Data Provider" OrElse
           sb.ApplicationName = "Core Microsoft SqlClient Data Provider" Then
            sb.ApplicationName = "Sistema de Gestion Mantencion"
        End If
        Return sb
    End Function

    ''' <summary>
    ''' Cadena de conexión predeterminada de la aplicación.
    ''' </summary>
    Public Shared ReadOnly Property CadenaPredeterminadaOriginal As String
        Get
            Return DefaultConnectionString
        End Get
    End Property

    ''' <summary>
    ''' Ruta persistente y siempre escribible del archivo local de configuración personalizada cifrada (DPAPI).
    ''' </summary>
    Public Shared Function ObtenerRutaConfigPersonalizada() As String
        Return ObtenerRutaConfigPersonalizadaConNombre(ArchivoConfigDpapi)
    End Function

    Private Shared Function ObtenerRutaConfigPersonalizadaConNombre(ByVal nombreArchivo As String) As String
        Try
            Dim appDataDir As String = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SistemaMantencion")
            If Not String.IsNullOrWhiteSpace(appDataDir) Then
                Return Path.Combine(appDataDir, nombreArchivo)
            End If
        Catch
        End Try
        Return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, nombreArchivo)
    End Function

    ''' <summary>
    ''' Ruta del directorio base del ejecutable (para instalaciones portables) cifrada (DPAPI).
    ''' </summary>
    Public Shared Function ObtenerRutaConfigPortable() As String
        Return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ArchivoConfigDpapi)
    End Function

    Private Shared Function ObtenerRutaConfigLegada(ByVal portable As Boolean) As String
        If portable Then
            Return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ArchivoConfigLegado)
        End If
        Return ObtenerRutaConfigPersonalizadaConNombre(ArchivoConfigLegado)
    End Function

    ''' <summary>
    ''' Obtiene la cadena de conexión activa con pool optimizado, descifrado DPAPI y recuperación ante cadenas corruptas.
    ''' </summary>
    Public Shared Function ObtenerConnectionString() As String
        SyncLock _estadoLock
            If _connectionStringCache IsNot Nothing Then Return _connectionStringCache

            Dim cadena As String = DefaultConnectionString

            ' 1. Priorizar archivo DPAPI aislado (.dpapi.cfg) en carpeta portable o LocalApplicationData
            ' 2. Si no existe .dpapi.cfg, migrar silenciosamente desde archivo legado (conexion_servidor.cfg) hacia .dpapi.cfg
            ' 3. Respaldo: ConfigurationManager (.config XML)
            Try
                Dim esPortable As Boolean = Utilitarios.EsModoPortable()
                Dim rutaUsuarioDpapi As String = ObtenerRutaConfigPersonalizada()
                Dim rutaPortableDpapi As String = ObtenerRutaConfigPortable()
                Dim rutaElegida As String = Nothing
                Dim destinoMigracionDpapi As String = If(esPortable, rutaPortableDpapi, rutaUsuarioDpapi)

                If esPortable AndAlso File.Exists(rutaPortableDpapi) Then
                    rutaElegida = rutaPortableDpapi
                ElseIf File.Exists(rutaUsuarioDpapi) Then
                    rutaElegida = rutaUsuarioDpapi
                ElseIf File.Exists(rutaPortableDpapi) Then
                    rutaElegida = rutaPortableDpapi
                End If

                Dim vinoDeLegado As Boolean = False
                If String.IsNullOrEmpty(rutaElegida) Then
                    Dim rutaLegadoUser As String = ObtenerRutaConfigLegada(False)
                    Dim rutaLegadoPort As String = ObtenerRutaConfigLegada(True)
                    If esPortable AndAlso File.Exists(rutaLegadoPort) Then
                        rutaElegida = rutaLegadoPort
                        vinoDeLegado = True
                    ElseIf File.Exists(rutaLegadoUser) Then
                        rutaElegida = rutaLegadoUser
                        vinoDeLegado = True
                    ElseIf File.Exists(rutaLegadoPort) Then
                        rutaElegida = rutaLegadoPort
                        vinoDeLegado = True
                    End If
                End If

                If Not String.IsNullOrEmpty(rutaElegida) Then
                    Dim crudo As String = File.ReadAllText(rutaElegida, Encoding.UTF8)
                    Dim eraPlano As Boolean = False
                    Dim contenido As String = DescifrarTextoConfig(crudo, eraPlano).Trim().TrimStart(ChrW(&HFEFF))
                    If Not String.IsNullOrEmpty(contenido) Then
                        ' Validar sintaxis antes de aceptar ni migrar
                        Dim validado As String = NormalizarBuilder(contenido, False).ConnectionString
                        cadena = validado
                        If vinoDeLegado OrElse eraPlano Then
                            Try
                                Dim dirDst As String = Path.GetDirectoryName(destinoMigracionDpapi)
                                If Not String.IsNullOrWhiteSpace(dirDst) AndAlso Not Directory.Exists(dirDst) Then
                                    Directory.CreateDirectory(dirDst)
                                End If
                                Dim cifrado As String = CifrarTextoConfig(validado)
                                If cifrado.StartsWith(PrefijoDpapi, StringComparison.Ordinal) Then
                                    File.WriteAllText(destinoMigracionDpapi, cifrado, Encoding.UTF8)
                                End If
                                ' Si el archivo legado tenía prefijo DPAPI: de una compilación previa, limpiarlo para no romper ejecuciones heredadas
                                If vinoDeLegado AndAlso crudo.TrimStart().StartsWith(PrefijoDpapi, StringComparison.Ordinal) Then
                                    File.Delete(rutaElegida)
                                End If
                            Catch
                            End Try
                        End If
                    End If
                Else
                    Dim setting = ConfigurationManager.ConnectionStrings("MantencionConnectionString")
                    If setting IsNot Nothing AndAlso Not String.IsNullOrEmpty(setting.ConnectionString) Then
                        cadena = setting.ConnectionString
                    End If
                End If
            Catch ex As Exception
                If Not _registrandoErrorConfig Then
                    _registrandoErrorConfig = True
                    Try
                        RegistroErrores.RegistrarError(ex, "Lectura de Cadena de Conexión")
                    Finally
                        _registrandoErrorConfig = False
                    End Try
                End If
            End Try

            Try
                cadena = NormalizarBuilder(cadena, True).ConnectionString
            Catch ex As Exception
                If Not _registrandoErrorConfig Then
                    _registrandoErrorConfig = True
                    Try
                        RegistroErrores.RegistrarError(ex, "Normalización de Cadena de Conexión")
                    Finally
                        _registrandoErrorConfig = False
                    End Try
                End If
                cadena = NormalizarBuilder(DefaultConnectionString, True).ConnectionString
            End Try

            _connectionStringCache = cadena
            Return _connectionStringCache
        End SyncLock
    End Function

    Private Shared ReadOnly _catalogoCache As New ConcurrentDictionary(Of String, CatalogoCacheEntry)(StringComparer.OrdinalIgnoreCase)

    ''' <summary>
    ''' Obtiene una copia en memoria de un catálogo común si existe vigente en caché (TTL 5 min), o ejecuta el cargador.
    ''' </summary>
    Public Shared Function ObtenerCatalogoEnCache(ByVal clave As String, ByVal cargador As Func(Of DataTable)) As DataTable
        If String.IsNullOrEmpty(clave) OrElse cargador Is Nothing Then Return Nothing
        Dim ahora As DateTime = DateTime.UtcNow
        Dim entrada As CatalogoCacheEntry = Nothing

        If _catalogoCache.TryGetValue(clave, entrada) AndAlso entrada IsNot Nothing AndAlso entrada.Table IsNot Nothing Then
            If ahora < entrada.ExpiraUtc Then
                Return entrada.Table.Copy()
            End If
            _catalogoCache.TryRemove(clave, Nothing)
        End If

        Dim nuevoDt As DataTable = cargador()
        If nuevoDt Is Nothing Then Return Nothing
        If nuevoDt.Rows.Count = 0 Then
            Return nuevoDt
        End If

        Dim nuevaEntrada As New CatalogoCacheEntry(nuevoDt, DateTime.UtcNow.Add(_duracionCacheCatalogos))
        Dim ganadora As CatalogoCacheEntry = _catalogoCache.AddOrUpdate(
            clave,
            nuevaEntrada,
            Function(k, existente)
                If existente IsNot Nothing AndAlso existente.Table IsNot Nothing AndAlso DateTime.UtcNow < existente.ExpiraUtc Then
                    Return existente
                End If
                Return nuevaEntrada
            End Function)

        If Not Object.ReferenceEquals(ganadora, nuevaEntrada) Then
            nuevoDt.Dispose()
        End If
        Return If(ganadora IsNot Nothing AndAlso ganadora.Table IsNot Nothing, ganadora.Table.Copy(), Nothing)
    End Function

    ''' <summary>
    ''' Invalida la caché de catálogos en memoria tras modificaciones o altas.
    ''' </summary>
    Public Shared Sub InvalidarCacheCatalogos(Optional ByVal clave As String = Nothing)
        If String.IsNullOrEmpty(clave) Then
            Dim claves = _catalogoCache.Keys.ToList()
            For Each k In claves
                Dim removed As CatalogoCacheEntry = Nothing
                If _catalogoCache.TryRemove(k, removed) AndAlso removed IsNot Nothing AndAlso removed.Table IsNot Nothing Then
                    removed.Table.Dispose()
                End If
            Next
        Else
            Dim removed As CatalogoCacheEntry = Nothing
            If _catalogoCache.TryRemove(clave, removed) AndAlso removed IsNot Nothing AndAlso removed.Table IsNot Nothing Then
                removed.Table.Dispose()
            End If
        End If
    End Sub

    Private Shared _poolPrecalentadoIntentado As Boolean = False
    Private Shared _ultimoEstadoConectado As Boolean? = Nothing
    Private Shared _ultimoServidorConectado As String = Nothing
    Private Shared _ultimaBaseDatosConectada As String = Nothing

    ''' <summary>
    ''' Precalienta el pool de conexiones en segundo plano para eliminar la latencia inicial al abrir formularios.
    ''' </summary>
    Public Shared Sub PrecalentarPool()
        System.Threading.ThreadPool.QueueUserWorkItem(Sub()
                                                         Dim srv As String = String.Empty
                                                         Dim bd As String = String.Empty
                                                         Try
                                                             Dim sb As New SqlConnectionStringBuilder(ObtenerConnectionString())
                                                             srv = sb.DataSource
                                                             bd = sb.InitialCatalog
                                                             If sb.ConnectTimeout > 6 Then sb.ConnectTimeout = 6
                                                             Using cnx As New SqlConnection(sb.ConnectionString)
                                                                 cnx.Open()
                                                             End Using
                                                             SyncLock _estadoLock
                                                                 _ultimoEstadoConectado = True
                                                                 _ultimoServidorConectado = srv
                                                                 _ultimaBaseDatosConectada = bd
                                                             End SyncLock
                                                         Catch ex As Exception
                                                             Dim debeRegistrar As Boolean = False
                                                             SyncLock _estadoLock
                                                                 _ultimoEstadoConectado = False
                                                                 _ultimoServidorConectado = srv
                                                                 _ultimaBaseDatosConectada = bd
                                                                 If Not _poolPrecalentadoIntentado Then
                                                                     _poolPrecalentadoIntentado = True
                                                                     debeRegistrar = True
                                                                 End If
                                                             End SyncLock
                                                             If debeRegistrar Then
                                                                 RegistroErrores.RegistrarError(ex, "Precalentamiento de Pool SQL (Inicio)", "Fallo en segundo plano al verificar disponibilidad inicial del servidor.")
                                                             End If
                                                         End Try
                                                     End Sub)
    End Sub

    ''' <summary>
    ''' Desglosa los parámetros actuales de la conexión en un SqlConnectionStringBuilder.
    ''' </summary>
    Public Shared Function ObtenerParametrosActuales() As SqlConnectionStringBuilder
        Dim actual As String = ObtenerConnectionString()
        Try
            Return New SqlConnectionStringBuilder(actual)
        Catch
            Return New SqlConnectionStringBuilder(DefaultConnectionString)
        End Try
    End Function

    ''' <summary>
    ''' Obtiene el servidor, base de datos y estado de conexión actual (opcionalmente ejecutando una verificación en vivo).
    ''' </summary>
    Public Shared Function ObtenerEstadoConexionActual(Optional ByVal forzarPrueba As Boolean = False) As (Conectado As Boolean, Servidor As String, BaseDatos As String)
        Dim sb As SqlConnectionStringBuilder = ObtenerParametrosActuales()
        Dim srv As String = If(sb.DataSource, String.Empty).Trim()
        Dim bd As String = If(sb.InitialCatalog, String.Empty).Trim()

        If Not forzarPrueba Then
            SyncLock _estadoLock
                If _ultimoEstadoConectado.HasValue AndAlso
                   String.Equals(_ultimoServidorConectado, srv, StringComparison.OrdinalIgnoreCase) AndAlso
                   String.Equals(_ultimaBaseDatosConectada, bd, StringComparison.OrdinalIgnoreCase) Then
                    Return (_ultimoEstadoConectado.Value, srv, bd)
                End If
            End SyncLock
        End If

        Try
            Dim sbTest As New SqlConnectionStringBuilder(sb.ConnectionString)
            sbTest.ConnectTimeout = 4
            Using testCnx As New SqlConnection(sbTest.ConnectionString)
                testCnx.Open()
            End Using
            SyncLock _estadoLock
                _ultimoEstadoConectado = True
                _ultimoServidorConectado = srv
                _ultimaBaseDatosConectada = bd
            End SyncLock
            Return (True, srv, bd)
        Catch
            SyncLock _estadoLock
                _ultimoEstadoConectado = False
                _ultimoServidorConectado = srv
                _ultimaBaseDatosConectada = bd
            End SyncLock
            Return (False, srv, bd)
        End Try
    End Function

    ''' <summary>
    ''' Devuelve el texto estándar para mostrar el servidor y base de datos activos en barras e indicadores.
    ''' </summary>
    Public Shared Function FormatearEstadoConexion(ByVal servidor As String, ByVal baseDatos As String, ByVal conectado As Boolean) As String
        Dim srvTxt As String = If(String.IsNullOrWhiteSpace(servidor), "(No definido)", servidor.Trim())
        Dim bdTxt As String = If(String.IsNullOrWhiteSpace(baseDatos), "(No definida)", baseDatos.Trim())
        If conectado Then
            Return "Conectado a Servidor: " & srvTxt & " - BD: " & bdTxt
        Else
            Return "Sin conexión a Servidor: " & srvTxt & " - BD: " & bdTxt
        End If
    End Function

    ''' <summary>
    ''' Realiza una prueba de conexión rápida (timeout 5s) hacia la base de datos SQL Server.
    ''' </summary>
    Public Shared Function ProbarConexion(ByVal cadena As String) As (Exito As Boolean, Mensaje As String)
        Try
            Dim sb As SqlConnectionStringBuilder = NormalizarBuilder(cadena, False)
            sb.ConnectTimeout = 5
            Using testCnx As New SqlConnection(sb.ConnectionString)
                testCnx.Open()
                Return (True, "Conexión establecida correctamente con el servidor SQL '" & sb.DataSource & "' (BD '" & sb.InitialCatalog & "').")
            End Using
        Catch ex As Exception
            Dim rutaLog As String = RegistroErrores.RegistrarError(ex, "Prueba de Conexión SQL")
            Dim diag = RegistroErrores.FormatearMensajeAmigable(ex, "Prueba de Conexión SQL", rutaLog)
            Return (False, diag.Titulo & " — " & ex.Message & Environment.NewLine & "Verifique red/VPN, host/IP y puerto 1433. (Log guardado)")
        End Try
    End Function

    Private Shared Sub RespaldarArchivoProtegidoSiExiste(ByVal rutaArchivo As String, ByVal timestamp As String)
        If String.IsNullOrWhiteSpace(rutaArchivo) OrElse Not File.Exists(rutaArchivo) Then Exit Sub
        Dim contenidoExistente As String = File.ReadAllText(rutaArchivo, Encoding.UTF8)
        If String.IsNullOrWhiteSpace(contenidoExistente) Then Exit Sub

        Dim eraPlano As Boolean = False
        Dim contenidoPlano As String = DescifrarTextoConfig(contenidoExistente, eraPlano)
        Dim contenidoSeguro As String = If(eraPlano, CifrarTextoConfig(contenidoPlano), contenidoExistente.Trim())
        File.WriteAllText(rutaArchivo & "." & timestamp & ".bak", contenidoSeguro, Encoding.UTF8)
        DepurarBackupsConfig(Path.GetDirectoryName(rutaArchivo), Path.GetFileName(rutaArchivo))
    End Sub

    ''' <summary>
    ''' Guarda y aplica una nueva cadena de conexión protegida con Windows DPAPI.
    ''' </summary>
    Public Shared Function GuardarNuevaConexion(ByVal nuevaCadena As String) As (Exito As Boolean, Mensaje As String)
        Try
            If String.IsNullOrWhiteSpace(nuevaCadena) Then
                Return (False, "La cadena de conexión no puede estar vacía.")
            End If
            ' Validar sintaxis y normalizar parámetros TLS/LAN antes de persistir
            Dim sbValid As SqlConnectionStringBuilder = NormalizarBuilder(nuevaCadena, False)
            Dim cadenaValidada As String = sbValid.ConnectionString
            Dim cadenaCifrada As String = CifrarTextoConfig(cadenaValidada)

            Dim timestamp As String = DateTime.Now.ToString("yyyyMMdd_HHmmss")
            Dim esPortable As Boolean = Utilitarios.EsModoPortable()
            Dim guardadoPortable As Boolean = False

            If esPortable Then
                ' En modo portable: guardar exclusivamente dentro de la carpeta portable (sin alterar el perfil del equipo anfitrión)
                Try
                    Dim rutaPortableCfg As String = ObtenerRutaConfigPortable()
                    RespaldarArchivoProtegidoSiExiste(rutaPortableCfg, timestamp)
                    File.WriteAllText(rutaPortableCfg, cadenaCifrada, Encoding.UTF8)
                    guardadoPortable = True
                Catch exPortable As Exception
                    RegistroErrores.RegistrarError(exPortable, "Guardar Configuración Portable SQL")
                End Try
            End If

            If Not guardadoPortable Then
                ' 1. Guardar en LocalApplicationData (siempre escribible sin privilegios de administrador en Windows)
                Dim rutaUsuarioCfg As String = ObtenerRutaConfigPersonalizada()
                Dim dirUsuario As String = Path.GetDirectoryName(rutaUsuarioCfg)
                If Not String.IsNullOrWhiteSpace(dirUsuario) AndAlso Not Directory.Exists(dirUsuario) Then
                    Directory.CreateDirectory(dirUsuario)
                End If
                RespaldarArchivoProtegidoSiExiste(rutaUsuarioCfg, timestamp)
                File.WriteAllText(rutaUsuarioCfg, cadenaCifrada, Encoding.UTF8)

                ' 2. Copia best-effort en directorio base (instalaciones portables o desarrollo)
                Try
                    Dim rutaPortableCfg As String = ObtenerRutaConfigPortable()
                    If Not String.Equals(rutaPortableCfg, rutaUsuarioCfg, StringComparison.OrdinalIgnoreCase) Then
                        RespaldarArchivoProtegidoSiExiste(rutaPortableCfg, timestamp)
                        File.WriteAllText(rutaPortableCfg, cadenaCifrada, Encoding.UTF8)
                    End If
                Catch exCopy As Exception
                    RegistroErrores.RegistrarError(exCopy, "Guardar Copia Base Configuración SQL")
                End Try
            End If

            ' 3. Invalidar el pool SQL y la caché en memoria para que tome efecto inmediato en caliente
            SqlConnection.ClearAllPools()
            SyncLock _estadoLock
                _connectionStringCache = Nothing
                _poolPrecalentadoIntentado = False
                _ultimoEstadoConectado = Nothing
                _ultimoServidorConectado = Nothing
                _ultimaBaseDatosConectada = Nothing
            End SyncLock
            InvalidarCacheCatalogos()
            Nodo.InvalidarCacheNodos()
            OT.InvalidarCachePersonal()
            FrmResumenes.InvalidarCacheJerarquia()
            ObtenerConnectionString()

            Return (True, "La configuración de conexión fue guardada de forma protegida (DPAPI) exitosamente.")
        Catch ex As Exception
            RegistroErrores.RegistrarError(ex, "Guardar Nueva Conexión SQL")
            Return (False, "Error al guardar configuración: " & ex.Message)
        End Try
    End Function

    Private Shared Sub DepurarBackupsConfig(ByVal carpeta As String, ByVal prefijoArchivo As String)
        If String.IsNullOrWhiteSpace(carpeta) OrElse Not Directory.Exists(carpeta) Then Exit Sub
        Try
            Dim backups = Directory.GetFiles(carpeta, prefijoArchivo & ".*.bak").
                Where(Function(p) Not p.EndsWith(".original.bak", StringComparison.OrdinalIgnoreCase)).
                OrderByDescending(Function(p) File.GetLastWriteTimeUtc(p)).
                Skip(3)
            For Each antiguo In backups
                Try
                    File.Delete(antiguo)
                Catch
                End Try
            Next
        Catch
        End Try
    End Sub

    ''' <summary>
    ''' Genera la cadena de conexión correspondiente al entorno de Producción o Pruebas preservando servidor/credenciales vigentes.
    ''' </summary>
    Public Shared Function ObtenerCadenaPorEntorno(ByVal esPruebas As Boolean, Optional ByVal preservarServidorYCredenciales As Boolean = True) As String
        Dim defSb As New SqlConnectionStringBuilder(DefaultConnectionString)
        Dim actualSb As SqlConnectionStringBuilder = If(preservarServidorYCredenciales, ObtenerParametrosActuales(), New SqlConnectionStringBuilder(DefaultConnectionString))
        Dim targetSb As New SqlConnectionStringBuilder(actualSb.ConnectionString)

        If String.IsNullOrWhiteSpace(targetSb.DataSource) Then targetSb.DataSource = defSb.DataSource
        If String.IsNullOrWhiteSpace(targetSb.UserID) Then targetSb.UserID = defSb.UserID
        If String.IsNullOrEmpty(targetSb.Password) Then targetSb.Password = defSb.Password
        targetSb.InitialCatalog = If(esPruebas, BaseCatalogoPruebas, BaseCatalogoProduccion)
        Return NormalizarBuilder(targetSb.ConnectionString, False).ConnectionString
    End Function

    ''' <summary>
    ''' Indica si la conexión activa apunta a una base de datos de pruebas / debug.
    ''' </summary>
    Public Shared Function EsEntornoPruebasActual() As Boolean
        Dim sb As SqlConnectionStringBuilder = ObtenerParametrosActuales()
        Dim cat As String = If(sb.InitialCatalog, String.Empty).Trim()
        Return String.Equals(cat, BaseCatalogoPruebas, StringComparison.OrdinalIgnoreCase) OrElse
               cat.EndsWith("_debug", StringComparison.OrdinalIgnoreCase)
    End Function

    ''' <summary>
    ''' Indica si la conexión activa apunta a la base de datos de producción corporativa.
    ''' </summary>
    Public Shared Function EsEntornoProduccionActual() As Boolean
        Dim sb As SqlConnectionStringBuilder = ObtenerParametrosActuales()
        Dim cat As String = If(sb.InitialCatalog, String.Empty).Trim()
        Return String.Equals(cat, BaseCatalogoProduccion, StringComparison.OrdinalIgnoreCase)
    End Function

    ''' <summary>
    ''' Cambia rápidamente entre Producción y Pruebas desde el inicio de sesión (antes de autenticarse) o como Administrador.
    ''' </summary>
    Public Shared Function AplicarEntornoPreLogin(ByVal esPruebas As Boolean) As (Exito As Boolean, Mensaje As String)
        If Usuario.UsuarioAutenticado AndAlso Not Usuario.EsAdministrador Then
            Return (False, "Solo los usuarios con perfil Administrador pueden cambiar la conexión durante una sesión activa.")
        End If
        Dim cadena As String = ObtenerCadenaPorEntorno(esPruebas, True)
        Return GuardarNuevaConexion(cadena)
    End Function

    Public Sub Conectar(ByVal cnx As SqlConnection)
        If cnx Is Nothing Then Throw New ArgumentNullException(NameOf(cnx))
        If cnx.State = ConnectionState.Open Then Exit Sub
        If cnx.State = ConnectionState.Broken Then cnx.Close()
        If String.IsNullOrEmpty(cnx.ConnectionString) Then
            cnx.ConnectionString = ObtenerConnectionString()
        End If
        cnx.Open()
        SyncLock _estadoLock
            _ultimoEstadoConectado = True
            _ultimoServidorConectado = cnx.DataSource
            _ultimaBaseDatosConectada = cnx.Database
        End SyncLock
    End Sub

    Public Sub Desconectar(ByVal cnx As SqlConnection)
        If cnx Is Nothing Then Exit Sub
        Try
            If cnx.State <> ConnectionState.Closed Then
                cnx.Close()
            End If
            cnx.Dispose()
        Catch ex As Exception
        End Try
    End Sub

End Class
