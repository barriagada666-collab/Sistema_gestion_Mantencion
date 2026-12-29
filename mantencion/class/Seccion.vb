Imports Microsoft.Data.SqlClient

Public Class Seccion

    Public Sub crgCmbSeccion(ByRef combo As ComboBox)
        If combo Is Nothing Then Exit Sub
        Try
            combo.BeginUpdate()
            Dim dt As DataTable = Conexion.ObtenerCatalogoEnCache("CRG_CMB_SECCION", Function()
                Dim conexion As New Conexion
                Using cnx As New SqlConnection
                    conexion.Conectar(cnx)
                    Using DA As New SqlDataAdapter("CRG_CMB_SECCION", cnx)
                        DA.SelectCommand.CommandType = CommandType.StoredProcedure
                        Dim t As New DataTable()
                        DA.Fill(t)
                        Return t
                    End Using
                End Using
            End Function)
            If dt IsNot Nothing Then
                combo.DisplayMember = "DESCRIPCION"
                combo.ValueMember = "CODIGO"
                combo.DataSource = dt
            End If
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Cargar Secciones")
        Finally
            combo.EndUpdate()
        End Try
    End Sub

    Public Sub IngSeccion(ByVal cod_seccion As String, ByVal nombre_seccion As String, ByVal sesion As String, ByRef cod_resp As Integer, ByRef resp As String, Optional ByVal idCentro As Integer? = Nothing, Optional ByVal activo As Boolean = True)
        Dim conexion As New Conexion
        cod_resp = 0
        resp = String.Empty
        If Not Usuario.UsuarioAutenticado OrElse (Not Usuario.EsAdministrador AndAlso Not Usuario.PermisoItems) Then
            resp = "No posee permisos para ingresar secciones."
            Exit Sub
        End If

        Dim codLimpio As String = If(cod_seccion, String.Empty).Trim()
        Dim nomLimpio As String = If(nombre_seccion, String.Empty).Trim()
        Dim idSeccion As Integer = 0

        If String.IsNullOrEmpty(codLimpio) Then
            resp = "Código de sección en blanco, favor ingresar."
            Exit Sub
        ElseIf Not Integer.TryParse(codLimpio, idSeccion) OrElse idSeccion <= 0 Then
            resp = "El código de sección debe ser numérico mayor a cero."
            Exit Sub
        ElseIf String.IsNullOrEmpty(nomLimpio) Then
            resp = "Nombre de sección en blanco, favor ingresar."
            Exit Sub
        ElseIf nomLimpio.Length > 20 Then
            resp = "El nombre de sección no puede superar los 20 caracteres."
            Exit Sub
        End If

        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using com As New SqlCommand("ING_SECCION", cnx)
                    com.CommandType = CommandType.StoredProcedure
                    com.Parameters.AddWithValue("@idseccion", idSeccion)
                    com.Parameters.AddWithValue("@desc_seccion", nomLimpio)
                    com.Parameters.AddWithValue("@sesion", If(sesion, String.Empty).Trim())
                    com.Parameters.AddWithValue("@nombre_pc", My.Computer.Name)
                    Try
                        com.Parameters.AddWithValue("@idcentro", If(idCentro.HasValue AndAlso idCentro.Value > 0, CObj(idCentro.Value), DBNull.Value))
                        com.Parameters.AddWithValue("@activo", activo)
                        Using DR As SqlDataReader = com.ExecuteReader()
                            If DR.Read() Then
                                cod_resp = If(IsDBNull(DR(0)), -1, Convert.ToInt32(DR(0)))
                                resp = If(IsDBNull(DR(1)), String.Empty, DR(1).ToString())
                            End If
                        End Using
                    Catch exParam As SqlException When exParam.Number = 8144
                        If com.Parameters.Contains("@idcentro") Then com.Parameters.RemoveAt("@idcentro")
                        If com.Parameters.Contains("@activo") Then com.Parameters.RemoveAt("@activo")
                        Using DR As SqlDataReader = com.ExecuteReader()
                            If DR.Read() Then
                                cod_resp = If(IsDBNull(DR(0)), -1, Convert.ToInt32(DR(0)))
                                resp = If(IsDBNull(DR(1)), String.Empty, DR(1).ToString())
                            End If
                        End Using
                    End Try
                    If cod_resp = 1 Then
                        Conexion.InvalidarCacheCatalogos("CRG_CMB_SECCION")
                        EstadisticasService.InvalidarCacheJerarquia()
                    End If
                End Using
            End Using
        Catch ex As Exception
            cod_resp = -1
            RegistroErrores.MostrarYRegistrar(ex, "Ingresar Sección")
        End Try
    End Sub

    Public Sub UpdSeccion(ByVal cod_seccion As String, ByVal nombre_seccion As String, ByVal sesion As String, ByRef cod_resp As Integer, ByRef resp As String, Optional ByVal idCentro As Integer? = Nothing, Optional ByVal activo As Boolean? = Nothing)
        Dim conexion As New Conexion
        cod_resp = 0
        resp = String.Empty
        If Not Usuario.UsuarioAutenticado OrElse (Not Usuario.EsAdministrador AndAlso Not Usuario.PermisoItems) Then
            resp = "No posee permisos para actualizar secciones."
            Exit Sub
        End If

        Dim codLimpio As String = If(cod_seccion, String.Empty).Trim()
        Dim nomLimpio As String = If(nombre_seccion, String.Empty).Trim()
        Dim idSeccion As Integer = 0

        If String.IsNullOrEmpty(codLimpio) Then
            resp = "Código de sección en blanco, favor ingresar."
            Exit Sub
        ElseIf Not Integer.TryParse(codLimpio, idSeccion) OrElse idSeccion <= 0 Then
            resp = "El código de sección debe ser numérico mayor a cero."
            Exit Sub
        ElseIf String.IsNullOrEmpty(nomLimpio) Then
            resp = "Nombre de sección en blanco, favor ingresar."
            Exit Sub
        ElseIf nomLimpio.Length > 20 Then
            resp = "El nombre de sección no puede superar los 20 caracteres."
            Exit Sub
        End If

        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using com As New SqlCommand("UPD_SECCION", cnx)
                    com.CommandType = CommandType.StoredProcedure
                    com.Parameters.AddWithValue("@id_seccion", idSeccion)
                    com.Parameters.AddWithValue("@desc_seccion", nomLimpio)
                    com.Parameters.AddWithValue("@sesion", If(sesion, String.Empty).Trim())
                    com.Parameters.AddWithValue("@nombre_pc", My.Computer.Name)
                    Try
                        com.Parameters.AddWithValue("@idcentro", If(idCentro.HasValue, CObj(idCentro.Value), DBNull.Value))
                        com.Parameters.AddWithValue("@activo", If(activo.HasValue, CObj(activo.Value), DBNull.Value))
                        Using DR As SqlDataReader = com.ExecuteReader()
                            If DR.Read() Then
                                cod_resp = If(IsDBNull(DR(0)), -1, Convert.ToInt32(DR(0)))
                                resp = If(IsDBNull(DR(1)), String.Empty, DR(1).ToString())
                            End If
                        End Using
                    Catch exParam As SqlException When exParam.Number = 8144
                        If com.Parameters.Contains("@idcentro") Then com.Parameters.RemoveAt("@idcentro")
                        If com.Parameters.Contains("@activo") Then com.Parameters.RemoveAt("@activo")
                        Using DR As SqlDataReader = com.ExecuteReader()
                            If DR.Read() Then
                                cod_resp = If(IsDBNull(DR(0)), -1, Convert.ToInt32(DR(0)))
                                resp = If(IsDBNull(DR(1)), String.Empty, DR(1).ToString())
                            End If
                        End Using
                    End Try
                    If cod_resp = 1 Then
                        Conexion.InvalidarCacheCatalogos("CRG_CMB_SECCION")
                        EstadisticasService.InvalidarCacheJerarquia()
                    End If
                End Using
            End Using
        Catch ex As Exception
            cod_resp = -1
            RegistroErrores.MostrarYRegistrar(ex, "Actualizar Sección")
        End Try
    End Sub

    Public Sub CambiarEstadoSeccion(ByVal cod_seccion As String, ByVal activo As Boolean, ByVal sesion As String, ByRef cod_resp As Integer, ByRef resp As String)
        cod_resp = 0
        resp = String.Empty
        If Not Usuario.UsuarioAutenticado OrElse (Not Usuario.EsAdministrador AndAlso Not Usuario.PermisoItems) Then
            resp = "No posee permisos para cambiar el estado de secciones."
            Exit Sub
        End If
        Dim idSeccion As Integer = 0
        If Not Integer.TryParse(If(cod_seccion, String.Empty).Trim(), idSeccion) OrElse idSeccion <= 0 Then
            resp = "Debe seleccionar una sección válida."
            Exit Sub
        End If
        Try
            Using cnx As New SqlConnection
                Dim conexion As New Conexion
                conexion.Conectar(cnx)
                Using cmdChk As New SqlCommand("SELECT TOP 1 COL_LENGTH('dbo.seccion','activo'), desc_seccion FROM dbo.seccion WHERE idseccion = @id", cnx)
                    cmdChk.Parameters.AddWithValue("@id", idSeccion)
                    Dim hasCol As Boolean = False
                    Dim descAct As String = String.Empty
                    Using dr = cmdChk.ExecuteReader()
                        If Not dr.Read() Then
                            resp = "La sección especificada no existe."
                            Exit Sub
                        End If
                        hasCol = Not IsDBNull(dr(0))
                        descAct = If(IsDBNull(dr(1)), String.Empty, dr(1).ToString().Trim())
                    End Using
                    If Not hasCol Then
                        resp = "La columna 'activo' aún no existe en sección (ejecute migración DBA v2026.4.0)."
                        Exit Sub
                    End If
                    UpdSeccion(idSeccion.ToString(), descAct, sesion, cod_resp, resp, Nothing, activo)
                    If cod_resp = 1 Then
                        resp = If(activo, "Sección activada correctamente.", "Sección desactivada correctamente (historial conservado).")
                    End If
                End Using
            End Using
        Catch ex As Exception
            cod_resp = -1
            RegistroErrores.MostrarYRegistrar(ex, "Cambiar Estado Sección")
        End Try
    End Sub

    Public Function CrgPersonalDeSeccion(ByVal idSeccion As Integer) As DataTable
        Dim dt As New DataTable()
        If idSeccion <= 0 Then Return dt
        Try
            Using cnx As New SqlConnection
                Dim conexion As New Conexion
                conexion.Conectar(cnx)
                Dim sql As String =
                    "SELECT LTRIM(RTRIM(p.rut)) + '-' + LTRIM(RTRIM(p.dv)) AS [RUT], " &
                    "LTRIM(RTRIM(CONCAT(p.nombres, ' ', p.ap_paterno, ' ', p.ap_materno))) AS [Nombre], " &
                    "LTRIM(RTRIM(ISNULL(c.desc_cargo, ''))) AS [Cargo], " &
                    "CASE WHEN ISNULL(p.activo,1)=1 THEN 'Activo' ELSE 'Inactivo' END AS [Estado] " &
                    "FROM dbo.personal p LEFT JOIN dbo.cargos c ON c.idcargo = p.idcargo " &
                    "WHERE p.idseccion = @id ORDER BY p.nombres, p.ap_paterno;"
                Using da As New SqlDataAdapter(sql, cnx)
                    da.SelectCommand.Parameters.AddWithValue("@id", idSeccion)
                    da.Fill(dt)
                End Using
            End Using
        Catch ex As Exception
            RegistroErrores.RegistrarAdvertencia("Secciones", "CrgPersonalDeSeccion", ex.Message)
        End Try
        Return dt
    End Function

    Public Sub DelSeccion(ByVal cod_seccion As String, ByVal sesion As String, ByRef cod_resp As Integer, ByRef resp As String)
        Dim conexion As New Conexion
        cod_resp = 0
        resp = String.Empty
        If Not Usuario.UsuarioAutenticado OrElse (Not Usuario.EsAdministrador AndAlso Not Usuario.PermisoItems) Then
            resp = "No posee permisos para eliminar secciones."
            Exit Sub
        End If

        Dim codLimpio As String = If(cod_seccion, String.Empty).Trim()
        Dim idSeccion As Integer = 0

        If String.IsNullOrEmpty(codLimpio) Then
            resp = "Código de sección en blanco, favor ingresar."
            Exit Sub
        ElseIf Not Integer.TryParse(codLimpio, idSeccion) Then
            resp = "El código de sección debe ser numérico."
            Exit Sub
        End If

        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using com As New SqlCommand("DEL_SECCION", cnx)
                    com.CommandType = CommandType.StoredProcedure
                    com.Parameters.AddWithValue("@idseccion", idSeccion)
                    com.Parameters.AddWithValue("@sesion", If(sesion, String.Empty).Trim())
                    com.Parameters.AddWithValue("@nombre_pc", My.Computer.Name)

                    Using DR As SqlDataReader = com.ExecuteReader()
                        If DR.Read() Then
                            cod_resp = If(IsDBNull(DR(0)), -1, Convert.ToInt32(DR(0)))
                            resp = If(IsDBNull(DR(1)), String.Empty, DR(1).ToString())
                            If cod_resp = 1 Then
                        Conexion.InvalidarCacheCatalogos("CRG_CMB_SECCION")
                        EstadisticasService.InvalidarCacheJerarquia()
                    End If
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            cod_resp = -1
            RegistroErrores.MostrarYRegistrar(ex, "Eliminar Sección")
        End Try
    End Sub

    Public Sub LimpiarFrmSeccion()
        With FrmSeccion
            .txtCodSeccion.Text = ""
            .txtDescSeccion.Text = ""
            .txtCodSeccion.Focus()
        End With
    End Sub

    Public Sub crgSeccion(ByRef DST As DataSet)
        If DST Is Nothing Then DST = New DataSet()
        Dim conexion As New Conexion
        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using DA As New SqlDataAdapter("CRG_SECCION", cnx)
                    DA.SelectCommand.CommandType = CommandType.StoredProcedure
                    DA.Fill(DST)
                End Using
            End Using
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Cargar Sección")
        End Try
    End Sub
End Class
