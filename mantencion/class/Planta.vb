Imports Microsoft.Data.SqlClient

Public Class Planta

    Public Sub crgPlanta(ByRef combo As ComboBox)
        If combo Is Nothing Then Exit Sub
        Try
            combo.BeginUpdate()
            Dim dt As DataTable = Conexion.ObtenerCatalogoEnCache("CRG_CMB_PLANTA", Function()
                Dim conexion As New Conexion
                Using cnx As New SqlConnection
                    conexion.Conectar(cnx)
                    Using DA As New SqlDataAdapter("CRG_CMB_PLANTA", cnx)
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
            RegistroErrores.MostrarYRegistrar(ex, "Cargar Plantas")
        Finally
            combo.EndUpdate()
        End Try
    End Sub

    Private Shared Function TienePermisoItems() As Boolean
        Return Usuario.UsuarioAutenticado AndAlso (Usuario.EsAdministrador OrElse Usuario.PermisoItems)
    End Function

    Public Sub IngPlanta(ByVal cod_planta As String, ByVal nombre_planta As String, ByVal sesion As String, ByRef cod_resp As Integer, ByRef resp As String, Optional ByVal activo As Boolean = True)
        cod_resp = 0
        resp = String.Empty
        If Not TienePermisoItems() Then
            resp = "No posee permisos para ingresar plantas."
            Exit Sub
        End If
        Dim conexion As New Conexion

        Dim codLimpio As String = If(cod_planta, String.Empty).Trim()
        Dim nomLimpio As String = If(nombre_planta, String.Empty).Trim()
        Dim idCentro As Integer = 0

        If String.IsNullOrEmpty(codLimpio) Then
            resp = "Código de planta en blanco, favor ingresar."
            Exit Sub
        ElseIf Not Integer.TryParse(codLimpio, idCentro) OrElse idCentro <= 0 Then
            resp = "El código de planta debe ser numérico mayor a cero."
            Exit Sub
        ElseIf String.IsNullOrEmpty(nomLimpio) Then
            resp = "Nombre de planta en blanco, favor ingresar."
            Exit Sub
        ElseIf nomLimpio.Length > 30 Then
            resp = "El nombre de planta no puede superar los 30 caracteres."
            Exit Sub
        End If

        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using com As New SqlCommand("ING_CENTRO_TRABAJO", cnx)
                    com.CommandType = CommandType.StoredProcedure
                    com.Parameters.AddWithValue("@id_centro", idCentro)
                    com.Parameters.AddWithValue("@desc_centro", nomLimpio)
                    com.Parameters.AddWithValue("@sesion", If(sesion, String.Empty).Trim())
                    com.Parameters.AddWithValue("@nombre_pc", My.Computer.Name)
                    Try
                        com.Parameters.AddWithValue("@activo", activo)
                        Using DR As SqlDataReader = com.ExecuteReader()
                            If DR.Read() Then
                                cod_resp = If(IsDBNull(DR(0)), -1, Convert.ToInt32(DR(0)))
                                resp = If(IsDBNull(DR(1)), String.Empty, DR(1).ToString())
                            End If
                        End Using
                    Catch exParam As SqlException When exParam.Number = 8144
                        com.Parameters.RemoveAt("@activo")
                        Using DR As SqlDataReader = com.ExecuteReader()
                            If DR.Read() Then
                                cod_resp = If(IsDBNull(DR(0)), -1, Convert.ToInt32(DR(0)))
                                resp = If(IsDBNull(DR(1)), String.Empty, DR(1).ToString())
                            End If
                        End Using
                    End Try
                    If cod_resp = 1 Then
                        Conexion.InvalidarCacheCatalogos("CRG_CMB_PLANTA")
                        EstadisticasService.InvalidarCacheJerarquia()
                    End If
                End Using
            End Using
        Catch ex As Exception
            cod_resp = -1
            RegistroErrores.MostrarYRegistrar(ex, "Ingresar Planta")
        End Try
    End Sub

    Public Sub UpdPlanta(ByVal cod_planta As String, ByVal nombre_planta As String, ByVal sesion As String, ByRef cod_resp As Integer, ByRef resp As String, Optional ByVal activo As Boolean? = Nothing)
        Dim conexion As New Conexion
        cod_resp = 0
        resp = String.Empty
        If Not TienePermisoItems() Then
            resp = "No posee permisos para actualizar plantas."
            Exit Sub
        End If

        Dim codLimpio As String = If(cod_planta, String.Empty).Trim()
        Dim nomLimpio As String = If(nombre_planta, String.Empty).Trim()
        Dim sesionLimpia As String = If(String.IsNullOrWhiteSpace(sesion), "SISTEMA", sesion.Trim())
        Dim idCentro As Integer = 0

        If String.IsNullOrEmpty(codLimpio) Then
            resp = "Código de planta en blanco, favor ingresar."
            Exit Sub
        ElseIf Not Integer.TryParse(codLimpio, idCentro) OrElse idCentro <= 0 Then
            resp = "El código de planta debe ser numérico mayor a cero."
            Exit Sub
        ElseIf String.IsNullOrEmpty(nomLimpio) Then
            resp = "Nombre de planta en blanco, favor ingresar."
            Exit Sub
        ElseIf nomLimpio.Length > 30 Then
            resp = "El nombre de planta no puede superar los 30 caracteres."
            Exit Sub
        End If

        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using com As New SqlCommand("UPD_CENTRO_TRABAJO", cnx)
                    com.CommandType = CommandType.StoredProcedure
                    com.Parameters.AddWithValue("@id_centro", idCentro)
                    com.Parameters.AddWithValue("@desc_centro", nomLimpio)
                    com.Parameters.AddWithValue("@sesion", sesionLimpia)
                    com.Parameters.AddWithValue("@nombre_pc", My.Computer.Name)
                    Try
                        com.Parameters.AddWithValue("@activo", If(activo.HasValue, CObj(activo.Value), DBNull.Value))
                        Using DR As SqlDataReader = com.ExecuteReader()
                            If DR.Read() Then
                                cod_resp = If(IsDBNull(DR(0)), -1, Convert.ToInt32(DR(0)))
                                resp = If(IsDBNull(DR(1)), String.Empty, DR(1).ToString())
                            End If
                        End Using
                    Catch exParam As SqlException When exParam.Number = 8144
                        com.Parameters.RemoveAt("@activo")
                        Using DR As SqlDataReader = com.ExecuteReader()
                            If DR.Read() Then
                                cod_resp = If(IsDBNull(DR(0)), -1, Convert.ToInt32(DR(0)))
                                resp = If(IsDBNull(DR(1)), String.Empty, DR(1).ToString())
                            End If
                        End Using
                    End Try
                    If cod_resp = 1 Then
                        Conexion.InvalidarCacheCatalogos("CRG_CMB_PLANTA")
                        EstadisticasService.InvalidarCacheJerarquia()
                    End If
                End Using
            End Using
        Catch ex As Exception
            cod_resp = -1
            RegistroErrores.MostrarYRegistrar(ex, "Actualizar Planta")
        End Try
    End Sub

    Public Sub CambiarEstadoPlanta(ByVal cod_planta As String, ByVal activo As Boolean, ByVal sesion As String, ByRef cod_resp As Integer, ByRef resp As String)
        cod_resp = 0
        resp = String.Empty
        If Not TienePermisoItems() Then
            resp = "No posee permisos para cambiar el estado de plantas."
            Exit Sub
        End If
        Dim idCentro As Integer = 0
        If Not Integer.TryParse(If(cod_planta, String.Empty).Trim(), idCentro) OrElse idCentro <= 0 Then
            resp = "Debe seleccionar una planta válida."
            Exit Sub
        End If
        Try
            Using cnx As New SqlConnection
                Dim conexion As New Conexion
                conexion.Conectar(cnx)
                Using cmdChk As New SqlCommand("SELECT TOP 1 COL_LENGTH('dbo.centro_trabajo','activo'), desc_centro FROM dbo.centro_trabajo WHERE idcentro = @id", cnx)
                    cmdChk.Parameters.AddWithValue("@id", idCentro)
                    Dim hasCol As Boolean = False
                    Dim descAct As String = String.Empty
                    Using dr = cmdChk.ExecuteReader()
                        If Not dr.Read() Then
                            resp = "La planta especificada no existe."
                            Exit Sub
                        End If
                        hasCol = Not IsDBNull(dr(0))
                        descAct = If(IsDBNull(dr(1)), String.Empty, dr(1).ToString().Trim())
                    End Using
                    If Not hasCol Then
                        resp = "La columna 'activo' aún no existe en centro_trabajo (ejecute migración DBA v2026.4.0)."
                        Exit Sub
                    End If
                    UpdPlanta(idCentro.ToString(), descAct, sesion, cod_resp, resp, activo)
                    If cod_resp = 1 Then
                        resp = If(activo, "Planta activada correctamente.", "Planta desactivada correctamente (historial conservado).")
                    End If
                End Using
            End Using
        Catch ex As Exception
            cod_resp = -1
            RegistroErrores.MostrarYRegistrar(ex, "Cambiar Estado Planta")
        End Try
    End Sub

    Public Function CrgSeccionesDePlanta(ByVal idCentro As Integer) As DataTable
        Dim dt As New DataTable()
        dt.Columns.Add("Código", GetType(Integer))
        dt.Columns.Add("Sección", GetType(String))
        dt.Columns.Add("Estado", GetType(String))
        dt.Columns.Add("Personal", GetType(Integer))
        If idCentro <= 0 Then Return dt
        Try
            Using cnx As New SqlConnection
                Dim conexion As New Conexion
                conexion.Conectar(cnx)
                Dim tieneRelacion As Boolean = False
                Using cmdCol As New SqlCommand("SELECT COL_LENGTH('dbo.seccion','idcentro'), COL_LENGTH('dbo.seccion','activo')", cnx)
                    Using rCol = cmdCol.ExecuteReader()
                        If rCol.Read() Then
                            tieneRelacion = (Not IsDBNull(rCol(0)) AndAlso Not IsDBNull(rCol(1)))
                        End If
                    End Using
                End Using
                If Not tieneRelacion Then
                    Return dt
                End If
                Dim sql As String =
                    "SELECT s.idseccion AS [Código], s.desc_seccion AS [Sección], " &
                    "CASE WHEN ISNULL(s.activo,1)=1 THEN 'Activo' ELSE 'Inactivo' END AS [Estado], " &
                    "(SELECT COUNT(*) FROM dbo.personal p WHERE p.idseccion = s.idseccion) AS [Personal] " &
                    "FROM dbo.seccion s WHERE s.idcentro = @id ORDER BY s.desc_seccion;"
                Using da As New SqlDataAdapter(sql, cnx)
                    da.SelectCommand.Parameters.AddWithValue("@id", idCentro)
                    dt.Clear()
                    da.Fill(dt)
                End Using
            End Using
        Catch ex As Exception
            RegistroErrores.RegistrarAdvertencia("Plantas", "CrgSeccionesDePlanta", ex.Message)
        End Try
        Return dt
    End Function

    Public Sub DelPlanta(ByVal cod_planta As String, ByVal sesion As String, ByRef cod_resp As Integer, ByRef resp As String)
        Dim conexion As New Conexion
        cod_resp = 0
        resp = String.Empty
        If Not TienePermisoItems() Then
            resp = "No posee permisos para eliminar plantas."
            Exit Sub
        End If

        Dim codLimpio As String = If(cod_planta, String.Empty).Trim()
        Dim idCentro As Integer = 0

        If String.IsNullOrEmpty(codLimpio) Then
            resp = "Código de planta en blanco, favor ingresar."
            Exit Sub
        ElseIf Not Integer.TryParse(codLimpio, idCentro) Then
            resp = "El código de planta debe ser numérico."
            Exit Sub
        End If

        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using com As New SqlCommand("DEL_CENTRO_TRABAJO", cnx)
                    com.CommandType = CommandType.StoredProcedure
                    com.Parameters.AddWithValue("@id_centro", idCentro)
                    com.Parameters.AddWithValue("@sesion", If(sesion, String.Empty).Trim())
                    com.Parameters.AddWithValue("@nombre_pc", My.Computer.Name)

                    Using DR As SqlDataReader = com.ExecuteReader()
                        If DR.Read() Then
                            cod_resp = If(IsDBNull(DR(0)), -1, Convert.ToInt32(DR(0)))
                            resp = If(IsDBNull(DR(1)), String.Empty, DR(1).ToString())
                            If cod_resp = 1 Then
                        Conexion.InvalidarCacheCatalogos("CRG_CMB_PLANTA")
                        EstadisticasService.InvalidarCacheJerarquia()
                    End If
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            cod_resp = -1
            RegistroErrores.MostrarYRegistrar(ex, "Eliminar Planta")
        End Try
    End Sub

    Public Sub LimpiarFrmPlanta()
        With FrmPlantas
            .txtCodPlanta.Text = ""
            .txtNomPlanta.Text = ""
            .txtCodPlanta.Focus()
        End With
    End Sub

    Public Sub CrgGrillaPlanta(ByRef DS As DataSet)
        If DS Is Nothing Then DS = New DataSet()
        Dim conexion As New Conexion
        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Dim sql As String = "IF OBJECT_ID('dbo.CRG_PLANTAS','P') IS NOT NULL EXEC dbo.CRG_PLANTAS ELSE EXEC dbo.CRG_CMB_PLANTA;"
                Using DA As New SqlDataAdapter(sql, cnx)
                    DA.Fill(DS)
                End Using
            End Using
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Cargar Grilla Planta")
        End Try
    End Sub
End Class
