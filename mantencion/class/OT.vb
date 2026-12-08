Imports Microsoft.Data.SqlClient
Imports Excel = Microsoft.Office.Interop.Excel

Public Class OT

    Public Structure OtPersonalItem
        Public Rut As String
        Public Observacion As String
    End Structure

    Public Structure OtInsumoItem
        Public IdInsumo As String
        Public Cantidad As String
        Public UnidadMedida As String
    End Structure

    Public Structure OtExternaItem
        Public NumOtExterna As String
        Public Observacion As String
    End Structure

    Private Shared Sub PrepararCmdOtAbierta(ByVal com As SqlCommand,
                                            ByVal esNuevo As Boolean,
                                            ByVal nOtInt As Integer,
                                            ByVal idNodoInt As Integer,
                                            ByVal id_sintoma As String,
                                            ByVal id_modo_falla As String,
                                            ByVal fecha_r As DateTime,
                                            ByVal hr_r As DateTime,
                                            ByVal fecha_ini As DateTime,
                                            ByVal hr_ini As DateTime,
                                            ByVal tipo_det As String,
                                            ByVal detencion As String,
                                            ByVal desc_falla As String,
                                            ByVal solicitado_por As String,
                                            ByVal recibido_por As String,
                                            ByVal tipo_trab As String,
                                            ByVal sesion As String,
                                            ByVal desc_tecnica As String,
                                            ByVal mant_interna As Boolean)
        com.CommandType = CommandType.StoredProcedure
        com.Parameters.AddWithValue("@n_ot", nOtInt)
        com.Parameters.AddWithValue("@id_nodo", idNodoInt)
        com.Parameters.AddWithValue("@id_tipo", If(tipo_det, String.Empty))
        com.Parameters.AddWithValue("@tipo_trabajo", If(tipo_trab, String.Empty))
        com.Parameters.AddWithValue("@id_sintoma", If(id_sintoma, String.Empty))
        com.Parameters.AddWithValue("@id_modo_falla", If(id_modo_falla, String.Empty))
        Utilitarios.AgregarParametroFecha(com, "@fecha_recep", Utilitarios.SafeSqlDateStart(fecha_r))
        Utilitarios.AgregarParametroFecha(com, "@hr_recep", Utilitarios.SafeSqlTime(hr_r))
        Utilitarios.AgregarParametroFecha(com, "@fecha_ini", Utilitarios.SafeSqlDateStart(fecha_ini))
        Utilitarios.AgregarParametroFecha(com, "@hr_ini", Utilitarios.SafeSqlTime(hr_ini))
        com.Parameters.AddWithValue("@detencion", If(detencion, String.Empty))
        com.Parameters.AddWithValue("@desc_breve", If(desc_falla, String.Empty))
        com.Parameters.AddWithValue("@per_solicita", If(solicitado_por, String.Empty))
        com.Parameters.AddWithValue("@per_recepcion", If(recibido_por, String.Empty))
        com.Parameters.AddWithValue("@sesion", If(String.IsNullOrWhiteSpace(sesion), "SISTEMA", sesion.Trim()))
        com.Parameters.AddWithValue("@nombre_pc", My.Computer.Name)
        com.Parameters.AddWithValue("@desc_tecnica", If(desc_tecnica, String.Empty))
        com.Parameters.AddWithValue("@mant_interna", mant_interna)
    End Sub

    Private Shared Sub PrepararCmdOtCerrada(ByVal com As SqlCommand,
                                            ByVal esNuevo As Boolean,
                                            ByVal nOtInt As Integer,
                                            ByVal idNodoInt As Integer,
                                            ByVal id_sintoma As String,
                                            ByVal id_modo_falla As String,
                                            ByVal fecha_r As DateTime,
                                            ByVal hr_r As DateTime,
                                            ByVal fecha_ini As DateTime,
                                            ByVal hr_ini As DateTime,
                                            ByVal fecha_fin As DateTime,
                                            ByVal hora_fin As DateTime,
                                            ByVal fecha_entrega As DateTime,
                                            ByVal hora_entrega As DateTime,
                                            ByVal duracion As String,
                                            ByVal tipo_det As String,
                                            ByVal detencion As String,
                                            ByVal desc_falla As String,
                                            ByVal desc_tecnica As String,
                                            ByVal solicitado_por As String,
                                            ByVal recibido_por As String,
                                            ByVal cerrada_por As String,
                                            ByVal tipo_trab As String,
                                            ByVal sesion As String,
                                            ByVal estado_ot As String,
                                            ByVal mant_interna As Boolean)
        com.CommandType = CommandType.StoredProcedure
        com.Parameters.AddWithValue("@n_ot", nOtInt)
        com.Parameters.AddWithValue("@id_nodo", idNodoInt)
        com.Parameters.AddWithValue("@id_tipo", If(tipo_det, String.Empty))
        com.Parameters.AddWithValue(If(esNuevo, "@tipo_trab", "@tipo_trabajo"), If(tipo_trab, String.Empty))
        com.Parameters.AddWithValue("@id_sintoma", If(id_sintoma, String.Empty))
        com.Parameters.AddWithValue("@id_modo_falla", If(id_modo_falla, String.Empty))
        Utilitarios.AgregarParametroFecha(com, "@fecha_recep", Utilitarios.SafeSqlDateStart(fecha_r))
        Utilitarios.AgregarParametroFecha(com, "@hora_recep", Utilitarios.SafeSqlTime(hr_r))
        Utilitarios.AgregarParametroFecha(com, "@fecha_ini_ot", Utilitarios.SafeSqlDateStart(fecha_ini))
        Utilitarios.AgregarParametroFecha(com, "@hora_ini_ot", Utilitarios.SafeSqlTime(hr_ini))
        Utilitarios.AgregarParametroFecha(com, "@fecha_fin_ot", Utilitarios.SafeSqlDateStart(fecha_fin))
        Utilitarios.AgregarParametroFecha(com, "@hora_fin_ot", Utilitarios.SafeSqlTime(hora_fin))
        Utilitarios.AgregarParametroFecha(com, "@fecha_entrega", Utilitarios.SafeSqlDateStart(fecha_entrega))
        Utilitarios.AgregarParametroFecha(com, "@hora_entrega", Utilitarios.SafeSqlTime(hora_entrega))
        com.Parameters.AddWithValue("@detencion", If(detencion, String.Empty))
        com.Parameters.AddWithValue("@desc_breve", If(desc_falla, String.Empty))
        com.Parameters.AddWithValue("@desc_tecnica", If(desc_tecnica, String.Empty))
        com.Parameters.AddWithValue("@tiempo_det", Math.Max(0.0R, Utilitarios.SafeDouble(duracion, 0.0R)))
        com.Parameters.AddWithValue("@per_solicita", If(solicitado_por, String.Empty))
        com.Parameters.AddWithValue("@per_recepcion", If(recibido_por, String.Empty))
        com.Parameters.AddWithValue("@per_cierre", If(cerrada_por, String.Empty))
        com.Parameters.AddWithValue("@sesion", If(String.IsNullOrWhiteSpace(sesion), "SISTEMA", sesion.Trim()))
        com.Parameters.AddWithValue("@nombre_pc", My.Computer.Name)
        com.Parameters.AddWithValue("@estado_ot", If(estado_ot, String.Empty))
        com.Parameters.AddWithValue("@mant_interna", mant_interna)
    End Sub

    Private Shared Sub LeerRespuestaSp(ByVal com As SqlCommand, ByRef cod_resp As Integer, ByRef resp As String)
        Using DR As SqlDataReader = com.ExecuteReader()
            If DR.Read() Then
                cod_resp = If(IsDBNull(DR(0)), -1, Convert.ToInt32(DR(0)))
                resp = If(DR.FieldCount > 1 AndAlso Not IsDBNull(DR(1)), DR(1).ToString(), String.Empty)
            End If
        End Using
    End Sub

    Private Shared Function EjecutarSpHijaOt(ByVal cnx As SqlConnection, ByVal tx As SqlTransaction, ByVal procName As String, ByVal configurar As Action(Of SqlCommand), ByRef errorMsg As String) As Boolean
        Using com As New SqlCommand(procName, cnx, tx)
            com.CommandType = CommandType.StoredProcedure
            configurar(com)
            Using DR As SqlDataReader = com.ExecuteReader()
                If DR.Read() AndAlso DR.FieldCount > 0 AndAlso Not IsDBNull(DR(0)) Then
                    Dim cod As Integer = 0
                    If Integer.TryParse(DR(0).ToString().Trim(), cod) AndAlso cod < 0 Then
                        errorMsg = If(DR.FieldCount > 1 AndAlso Not IsDBNull(DR(1)), DR(1).ToString(), "Error en procedimiento " & procName)
                        Return False
                    End If
                End If
            End Using
        End Using
        Return True
    End Function

    ''' <summary>
    ''' Guarda una Orden de Trabajo (abierta o cerrada, nueva o modificación) junto con personal, insumos y OT externas
    ''' dentro de una única transacción SQL atómica para evitar registros huérfanos o parcialmente guardados.
    ''' </summary>
    Public Sub GuardarOtCompleta(ByVal esNuevo As Boolean,
                                 ByVal esCerrada As Boolean,
                                 ByVal N_OT As String,
                                 ByVal id_nodo As String,
                                 ByVal id_sintoma As String,
                                 ByVal id_modo_falla As String,
                                 ByVal fecha_r As DateTime,
                                 ByVal hr_r As DateTime,
                                 ByVal fecha_ini As DateTime,
                                 ByVal hr_ini As DateTime,
                                 ByVal fecha_fin As DateTime,
                                 ByVal hora_fin As DateTime,
                                 ByVal fecha_entrega As DateTime,
                                 ByVal hora_entrega As DateTime,
                                 ByVal duracion As String,
                                 ByVal tipo_det As String,
                                 ByVal detencion As String,
                                 ByVal desc_falla As String,
                                 ByVal desc_tecnica As String,
                                 ByVal solicitado_por As String,
                                 ByVal recibido_por As String,
                                 ByVal cerrada_por As String,
                                 ByVal tipo_trab As String,
                                 ByVal sesion As String,
                                 ByVal estado_ot As String,
                                 ByVal mant_interna As Boolean,
                                 ByVal personal As IEnumerable(Of OtPersonalItem),
                                 ByVal insumos As IEnumerable(Of OtInsumoItem),
                                 ByVal externas As IEnumerable(Of OtExternaItem),
                                 ByRef cod_resp As Integer,
                                 ByRef resp As String)
        cod_resp = 0
        resp = String.Empty

        Dim autorizado As Boolean = Usuario.UsuarioAutenticado AndAlso
                                    (Usuario.EsAdministrador OrElse If(esNuevo, Usuario.PermisoIngresarOt, Usuario.PermisoModificarOt))
        If Not autorizado Then
            resp = "No posee permisos para guardar la orden de trabajo."
            Exit Sub
        End If
        If esCerrada AndAlso String.Equals(estado_ot, "nula", StringComparison.OrdinalIgnoreCase) AndAlso
           Not Usuario.EsAdministrador AndAlso Not Usuario.PermisoAnularOt Then
            resp = "No posee permisos para anular órdenes de trabajo."
            Exit Sub
        End If

        Dim nOtInt As Integer = 0
        Dim idNodoInt As Integer = 0
        If Not Utilitarios.TrySafeInt(N_OT, nOtInt) OrElse nOtInt <= 0 OrElse Not Utilitarios.TrySafeInt(id_nodo, idNodoInt) OrElse idNodoInt <= 0 Then
            resp = "El número de OT y el nodo seleccionado deben ser numéricos válidos."
            Exit Sub
        End If

        Dim conexion As New Conexion
        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using tx As SqlTransaction = cnx.BeginTransaction()
                    Try
                        Dim procCabecera As String = If(esCerrada,
                                                        If(esNuevo, "ING_OT_CERRADA", "UPD_OT_CERRADA"),
                                                        If(esNuevo, "ING_OT_ABIERTA", "UPD_OT_ABIERTA"))
                        Using com As New SqlCommand(procCabecera, cnx, tx)
                            If esCerrada Then
                                PrepararCmdOtCerrada(com, esNuevo, nOtInt, idNodoInt, id_sintoma, id_modo_falla,
                                                     fecha_r, hr_r, fecha_ini, hr_ini, fecha_fin, hora_fin, fecha_entrega, hora_entrega,
                                                     duracion, tipo_det, detencion, desc_falla, desc_tecnica, solicitado_por, recibido_por,
                                                     cerrada_por, tipo_trab, sesion, estado_ot, mant_interna)
                            Else
                                PrepararCmdOtAbierta(com, esNuevo, nOtInt, idNodoInt, id_sintoma, id_modo_falla,
                                                     fecha_r, hr_r, fecha_ini, hr_ini, tipo_det, detencion, desc_falla,
                                                     solicitado_por, recibido_por, tipo_trab, sesion, desc_tecnica, mant_interna)
                            End If
                            LeerRespuestaSp(com, cod_resp, resp)
                        End Using

                        If cod_resp <> 1 Then
                            tx.Rollback()
                            Exit Sub
                        End If

                        Dim errHijo As String = String.Empty
                        If personal IsNot Nothing Then
                            Dim spPer As String = If(esNuevo, "ING_PERSONAL_OT", "UPD_PERSONAL_OT")
                            For Each p In personal
                                Dim rutP As String = If(p.Rut, String.Empty).Trim()
                                If String.IsNullOrEmpty(rutP) Then Continue For
                                If Not EjecutarSpHijaOt(cnx, tx, spPer, Sub(c)
                                                                           c.Parameters.AddWithValue("@num_ot", nOtInt)
                                                                           c.Parameters.AddWithValue("@rut", rutP)
                                                                           c.Parameters.AddWithValue("@obs_personal", If(p.Observacion, String.Empty))
                                                                       End Sub, errHijo) Then
                                    tx.Rollback()
                                    cod_resp = 0
                                    resp = errHijo
                                    Exit Sub
                                End If
                            Next
                        End If

                        If insumos IsNot Nothing Then
                            Dim spIns As String = If(esNuevo, "ING_INSUMOS_OT", "UPD_INSUMOS_OT")
                            Dim paramIns As String = If(esNuevo, "@idinsumo", "@id_insumo")
                            For Each ins In insumos
                                Dim idInsInt As Integer = 0
                                If Not Utilitarios.TrySafeInt(ins.IdInsumo, idInsInt) OrElse idInsInt <= 0 Then Continue For
                                Dim cantInt As Integer = 0
                                If Not Utilitarios.TrySafeInt(ins.Cantidad, cantInt) OrElse cantInt <= 0 Then
                                    tx.Rollback()
                                    cod_resp = 0
                                    resp = "La cantidad del insumo " & idInsInt.ToString() & " debe ser mayor a cero."
                                    Exit Sub
                                End If
                                If Not EjecutarSpHijaOt(cnx, tx, spIns, Sub(c)
                                                                           c.Parameters.AddWithValue("@num_ot", nOtInt)
                                                                           c.Parameters.AddWithValue(paramIns, idInsInt)
                                                                           c.Parameters.AddWithValue("@cantidad", cantInt)
                                                                           c.Parameters.AddWithValue("@unid_medida", If(ins.UnidadMedida, String.Empty))
                                                                       End Sub, errHijo) Then
                                    tx.Rollback()
                                    cod_resp = 0
                                    resp = errHijo
                                    Exit Sub
                                End If
                            Next
                        End If

                        If externas IsNot Nothing Then
                            Dim spExt As String = If(esNuevo, "ING_OT_EXTERNA_OT", "UPD_OT_EXTERNA_OT")
                            Dim paramExt As String = If(esNuevo, "@num_ot_ext", "@n_ot_ext")
                            For Each ext In externas
                                Dim extInt As Integer = 0
                                If Not Utilitarios.TrySafeInt(ext.NumOtExterna, extInt) OrElse extInt <= 0 Then Continue For
                                If Not EjecutarSpHijaOt(cnx, tx, spExt, Sub(c)
                                                                           c.Parameters.AddWithValue("@num_ot", nOtInt)
                                                                           c.Parameters.AddWithValue(paramExt, extInt)
                                                                           c.Parameters.AddWithValue("@obs_ot_ext", If(ext.Observacion, String.Empty))
                                                                       End Sub, errHijo) Then
                                    tx.Rollback()
                                    cod_resp = 0
                                    resp = errHijo
                                    Exit Sub
                                End If
                            Next
                        End If

                        tx.Commit()
                    Catch
                        Try
                            tx.Rollback()
                        Catch
                        End Try
                        Throw
                    End Try
                End Using
            End Using
        Catch ex As Exception
            cod_resp = -1
            RegistroErrores.MostrarYRegistrar(ex, "Guardar Orden de Trabajo Completa")
        End Try
    End Sub

    Public Sub IngOtAbierta(ByVal N_OT As String, ByVal id_nodo As String, ByVal id_sintoma As String, ByVal id_modo_falla As String, ByVal fecha_r As DateTime, ByVal hr_r As DateTime, ByVal fecha_ini As DateTime, ByVal hr_ini As DateTime, ByVal tipo_det As String, ByVal detencion As String, ByVal desc_falla As String, ByVal solicitado_por As String, ByVal recibido_por As String, ByVal tipo_trab As String, ByVal sesion As String, ByVal desc_tecnica As String, ByVal mant_interna As Boolean, ByRef cod_resp As Integer, ByRef resp As String)
        If Not Usuario.UsuarioAutenticado OrElse (Not Usuario.EsAdministrador AndAlso Not Usuario.PermisoIngresarOt) Then
            cod_resp = 0
            resp = "No posee permisos para ingresar órdenes de trabajo."
            Exit Sub
        End If
        Dim conexion As New Conexion
        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using com As New SqlCommand("ING_OT_ABIERTA", cnx)
                    Dim nOtInt As Integer = 0
                    Dim idNodoInt As Integer = 0
                    If Not Utilitarios.TrySafeInt(N_OT, nOtInt) OrElse nOtInt <= 0 OrElse Not Utilitarios.TrySafeInt(id_nodo, idNodoInt) OrElse idNodoInt <= 0 Then
                        cod_resp = 0
                        resp = "El número de OT y el nodo seleccionado deben ser numéricos válidos."
                        Exit Sub
                    End If
                    PrepararCmdOtAbierta(com, True, nOtInt, idNodoInt, id_sintoma, id_modo_falla, fecha_r, hr_r, fecha_ini, hr_ini, tipo_det, detencion, desc_falla, solicitado_por, recibido_por, tipo_trab, sesion, desc_tecnica, mant_interna)
                    LeerRespuestaSp(com, cod_resp, resp)
                End Using
            End Using
        Catch ex As Exception
            cod_resp = -1
            RegistroErrores.MostrarYRegistrar(ex, "Ingresar OT Abierta")
        End Try
    End Sub

    Public Sub IngOtCerrada(ByVal N_OT As String, ByVal id_nodo As String, ByVal id_sintoma As String, ByVal id_modo_falla As String, ByVal fecha_r As DateTime, ByVal hr_r As DateTime, ByVal fecha_ini As DateTime, ByVal hr_ini As DateTime, ByVal fecha_fin As DateTime, ByVal hora_fin As DateTime, ByVal fecha_entrega As DateTime, ByVal hora_entrega As DateTime, ByVal duracion As String, ByVal tipo_det As String, ByVal detencion As String, ByVal desc_falla As String, ByVal desc_tecnica As String, ByVal solicitado_por As String, ByVal recibido_por As String, ByVal cerrada_por As String, ByVal tipo_trab As String, ByVal sesion As String, ByVal estado_ot As String, ByVal mant_interna As Boolean, ByRef cod_resp As Integer, ByRef resp As String)
        If Not Usuario.UsuarioAutenticado OrElse (Not Usuario.EsAdministrador AndAlso Not Usuario.PermisoIngresarOt) Then
            cod_resp = 0
            resp = "No posee permisos para ingresar órdenes de trabajo."
            Exit Sub
        End If
        Dim conexion As New Conexion
        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using com As New SqlCommand("ING_OT_CERRADA", cnx)
                    Dim nOtInt As Integer = 0
                    Dim idNodoInt As Integer = 0
                    If Not Utilitarios.TrySafeInt(N_OT, nOtInt) OrElse nOtInt <= 0 OrElse Not Utilitarios.TrySafeInt(id_nodo, idNodoInt) OrElse idNodoInt <= 0 Then
                        cod_resp = 0
                        resp = "El número de OT y el nodo seleccionado deben ser numéricos válidos."
                        Exit Sub
                    End If
                    PrepararCmdOtCerrada(com, True, nOtInt, idNodoInt, id_sintoma, id_modo_falla, fecha_r, hr_r, fecha_ini, hr_ini, fecha_fin, hora_fin, fecha_entrega, hora_entrega, duracion, tipo_det, detencion, desc_falla, desc_tecnica, solicitado_por, recibido_por, cerrada_por, tipo_trab, sesion, estado_ot, mant_interna)
                    LeerRespuestaSp(com, cod_resp, resp)
                End Using
            End Using
        Catch ex As Exception
            cod_resp = -1
            RegistroErrores.MostrarYRegistrar(ex, "Ingresar OT Cerrada")
        End Try
    End Sub

    Public Sub IngPersonalOt(ByVal rut As String, ByVal id_ot As String, ByRef obs_personal As String)
        If Not Usuario.UsuarioAutenticado OrElse (Not Usuario.EsAdministrador AndAlso Not Usuario.PermisoGuardarOt) Then Exit Sub
        Dim conexion As New Conexion
        Try
            Using cnx As New SqlConnection
                If obs_personal Is Nothing Then obs_personal = ""
                Dim obsLocal As String = obs_personal
                conexion.Conectar(cnx)
                Dim idOtInt As Integer = 0
                If Not Utilitarios.TrySafeInt(id_ot, idOtInt) Then Exit Sub
                Dim dummyErr As String = String.Empty
                EjecutarSpHijaOt(cnx, Nothing, "ING_PERSONAL_OT", Sub(c)
                                                                       c.Parameters.AddWithValue("@num_ot", idOtInt)
                                                                       c.Parameters.AddWithValue("@rut", If(rut, String.Empty).Trim())
                                                                       c.Parameters.AddWithValue("@obs_personal", obsLocal)
                                                                   End Sub, dummyErr)
            End Using
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Ingresar Personal OT")
        End Try
    End Sub

    Public Sub IngOtExterna(ByVal num_ot As String, ByVal num_ot_ext As String, ByVal obs_ot_ext As String)
        If Not Usuario.UsuarioAutenticado OrElse (Not Usuario.EsAdministrador AndAlso Not Usuario.PermisoGuardarOt) Then Exit Sub
        Dim conexion As New Conexion
        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Dim numOtInt, numOtExtInt As Integer
                If Not Utilitarios.TrySafeInt(num_ot, numOtInt) OrElse Not Utilitarios.TrySafeInt(num_ot_ext, numOtExtInt) Then Exit Sub
                Dim dummyErr As String = String.Empty
                EjecutarSpHijaOt(cnx, Nothing, "ING_OT_EXTERNA_OT", Sub(c)
                                                                         c.Parameters.AddWithValue("@num_ot", numOtInt)
                                                                         c.Parameters.AddWithValue("@num_ot_ext", numOtExtInt)
                                                                         c.Parameters.AddWithValue("@obs_ot_ext", If(obs_ot_ext, String.Empty))
                                                                     End Sub, dummyErr)
            End Using
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Ingresar OT Externa")
        End Try
    End Sub

    Public Sub IngInsumosOt(ByVal num_ot As String, ByVal id_insumo As String, ByVal cantidad As String, ByVal unid_medida As String)
        If Not Usuario.UsuarioAutenticado OrElse (Not Usuario.EsAdministrador AndAlso Not Usuario.PermisoGuardarOt) Then Exit Sub
        Dim conexion As New Conexion
        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Dim numOtInt, idInsInt As Integer
                If Not Utilitarios.TrySafeInt(num_ot, numOtInt) OrElse Not Utilitarios.TrySafeInt(id_insumo, idInsInt) Then Exit Sub
                Dim dummyErr As String = String.Empty
                EjecutarSpHijaOt(cnx, Nothing, "ING_INSUMOS_OT", Sub(c)
                                                                      c.Parameters.AddWithValue("@num_ot", numOtInt)
                                                                      c.Parameters.AddWithValue("@idinsumo", idInsInt)
                                                                      c.Parameters.AddWithValue("@cantidad", Utilitarios.SafeInt(cantidad, 0))
                                                                      c.Parameters.AddWithValue("@unid_medida", If(unid_medida, String.Empty))
                                                                  End Sub, dummyErr)
            End Using
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Ingresar Insumos OT")
        End Try
    End Sub

    Public Sub UpdOtAbierta(ByVal N_OT As String, ByVal id_nodo As String, ByVal id_sintoma As String, ByVal id_modo_falla As String, ByVal fecha_r As DateTime, ByVal hr_r As DateTime, ByVal fecha_ini As DateTime, ByVal hr_ini As DateTime, ByVal tipo_det As String, ByVal detencion As String, ByVal desc_falla As String, ByVal solicitado_por As String, ByVal recibido_por As String, ByVal tipo_trab As String, ByVal sesion As String, ByVal mant_interna As Boolean, ByVal desc_tecnica As String, ByRef cod_resp As Integer, ByRef resp As String)
        If Not Usuario.UsuarioAutenticado OrElse (Not Usuario.EsAdministrador AndAlso Not Usuario.PermisoModificarOt) Then
            cod_resp = 0
            resp = "No posee permisos para modificar órdenes de trabajo."
            Exit Sub
        End If
        Dim conexion As New Conexion
        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using com As New SqlCommand("UPD_OT_ABIERTA", cnx)
                    Dim nOtInt As Integer = 0
                    Dim idNodoInt As Integer = 0
                    If Not Utilitarios.TrySafeInt(N_OT, nOtInt) OrElse nOtInt <= 0 OrElse Not Utilitarios.TrySafeInt(id_nodo, idNodoInt) OrElse idNodoInt <= 0 Then
                        cod_resp = 0
                        resp = "El número de OT y el nodo seleccionado deben ser numéricos válidos."
                        Exit Sub
                    End If
                    PrepararCmdOtAbierta(com, False, nOtInt, idNodoInt, id_sintoma, id_modo_falla, fecha_r, hr_r, fecha_ini, hr_ini, tipo_det, detencion, desc_falla, solicitado_por, recibido_por, tipo_trab, sesion, desc_tecnica, mant_interna)
                    LeerRespuestaSp(com, cod_resp, resp)
                End Using
            End Using
        Catch ex As Exception
            cod_resp = -1
            RegistroErrores.MostrarYRegistrar(ex, "Actualizar OT Abierta")
        End Try
    End Sub

    Public Sub UpdOtCerrada(ByVal N_OT As String, ByVal id_nodo As String, ByVal id_sintoma As String, ByVal id_modo_falla As String, ByVal fecha_r As DateTime, ByVal hr_r As DateTime, ByVal fecha_ini As DateTime, ByVal hr_ini As DateTime, ByVal fecha_fin As DateTime, ByVal hora_fin As DateTime, ByVal fecha_entrega As DateTime, ByVal hora_entrega As DateTime, ByVal duracion As String, ByVal tipo_det As String, ByVal detencion As String, ByVal desc_falla As String, ByVal desc_tecnica As String, ByVal solicitado_por As String, ByVal recibido_por As String, ByVal cerrada_por As String, ByVal tipo_trab As String, ByVal sesion As String, ByVal estado_ot As String, ByVal mant_interna As Boolean, ByRef cod_resp As Integer, ByRef resp As String)
        If Not Usuario.UsuarioAutenticado OrElse (Not Usuario.EsAdministrador AndAlso Not Usuario.PermisoModificarOt) Then
            cod_resp = 0
            resp = "No posee permisos para modificar órdenes de trabajo."
            Exit Sub
        End If
        Dim conexion As New Conexion
        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using com As New SqlCommand("UPD_OT_CERRADA", cnx)
                    Dim nOtInt As Integer = 0
                    Dim idNodoInt As Integer = 0
                    If Not Utilitarios.TrySafeInt(N_OT, nOtInt) OrElse nOtInt <= 0 OrElse Not Utilitarios.TrySafeInt(id_nodo, idNodoInt) OrElse idNodoInt <= 0 Then
                        cod_resp = 0
                        resp = "El número de OT y el nodo seleccionado deben ser numéricos válidos."
                        Exit Sub
                    End If
                    PrepararCmdOtCerrada(com, False, nOtInt, idNodoInt, id_sintoma, id_modo_falla, fecha_r, hr_r, fecha_ini, hr_ini, fecha_fin, hora_fin, fecha_entrega, hora_entrega, duracion, tipo_det, detencion, desc_falla, desc_tecnica, solicitado_por, recibido_por, cerrada_por, tipo_trab, sesion, estado_ot, mant_interna)
                    LeerRespuestaSp(com, cod_resp, resp)
                End Using
            End Using
        Catch ex As Exception
            cod_resp = -1
            RegistroErrores.MostrarYRegistrar(ex, "Actualizar OT Cerrada")
        End Try
    End Sub

    Public Sub UpdPersonalOt(ByVal N_OT As String, ByVal rut As String, ByVal obs_personal As String)
        If Not Usuario.UsuarioAutenticado OrElse (Not Usuario.EsAdministrador AndAlso Not Usuario.PermisoModificarOt) Then Exit Sub
        Dim conexion As New Conexion
        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Dim nOtInt As Integer = 0
                If Not Utilitarios.TrySafeInt(N_OT, nOtInt) Then Exit Sub
                Dim dummyErr As String = String.Empty
                EjecutarSpHijaOt(cnx, Nothing, "UPD_PERSONAL_OT", Sub(c)
                                                                       c.Parameters.AddWithValue("@num_ot", nOtInt)
                                                                       c.Parameters.AddWithValue("@rut", If(rut, String.Empty).Trim())
                                                                       c.Parameters.AddWithValue("@obs_personal", If(obs_personal, String.Empty))
                                                                   End Sub, dummyErr)
            End Using
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Actualizar Personal OT")
        End Try
    End Sub

    Public Sub UpdInsumosOt(ByVal N_OT As String, ByVal id_insumo As String, ByVal cantidad As String, ByVal unid_medida As String)
        If Not Usuario.UsuarioAutenticado OrElse (Not Usuario.EsAdministrador AndAlso Not Usuario.PermisoModificarOt) Then Exit Sub
        Dim conexion As New Conexion
        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Dim nOtInt, idInsInt As Integer
                If Not Utilitarios.TrySafeInt(N_OT, nOtInt) OrElse Not Utilitarios.TrySafeInt(id_insumo, idInsInt) Then Exit Sub
                Dim dummyErr As String = String.Empty
                EjecutarSpHijaOt(cnx, Nothing, "UPD_INSUMOS_OT", Sub(c)
                                                                      c.Parameters.AddWithValue("@num_ot", nOtInt)
                                                                      c.Parameters.AddWithValue("@id_insumo", idInsInt)
                                                                      c.Parameters.AddWithValue("@cantidad", Utilitarios.SafeInt(cantidad, 0))
                                                                      c.Parameters.AddWithValue("@unid_medida", If(unid_medida, String.Empty))
                                                                  End Sub, dummyErr)
            End Using
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Actualizar Insumos OT")
        End Try
    End Sub

    Public Sub UpdOtExterna(ByVal N_OT As String, ByVal num_ot_ext As String, ByVal obs_ot_ext As String)
        If Not Usuario.UsuarioAutenticado OrElse (Not Usuario.EsAdministrador AndAlso Not Usuario.PermisoModificarOt) Then Exit Sub
        Dim conexion As New Conexion
        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Dim nOtInt, numOtExtInt As Integer
                If Not Utilitarios.TrySafeInt(N_OT, nOtInt) OrElse Not Utilitarios.TrySafeInt(num_ot_ext, numOtExtInt) Then Exit Sub
                Dim dummyErr As String = String.Empty
                EjecutarSpHijaOt(cnx, Nothing, "UPD_OT_EXTERNA_OT", Sub(c)
                                                                         c.Parameters.AddWithValue("@num_ot", nOtInt)
                                                                         c.Parameters.AddWithValue("@n_ot_ext", numOtExtInt)
                                                                         c.Parameters.AddWithValue("@obs_ot_ext", If(obs_ot_ext, String.Empty))
                                                                     End Sub, dummyErr)
            End Using
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Actualizar OT Externa")
        End Try
    End Sub


    Public Sub CrgCmbDetencion(ByRef combo As ComboBox)
        With combo
            .Items.Clear()
            .Items.Add("SI")
            .Items.Add("NO")
            If .Items.Count > 0 Then .Text = .Items(0).ToString()
        End With
    End Sub

    Public Sub CrgCmbTipoDet(ByRef combo As ComboBox)
        With combo
            .Items.Clear()
            .Items.Add("Mecánica")
            .Items.Add("Eléctrica")
            .Items.Add("Electrónica")
            .Items.Add("Soldadura")
            .Items.Add("Servicios Generales")
            If .Items.Count > 0 Then .Text = .Items(0).ToString()
        End With
    End Sub

    Public Sub CrgOrdenTrabajo(ByVal num_ot As String, ByRef DS As DataSet)
        Dim conexion As New Conexion

        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using DA As New SqlDataAdapter("CRG_ORDEN_TRABAJO", cnx)
                    DA.SelectCommand.CommandType = CommandType.StoredProcedure
                    Dim numOtInt As Integer = 0
                    If Not Utilitarios.TrySafeInt(num_ot, numOtInt) Then Exit Sub
                    Dim p_num_ot As SqlParameter = DA.SelectCommand.Parameters.AddWithValue("@num_ot", numOtInt)

                    DA.Fill(DS)
                End Using
            End Using
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Cargar Orden Trabajo")
        End Try
    End Sub


    Public Sub CrgPersonalOt(ByVal num_ot As String, ByRef DS As DataSet)
        Dim conexion As New Conexion

        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using DA As New SqlDataAdapter("CRG_PERSONAL_OT", cnx)
                    DA.SelectCommand.CommandType = CommandType.StoredProcedure
                    Dim numOtInt As Integer = 0
                    If Not Utilitarios.TrySafeInt(num_ot, numOtInt) Then Exit Sub
                    Dim p_num_ot As SqlParameter = DA.SelectCommand.Parameters.AddWithValue("@num_ot", numOtInt)

                    DA.Fill(DS)
                End Using
            End Using
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Cargar Personal OT")
        End Try
    End Sub


    Public Sub CrgOtExterna(ByVal num_ot As String, ByRef DS As DataSet)
        Dim conexion As New Conexion

        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using DA As New SqlDataAdapter("CRG_OT_EXTERNA_OT", cnx)
                    DA.SelectCommand.CommandType = CommandType.StoredProcedure
                    Dim numOtInt As Integer = 0
                    If Not Utilitarios.TrySafeInt(num_ot, numOtInt) Then Exit Sub
                    Dim p_num_ot As SqlParameter = DA.SelectCommand.Parameters.AddWithValue("@num_ot", numOtInt)

                    DA.Fill(DS)
                End Using
            End Using
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Cargar OT Externa")
        End Try
    End Sub


    Public Sub CrgInsumosOt(ByVal num_ot As String, ByRef DS As DataSet)
        Dim conexion As New Conexion

        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using DA As New SqlDataAdapter("CRG_INSUMOS_OT", cnx)
                    DA.SelectCommand.CommandType = CommandType.StoredProcedure
                    Dim numOtInt As Integer = 0
                    If Not Utilitarios.TrySafeInt(num_ot, numOtInt) Then Exit Sub
                    Dim p_num_ot As SqlParameter = DA.SelectCommand.Parameters.AddWithValue("@num_ot", numOtInt)

                    DA.Fill(DS)
                End Using
            End Using
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Cargar Insumos OT")
        End Try
    End Sub


    Public Sub LimpiarFrmOt()
        Dim formato_grid As New FormatoGrillas
        Dim i As Integer = 0

        With frm_OT
            .txtNot.Clear()
            .dt_fecha_rec.ResetText()
            .dt_hr_rec.ResetText()
            .dt_fecha_ini.ResetText()
            .dt_hr_ini.ResetText()
            .text_turno.Clear()
            .cmb_Tipo_Det.SelectedIndex = -1
            .cmb_Tipo_Det.Text = String.Empty
            .cmb_det.SelectedIndex = -1
            .cmb_det.Text = String.Empty
            .cmb_Tipo_trab.SelectedIndex = -1
            .cmb_Tipo_trab.Text = String.Empty
            .cmbSintoma.SelectedIndex = -1
            .cmbSintoma.Text = String.Empty
            .cmbFalla.SelectedIndex = -1
            .cmbFalla.Text = String.Empty
            .txtRecibidoPor.Clear()
            .txtSolicitadoPor.Clear()
            .text_des_falla.Clear()
            .dt_fecha_ter.ResetText()
            .dt_hr_ter.ResetText()
            .dt_fecha_cierre.ResetText()
            .dt_hr_cierre.ResetText()
            .txtDuracionOt.Clear()
            .txtDescTrab.Clear()
            .txtCerradoPor.Clear()
            .txtBuscarNodo.Clear()
            .chkOtCierre.Checked = False
            If .cmbEstadoOt.Items.Count > 0 Then .cmbEstadoOt.Text = .cmbEstadoOt.Items(0).ToString()
            .cmbEstadoOt.Enabled = False
            .chkOtMpInterna.Checked = False
            .btn_guardar.Enabled = Usuario.PermisoGuardarOt
            .btn_eliminar.Enabled = Usuario.PermisoEliminarOt
            ' -------------------- LIMPIA LAS GRILLAS Y LOS VINCULOS DE DATOS DEL FORMULARIO -------------------------

            If .DSPOT.Tables.Count > 0 Then .DSPOT.Tables.Clear()
            .grillaPersonalOt.DataSource = Nothing
            .grillaPersonalOt.Columns.Clear()
            formato_grid.grillasOT(.grillaPersonalOt)

            If .DSIOT.Tables.Count > 0 Then .DSIOT.Tables.Clear()
            .grillaInsumosOt.DataSource = Nothing
            For idx As Integer = .grillaInsumosOt.RowCount - 1 To 0 Step -1
                If Not .grillaInsumosOt.Rows(idx).IsNewRow Then
                    .grillaInsumosOt.Rows.RemoveAt(idx)
                End If
            Next
            formato_grid.grillasOT(.grillaInsumosOt)

            If .DSOEXOT.Tables.Count > 0 Then .DSOEXOT.Tables.Clear()
            .grillaOtExternas.DataSource = Nothing
            .grillaOtExternas.Columns.Clear()
            formato_grid.grillasOT(.grillaOtExternas)

            If .chkOtCierre.Enabled = False Then
                .chkOtCierre.Enabled = True
            End If
            '----------------------------------------------------------------------------------------------------------

            '----------------------- LIMPIA EL NODO SELECCIONADO Y REFRESCA EL ARBOL PARA LIMPIAR ---------------------
            Nodo.LimpiarResaltadoNodos(.arbol3.Nodes)
            .arbol3.SelectedNode = Nothing
            If .arbol3.Nodes.Count > 0 Then
                .arbol3.Nodes(0).Collapse()
            End If
            .id_nodo_ot_select = ""
            .nodo_anterior = ""
            .nodo_anterior2 = ""
            .ot_cargada_actual = ""

            '------------------------------------------------------------------------------------------------------------
            .form_limpio = True
        End With
    End Sub

    Public Function BuscarNumOt(ByVal num_ot As String) As String
        Dim conexion As New Conexion
        Dim resp As String = ""
        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using com As New SqlCommand("BUSCAR_NUM_OT", cnx)
                    com.CommandType = CommandType.StoredProcedure
                    Dim numOtInt As Integer = 0
                    If Not Utilitarios.TrySafeInt(num_ot, numOtInt) Then Return String.Empty
                    Dim p_num_ot As SqlParameter = com.Parameters.AddWithValue("@num_ot", numOtInt)

                    Using DR As SqlDataReader = com.ExecuteReader
                        If DR.Read Then
                            If Not IsDBNull(DR(0)) AndAlso Convert.ToInt32(DR(0)) = 1 AndAlso DR.FieldCount > 1 AndAlso Not IsDBNull(DR(1)) Then
                                resp = DR(1).ToString()
                            Else
                                resp = ""
                            End If
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Buscar N° OT")
        End Try
        Return resp
    End Function

    Public Sub DelOrdenTrabajo(ByVal N_OT As String, ByVal sesion As String, ByRef cod_resp As Integer, ByRef resp As String)
        If Not Usuario.UsuarioAutenticado OrElse (Not Usuario.EsAdministrador AndAlso Not Usuario.PermisoEliminarOt) Then
            cod_resp = 0
            resp = "No posee permisos para eliminar órdenes de trabajo."
            Exit Sub
        End If
        Dim conexion As New Conexion
        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using com As New SqlCommand("DEL_ORDEN_TRABAJO", cnx)
                    com.CommandType = CommandType.StoredProcedure

                    Dim nOtInt As Integer = 0
                    If Not Utilitarios.TrySafeInt(N_OT, nOtInt) Then
                        cod_resp = 0
                        resp = "El número de OT debe ser un valor numérico válido."
                        Exit Sub
                    End If
                    Dim p_n_ot As SqlParameter = com.Parameters.AddWithValue("@num_ot", nOtInt)
                    Dim p_sesion As SqlParameter = com.Parameters.AddWithValue("@sesion", sesion)
                    Dim p_nombre_pc As SqlParameter = com.Parameters.AddWithValue("@nombre_pc", My.Computer.Name)

                    Using DR As SqlDataReader = com.ExecuteReader
                        If DR.Read() Then
                            cod_resp = If(IsDBNull(DR(0)), -1, Convert.ToInt32(DR(0)))
                            resp = If(DR.FieldCount > 1 AndAlso Not IsDBNull(DR(1)), DR(1).ToString(), String.Empty)
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            cod_resp = -1
            RegistroErrores.MostrarYRegistrar(ex, "Eliminar Orden Trabajo")
        End Try
    End Sub


    Public Sub DelPersonalOt(ByVal N_OT As String, ByVal rut As String, ByRef cod_resp As Integer, ByRef resp As String)
        If Not Usuario.UsuarioAutenticado OrElse (Not Usuario.EsAdministrador AndAlso Not Usuario.PermisoGuardarOt AndAlso Not Usuario.PermisoEliminarOt) Then
            cod_resp = 0
            resp = "No posee permisos para modificar personal de OT."
            Exit Sub
        End If
        Dim conexion As New Conexion
        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using com As New SqlCommand("DEL_PERSONAL_OT", cnx)
                    com.CommandType = CommandType.StoredProcedure

                    Dim nOtInt As Integer = 0
                    If Not Utilitarios.TrySafeInt(N_OT, nOtInt) Then Exit Sub
                    Dim p_n_ot As SqlParameter = com.Parameters.AddWithValue("@num_ot", nOtInt)
                    Dim p_rut As SqlParameter = com.Parameters.AddWithValue("@rut", rut)

                    Using DR As SqlDataReader = com.ExecuteReader
                        If DR.Read() Then
                            cod_resp = If(IsDBNull(DR(0)), -1, Convert.ToInt32(DR(0)))
                            resp = If(DR.FieldCount > 1 AndAlso Not IsDBNull(DR(1)), DR(1).ToString(), String.Empty)
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            cod_resp = -1
            RegistroErrores.MostrarYRegistrar(ex, "Eliminar Personal OT")
        End Try
    End Sub


    Public Sub DelOtExterna(ByVal N_OT As String, ByVal num_ot_ext As String, ByRef cod_resp As Integer, ByRef resp As String)
        If Not Usuario.UsuarioAutenticado OrElse (Not Usuario.EsAdministrador AndAlso Not Usuario.PermisoGuardarOt AndAlso Not Usuario.PermisoEliminarOt) Then
            cod_resp = 0
            resp = "No posee permisos para eliminar OT externas."
            Exit Sub
        End If
        Dim conexion As New Conexion
        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using com As New SqlCommand("DEL_OT_EXTERNA_OT", cnx)
                    com.CommandType = CommandType.StoredProcedure

                    Dim nOtInt As Integer = 0
                    Dim numOtExtInt As Integer = 0
                    If Not Utilitarios.TrySafeInt(N_OT, nOtInt) OrElse Not Utilitarios.TrySafeInt(num_ot_ext, numOtExtInt) Then Exit Sub
                    Dim p_n_ot As SqlParameter = com.Parameters.AddWithValue("@num_ot", nOtInt)
                    Dim p_rut As SqlParameter = com.Parameters.AddWithValue("@num_ot_ext", numOtExtInt)

                    Using DR As SqlDataReader = com.ExecuteReader
                        If DR.Read() Then
                            cod_resp = If(IsDBNull(DR(0)), -1, Convert.ToInt32(DR(0)))
                            resp = If(DR.FieldCount > 1 AndAlso Not IsDBNull(DR(1)), DR(1).ToString(), String.Empty)
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            cod_resp = -1
            RegistroErrores.MostrarYRegistrar(ex, "Eliminar OT Externa")
        End Try
    End Sub


    Public Sub DelInsumoOt(ByVal N_OT As String, ByVal id_insumo As String, ByRef cod_resp As Integer, ByRef resp As String)
        If Not Usuario.UsuarioAutenticado OrElse (Not Usuario.EsAdministrador AndAlso Not Usuario.PermisoGuardarOt AndAlso Not Usuario.PermisoEliminarOt) Then
            cod_resp = 0
            resp = "No posee permisos para eliminar insumos de OT."
            Exit Sub
        End If
        Dim conexion As New Conexion
        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using com As New SqlCommand("DEL_INSUMO_OT", cnx)
                    com.CommandType = CommandType.StoredProcedure

                    Dim nOtInt As Integer = 0
                    Dim idInsInt As Integer = 0
                    If Not Utilitarios.TrySafeInt(N_OT, nOtInt) OrElse Not Utilitarios.TrySafeInt(id_insumo, idInsInt) Then Exit Sub
                    Dim p_n_ot As SqlParameter = com.Parameters.AddWithValue("@num_ot", nOtInt)
                    Dim p_rut As SqlParameter = com.Parameters.AddWithValue("@id_insumo", idInsInt)

                    Using DR As SqlDataReader = com.ExecuteReader
                        If DR.Read() Then
                            cod_resp = If(IsDBNull(DR(0)), -1, Convert.ToInt32(DR(0)))
                            resp = If(DR.FieldCount > 1 AndAlso Not IsDBNull(DR(1)), DR(1).ToString(), String.Empty)
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            cod_resp = -1
            RegistroErrores.MostrarYRegistrar(ex, "Eliminar Insumo OT")
        End Try
    End Sub


    Private Shared _cacheAutocompletarPersonal As AutoCompleteStringCollection = Nothing
    Private Shared ReadOnly _cachePersonalLock As New Object()

    Public Shared Sub InvalidarCachePersonal()
        SyncLock _cachePersonalLock
            _cacheAutocompletarPersonal = Nothing
        End SyncLock
    End Sub

    Public Shared Function ObtenerColeccionAutocompletarPersonal() As AutoCompleteStringCollection
        SyncLock _cachePersonalLock
            If _cacheAutocompletarPersonal IsNot Nothing AndAlso _cacheAutocompletarPersonal.Count > 0 Then
                Return _cacheAutocompletarPersonal
            End If
        End SyncLock

        Dim coleccion As New AutoCompleteStringCollection
        Dim conexion As New Conexion
        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using com As New SqlCommand("AUTOCOMPLETAR_PERSONAL", cnx)
                    com.CommandType = CommandType.StoredProcedure
                    Using dr As SqlDataReader = com.ExecuteReader()
                        While dr.Read()
                            If dr.FieldCount > 1 AndAlso Not dr.IsDBNull(1) Then
                                coleccion.Add(dr(1).ToString())
                            End If
                        End While
                    End Using
                End Using
            End Using
            SyncLock _cachePersonalLock
                _cacheAutocompletarPersonal = coleccion
            End SyncLock
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Obtener Colección Autocompletar Personal")
        End Try
        Return coleccion
    End Function

    Public Sub autocompletar_personal(ByRef textbox As TextBox)
        If textbox Is Nothing Then Exit Sub
        Try
            Dim coleccion As AutoCompleteStringCollection = ObtenerColeccionAutocompletarPersonal()
            textbox.AutoCompleteMode = AutoCompleteMode.Suggest
            textbox.AutoCompleteSource = AutoCompleteSource.CustomSource
            textbox.AutoCompleteCustomSource = coleccion
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Autocompletar Personal")
        End Try
    End Sub

    Public Sub autocompletar_personal(ParamArray textboxes() As TextBox)
        If textboxes Is Nothing OrElse textboxes.Length = 0 Then Exit Sub
        Try
            Dim coleccion As AutoCompleteStringCollection = ObtenerColeccionAutocompletarPersonal()
            For Each txt In textboxes
                If txt IsNot Nothing Then
                    txt.AutoCompleteMode = AutoCompleteMode.Suggest
                    txt.AutoCompleteSource = AutoCompleteSource.CustomSource
                    txt.AutoCompleteCustomSource = coleccion
                End If
            Next
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Autocompletar Personal")
        End Try
    End Sub


    Private Shared Function ValidarGrillasOtHijas() As String
        Dim msje As String = String.Empty
        With frm_OT
            For i As Integer = 0 To .grillaPersonalOt.RowCount - 1
                Dim row = .grillaPersonalOt.Rows(i)
                If row.IsNewRow Then Continue For
                Dim vRut As String = If(row.Cells(0).Value Is Nothing OrElse IsDBNull(row.Cells(0).Value), String.Empty, row.Cells(0).Value.ToString().Trim())
                If String.IsNullOrWhiteSpace(vRut) Then
                    msje &= "Debe ingresar una persona en la fila " & (i + 1) & Environment.NewLine
                End If
            Next

            For i As Integer = 0 To .grillaInsumosOt.RowCount - 1
                Dim row = .grillaInsumosOt.Rows(i)
                If row.IsNewRow Then Continue For
                Dim vCod As String = If(row.Cells(0).Value Is Nothing OrElse IsDBNull(row.Cells(0).Value), String.Empty, row.Cells(0).Value.ToString().Trim())
                Dim vCant As String = If(row.Cells.Count > 3 AndAlso row.Cells(3).Value IsNot Nothing AndAlso Not IsDBNull(row.Cells(3).Value), row.Cells(3).Value.ToString().Trim(), String.Empty)
                Dim cantInt As Integer = 0
                If Not String.IsNullOrEmpty(vCod) AndAlso (Not Utilitarios.TrySafeInt(vCant, cantInt) OrElse cantInt <= 0) Then
                    msje &= "Debe ingresar una cantidad entera mayor a 0 en el insumo fila " & (i + 1) & Environment.NewLine
                End If
            Next

            For i As Integer = 0 To .grillaOtExternas.RowCount - 1
                Dim row = .grillaOtExternas.Rows(i)
                If row.IsNewRow Then Continue For
                Dim vExt As String = If(row.Cells(0).Value Is Nothing OrElse IsDBNull(row.Cells(0).Value), String.Empty, row.Cells(0).Value.ToString().Trim())
                Dim extInt As Integer = 0
                If String.IsNullOrEmpty(vExt) OrElse Not Utilitarios.TrySafeInt(vExt, extInt) OrElse extInt <= 0 Then
                    msje &= "El número de OT externa en fila " & (i + 1) & " debe ser numérico válido." & Environment.NewLine
                End If
            Next
        End With
        Return msje
    End Function

    Public Function validarOtAbierta() As String
        Dim resp As String = ""

        With frm_OT
            If String.IsNullOrWhiteSpace(.id_nodo_ot_select) Then
                resp = "Debe seleccionar un nodo del árbol" & Environment.NewLine
            End If

            Dim nOtInt As Integer = 0
            If String.IsNullOrWhiteSpace(.txtNot.Text) OrElse Not Utilitarios.TrySafeInt(.txtNot.Text, nOtInt) OrElse nOtInt <= 0 Then
                resp &= "Debe ingresar un número de orden de trabajo numérico válido" & Environment.NewLine
            End If

            If String.IsNullOrWhiteSpace(.txtRecibidoPor.Text) Then
                resp &= "Debe ingresar el personal que recibe la orden" & Environment.NewLine
            End If

            If String.IsNullOrWhiteSpace(.txtSolicitadoPor.Text) Then
                resp &= "Debe ingresar el personal que solicita la orden" & Environment.NewLine
            End If

            If String.IsNullOrWhiteSpace(.text_des_falla.Text) Then
                resp &= "Debe ingresar una descripción breve" & Environment.NewLine
            End If

            resp &= ValidarGrillasOtHijas()
        End With

        Return resp
    End Function

    Public Function validarOtCerrada() As String
        Dim resp As String = ""
        Dim fecha_hora_recepcion As DateTime
        Dim fecha_hora_inicio As DateTime
        Dim fecha_hora_termino As DateTime
        Dim fecha_hora_cierre As DateTime

        With frm_OT
            fecha_hora_recepcion = .dt_fecha_rec.Value.Date.Add(New TimeSpan(.dt_hr_rec.Value.Hour, .dt_hr_rec.Value.Minute, 0))
            fecha_hora_inicio = .dt_fecha_ini.Value.Date.Add(New TimeSpan(.dt_hr_ini.Value.Hour, .dt_hr_ini.Value.Minute, 0))
            fecha_hora_termino = .dt_fecha_ter.Value.Date.Add(New TimeSpan(.dt_hr_ter.Value.Hour, .dt_hr_ter.Value.Minute, 0))
            fecha_hora_cierre = .dt_fecha_cierre.Value.Date.Add(New TimeSpan(.dt_hr_cierre.Value.Hour, .dt_hr_cierre.Value.Minute, 0))

            If String.IsNullOrWhiteSpace(.id_nodo_ot_select) Then
                resp = "Debe seleccionar un nodo del árbol" & Environment.NewLine
            End If

            Dim nOtInt As Integer = 0
            If String.IsNullOrWhiteSpace(.txtNot.Text) OrElse Not Utilitarios.TrySafeInt(.txtNot.Text, nOtInt) OrElse nOtInt <= 0 Then
                resp &= "Debe ingresar un número de orden de trabajo numérico válido" & Environment.NewLine
            End If

            If String.IsNullOrWhiteSpace(.txtRecibidoPor.Text) Then
                resp &= "Debe ingresar el personal que recibe la orden" & Environment.NewLine
            End If

            If String.IsNullOrWhiteSpace(.txtSolicitadoPor.Text) Then
                resp &= "Debe ingresar el personal que solicita la orden" & Environment.NewLine
            End If

            If String.IsNullOrWhiteSpace(.text_des_falla.Text) Then
                resp &= "Debe ingresar una descripción breve" & Environment.NewLine
            End If

            If String.IsNullOrWhiteSpace(.txtCerradoPor.Text) Then
                resp &= "Debe ingresar la persona que cierra la orden de trabajo" & Environment.NewLine
            End If

            If fecha_hora_inicio > fecha_hora_termino Then
                resp &= "La fecha de inicio no puede ser mayor a la fecha de término" & Environment.NewLine
            End If

            If fecha_hora_recepcion > fecha_hora_cierre Then
                resp &= "La fecha de recepción no puede ser mayor a la fecha de cierre" & Environment.NewLine
            End If

            If fecha_hora_termino > fecha_hora_cierre Then
                resp &= "La fecha de término no puede ser mayor a la fecha de cierre" & Environment.NewLine
            End If

            Dim esNula As Boolean = String.Equals(.cmbEstadoOt.Text.Trim(), "NULA", StringComparison.OrdinalIgnoreCase)
            Dim duracionVal As Double = 0.0R
            If Not Utilitarios.TrySafeDouble(.txtDuracionOt.Text, duracionVal) OrElse If(esNula, duracionVal < 0.0R, duracionVal <= 0.0R) Then
                resp &= If(esNula, "El tiempo de duración no puede ser negativo", "El tiempo de duración debe ser mayor a cero") & Environment.NewLine
            End If

            resp &= ValidarGrillasOtHijas()
        End With

        Return resp
    End Function

    Public Sub infOt(ByVal nodo_padre As String, ByVal num_ot As String, ByVal fecha_inicio As DateTime, ByVal fecha_fin As DateTime, ByVal estado As String, ByVal detencion As String, ByRef opcion As Integer, ByVal tipo_trabajo As String, ByVal tipo_detencion As String, ByRef DST As DataSet)
        Dim conexion As New Conexion
        If num_ot = "" Then
            num_ot = "0"
        End If
        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using DA As New SqlDataAdapter("INF_OT_2", cnx)
                    DA.SelectCommand.CommandType = CommandType.StoredProcedure
                    Dim idNodoPadreInf As Integer = Utilitarios.SafeInt(nodo_padre, 1)
                    If idNodoPadreInf <= 0 Then idNodoPadreInf = 1
                    Dim p_nodo_padre As SqlParameter = DA.SelectCommand.Parameters.AddWithValue("@nodo_padre", idNodoPadreInf)
                    Dim p_num_ot As SqlParameter = DA.SelectCommand.Parameters.AddWithValue("@num_ot", Utilitarios.SafeInt(num_ot, 0))

                    ' Rango corregido para abarcar todo el día
                    Utilitarios.AgregarParametroFecha(DA.SelectCommand, "@fecha_inicio_ot", Utilitarios.SafeSqlDateStart(fecha_inicio))
                    Utilitarios.AgregarParametroFecha(DA.SelectCommand, "@fecha_fin_ot", Utilitarios.SafeSqlDateEnd(fecha_fin))

                    Dim p_estado As SqlParameter = DA.SelectCommand.Parameters.AddWithValue("@estado", If(estado, String.Empty))
                    Dim p_detencion As SqlParameter = DA.SelectCommand.Parameters.AddWithValue("@detencion", If(detencion, String.Empty))
                    Dim p_opcion As SqlParameter = DA.SelectCommand.Parameters.AddWithValue("@opcion", opcion)
                    Dim p_tipo_trabajo As SqlParameter = DA.SelectCommand.Parameters.AddWithValue("@tipo_trabajo", If(tipo_trabajo, String.Empty))
                    Dim p_tipo_detencion As SqlParameter = DA.SelectCommand.Parameters.AddWithValue("@tipo_detencion", If(tipo_detencion, String.Empty))

                    DA.Fill(DST)
                End Using
            End Using
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Informe OT")
        End Try
    End Sub


    Public Sub infOtHistorico(ByVal nodo_padre As String, ByVal num_ot As String, ByVal fecha_inicio As DateTime, ByVal fecha_fin As DateTime, ByVal estado As String, ByVal detencion As String, ByRef opcion As Integer, ByVal tipo_trabajo As String, ByVal tipo_detencion As String, ByRef DST As DataSet)
        Dim conexion As New Conexion
        If num_ot = "" Then
            num_ot = "0"
        End If
        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using DA As New SqlDataAdapter("INF_OT_HISTORICO", cnx)
                    DA.SelectCommand.CommandType = CommandType.StoredProcedure
                    Dim idNodoPadreInf As Integer = Utilitarios.SafeInt(nodo_padre, 1)
                    If idNodoPadreInf <= 0 Then idNodoPadreInf = 1
                    Dim p_nodo_padre As SqlParameter = DA.SelectCommand.Parameters.AddWithValue("@nodo_padre", idNodoPadreInf)
                    Dim p_num_ot As SqlParameter = DA.SelectCommand.Parameters.AddWithValue("@num_ot", Utilitarios.SafeInt(num_ot, 0))

                    Utilitarios.AgregarParametroFecha(DA.SelectCommand, "@fecha_inicio_ot", Utilitarios.SafeSqlDateStart(fecha_inicio))
                    Utilitarios.AgregarParametroFecha(DA.SelectCommand, "@fecha_fin_ot", Utilitarios.SafeSqlDateEnd(fecha_fin))

                    Dim p_estado As SqlParameter = DA.SelectCommand.Parameters.AddWithValue("@estado", If(estado, String.Empty))
                    Dim p_detencion As SqlParameter = DA.SelectCommand.Parameters.AddWithValue("@detencion", If(detencion, String.Empty))
                    Dim p_opcion As SqlParameter = DA.SelectCommand.Parameters.AddWithValue("@opcion", opcion)
                    Dim p_tipo_trabajo As SqlParameter = DA.SelectCommand.Parameters.AddWithValue("@tipo_trabajo", If(tipo_trabajo, String.Empty))
                    Dim p_tipo_detencion As SqlParameter = DA.SelectCommand.Parameters.AddWithValue("@tipo_detencion", If(tipo_detencion, String.Empty))

                    DA.Fill(DST)
                End Using
            End Using
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Informe OT Historico")
        End Try
    End Sub

    ''' <summary>
    ''' Obtiene todas las órdenes de trabajo recursivas bajo un nodo padre específico (activas e históricas),
    ''' retornando idnodo, desc_nodo, nodo_padre y estado para resolución precisa de máquinas y componentes.
    ''' </summary>
    Public Sub infOtConNodos(ByVal id_nodo_padre As String, ByVal fecha_inicio As DateTime, ByVal fecha_fin As DateTime, ByRef DT As DataTable)
        If DT Is Nothing Then DT = New DataTable()
        Dim conexion As New Conexion
        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Dim sql As String =
                    "DECLARE @nodos TABLE (idnodo INT PRIMARY KEY, desc_nodo VARCHAR(255), nodo_padre INT);" & vbCrLf &
                    "WITH NODOS AS (" & vbCrLf &
                    "    SELECT n.idnodo, n.nodo_padre, n.desc_nodo" & vbCrLf &
                    "    FROM nodo n WHERE n.idnodo = @nodo_padre" & vbCrLf &
                    "    UNION ALL" & vbCrLf &
                    "    SELECT n.idnodo, n.nodo_padre, n.desc_nodo" & vbCrLf &
                    "    FROM nodo n INNER JOIN NODOS nds ON n.nodo_padre = nds.idnodo" & vbCrLf &
                    ")" & vbCrLf &
                    "INSERT INTO @nodos (idnodo, desc_nodo, nodo_padre)" & vbCrLf &
                    "SELECT DISTINCT idnodo, desc_nodo, nodo_padre FROM NODOS OPTION (MAXRECURSION 100);" & vbCrLf &
                    "SELECT ot.num_ot, ot.idnodo, nds.desc_nodo, nds.nodo_padre, ot.estado, ot.fecha_inicio_ot" & vbCrLf &
                    "FROM @nodos nds" & vbCrLf &
                    "INNER JOIN orden_trabajo ot ON nds.idnodo = ot.idnodo" & vbCrLf &
                    "WHERE ot.fecha_inicio_ot BETWEEN @fecha_inicio AND @fecha_fin" & vbCrLf &
                    "UNION ALL" & vbCrLf &
                    "SELECT ot.num_ot, ot.idnodo, nds.desc_nodo, nds.nodo_padre, ot.estado, ot.fecha_inicio_ot" & vbCrLf &
                    "FROM @nodos nds" & vbCrLf &
                    "INNER JOIN orden_trabajo_historico ot ON nds.idnodo = ot.idnodo" & vbCrLf &
                    "WHERE ot.fecha_inicio_ot BETWEEN @fecha_inicio AND @fecha_fin;"

                Using cmd As New SqlCommand(sql, cnx)
                    cmd.CommandTimeout = 60
                    Dim idNodoPadreInt As Integer = Utilitarios.SafeInt(id_nodo_padre, 1)
                    If idNodoPadreInt <= 0 Then idNodoPadreInt = 1
                    cmd.Parameters.AddWithValue("@nodo_padre", idNodoPadreInt)
                    Utilitarios.AgregarParametroFecha(cmd, "@fecha_inicio", Utilitarios.SafeSqlDateStart(fecha_inicio))
                    Utilitarios.AgregarParametroFecha(cmd, "@fecha_fin", Utilitarios.SafeSqlDateEnd(fecha_fin))
                    Using da As New SqlDataAdapter(cmd)
                        da.Fill(DT)
                    End Using
                End Using
            End Using
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Informe OT Con Nodos")
        End Try
    End Sub


    Public Sub infOtResRecibidaPor(ByVal id_nodo_padre As String, ByVal fecha_inicio As DateTime, ByVal fecha_fin As DateTime, ByRef DST As DataSet)
        Dim conexion As New Conexion
        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using DA As New SqlDataAdapter("INF_OT_PENDIENTES_X_RECEPCION", cnx)
                    DA.SelectCommand.CommandType = CommandType.StoredProcedure

                    Utilitarios.AgregarParametroFecha(DA.SelectCommand, "@fecha_inicio", Utilitarios.SafeSqlDateStart(fecha_inicio))
                    Utilitarios.AgregarParametroFecha(DA.SelectCommand, "@fecha_fin", Utilitarios.SafeSqlDateEnd(fecha_fin))
                    Dim p_id_nodo_padre As SqlParameter = DA.SelectCommand.Parameters.AddWithValue("@nodo_padre", Utilitarios.SafeInt(id_nodo_padre, 1))

                    DA.Fill(DST)
                End Using
            End Using
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Informe OT Resumen Recibida Por")
        End Try
    End Sub


    Public Sub infOtResCerradaPorTecnico(ByVal id_nodo_padre As String, ByVal fecha_inicio As DateTime, ByVal fecha_fin As DateTime, ByRef DST As DataSet)
        Dim conexion As New Conexion
        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using DA As New SqlDataAdapter("INF_OT_CERRADA_X_TECNICO", cnx)
                    DA.SelectCommand.CommandType = CommandType.StoredProcedure

                    Utilitarios.AgregarParametroFecha(DA.SelectCommand, "@fecha_inicio", Utilitarios.SafeSqlDateStart(fecha_inicio))
                    Utilitarios.AgregarParametroFecha(DA.SelectCommand, "@fecha_fin", Utilitarios.SafeSqlDateEnd(fecha_fin))
                    Dim p_id_nodo_padre As SqlParameter = DA.SelectCommand.Parameters.AddWithValue("@nodo_padre", Utilitarios.SafeInt(id_nodo_padre, 1))

                    DA.Fill(DST)
                End Using
            End Using
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Informe OT Resumen Cerrada Por Técnico")
        End Try
    End Sub


    Public Sub infOtResPorDia(ByVal id_nodo_padre As String, ByVal fecha_inicio As DateTime, ByVal fecha_fin As DateTime, ByRef DST As DataSet)
        Dim conexion As New Conexion
        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using DA As New SqlDataAdapter("INF_OT_X_DIA", cnx)
                    DA.SelectCommand.CommandType = CommandType.StoredProcedure

                    Utilitarios.AgregarParametroFecha(DA.SelectCommand, "@fecha_inicio", Utilitarios.SafeSqlDateStart(fecha_inicio))
                    Utilitarios.AgregarParametroFecha(DA.SelectCommand, "@fecha_fin", Utilitarios.SafeSqlDateEnd(fecha_fin))
                    Dim p_id_nodo_padre As SqlParameter = DA.SelectCommand.Parameters.AddWithValue("@nodo_padre", Utilitarios.SafeInt(id_nodo_padre, 1))

                    DA.Fill(DST)
                End Using
            End Using
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Informe OT Resumen Por Día")
        End Try
    End Sub


    Public Sub infOtResPorMes(ByVal id_nodo_padre As String, ByVal fecha_inicio As DateTime, ByVal fecha_fin As DateTime, ByRef DST As DataSet)
        Dim conexion As New Conexion
        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using DA As New SqlDataAdapter("INF_OT_X_MES", cnx)
                    DA.SelectCommand.CommandType = CommandType.StoredProcedure

                    Utilitarios.AgregarParametroFecha(DA.SelectCommand, "@fecha_inicio", Utilitarios.SafeSqlDateStart(fecha_inicio))
                    Utilitarios.AgregarParametroFecha(DA.SelectCommand, "@fecha_fin", Utilitarios.SafeSqlDateEnd(fecha_fin))
                    Dim p_id_nodo_padre As SqlParameter = DA.SelectCommand.Parameters.AddWithValue("@nodo_padre", Utilitarios.SafeInt(id_nodo_padre, 1))

                    DA.Fill(DST)
                End Using
            End Using
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Informe OT Resumen Por Mes")
        End Try
    End Sub


    Public Sub infOtResPorTurno(ByVal id_nodo_padre As String, ByVal fecha_inicio As DateTime, ByVal fecha_fin As DateTime, ByRef DST As DataSet)
        Dim conexion As New Conexion
        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using DA As New SqlDataAdapter("INF_OT_X_TURNO", cnx)
                    DA.SelectCommand.CommandType = CommandType.StoredProcedure

                    Utilitarios.AgregarParametroFecha(DA.SelectCommand, "@fecha_inicio", Utilitarios.SafeSqlDateStart(fecha_inicio))
                    Utilitarios.AgregarParametroFecha(DA.SelectCommand, "@fecha_fin", Utilitarios.SafeSqlDateEnd(fecha_fin))
                    Dim p_id_nodo_padre As SqlParameter = DA.SelectCommand.Parameters.AddWithValue("@nodo_padre", Utilitarios.SafeInt(id_nodo_padre, 1))

                    DA.Fill(DST)
                End Using
            End Using
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Informe OT Resumen Por Turno")
        End Try
    End Sub


    Public Sub infOtPorTipoFalla(ByVal id_nodo_padre As String, ByVal fecha_inicio As DateTime, ByVal fecha_fin As DateTime, ByRef DST As DataSet)
        Dim conexion As New Conexion
        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using DA As New SqlDataAdapter("INF_OT_X_TIPO_FALLA", cnx)
                    DA.SelectCommand.CommandType = CommandType.StoredProcedure

                    Utilitarios.AgregarParametroFecha(DA.SelectCommand, "@fecha_inicio", Utilitarios.SafeSqlDateStart(fecha_inicio))
                    Utilitarios.AgregarParametroFecha(DA.SelectCommand, "@fecha_fin", Utilitarios.SafeSqlDateEnd(fecha_fin))
                    Dim p_id_nodo_padre As SqlParameter = DA.SelectCommand.Parameters.AddWithValue("@nodo_padre", Utilitarios.SafeInt(id_nodo_padre, 1))

                    DA.Fill(DST)
                End Using
            End Using
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Informe OT Por Tipo Falla")
        End Try
    End Sub


    Public Sub infOtPorEstado(ByVal id_nodo_padre As String, ByVal fecha_inicio As DateTime, ByVal fecha_fin As DateTime, ByRef DST As DataSet)
        Dim conexion As New Conexion
        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using DA As New SqlDataAdapter("INF_OT_X_ESTADO", cnx)
                    DA.SelectCommand.CommandType = CommandType.StoredProcedure

                    Utilitarios.AgregarParametroFecha(DA.SelectCommand, "@fecha_inicio", Utilitarios.SafeSqlDateStart(fecha_inicio))
                    Utilitarios.AgregarParametroFecha(DA.SelectCommand, "@fecha_fin", Utilitarios.SafeSqlDateEnd(fecha_fin))
                    Dim p_id_nodo_padre As SqlParameter = DA.SelectCommand.Parameters.AddWithValue("@nodo_padre", Utilitarios.SafeInt(id_nodo_padre, 1))

                    DA.Fill(DST)
                End Using
            End Using
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Informe OT Por Estado")
        End Try
    End Sub


    Public Function opcion_inf_ot() As Integer
        With FrmInfOT
            If .opcNumOt.Checked Then Return 1
            If Not .opcFechasOt.Checked Then Return 4

            Dim pend As Boolean = .chkPendientes.Checked
            Dim nulas As Boolean = .chkNulas.Checked
            Dim det As Boolean = .chkConDetencion.Checked
            Dim tipoDet As Boolean = .chkTipoDetencion.Checked
            Dim tipoTrab As Boolean = .chkTipoTrabajo.Checked AndAlso Not String.IsNullOrWhiteSpace(.cmbTipoTrabajoInfOt.Text)

            If nulas Then Return 12
            If pend AndAlso tipoDet AndAlso det Then Return 11
            If pend AndAlso tipoDet Then Return 10
            If pend AndAlso tipoTrab AndAlso det Then Return 9
            If pend AndAlso tipoTrab Then Return 8
            If pend AndAlso det Then Return 5
            If pend Then Return 2
            If tipoTrab AndAlso tipoDet AndAlso det Then Return 14
            If tipoTrab AndAlso det Then Return 15
            If tipoTrab AndAlso Not tipoDet Then Return 6
            If tipoDet AndAlso det Then Return 13
            If tipoDet Then Return 7
            If det Then Return 3
        End With

        Return 4
    End Function

    Public Sub AnularOt(ByVal N_OT As String, ByRef cod_resp As Integer, ByRef resp As String)
        Dim conexion As New Conexion
        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using com As New SqlCommand("ANULAR_OT", cnx)
                    com.CommandType = CommandType.StoredProcedure

                    Dim nOtInt As Integer = 0
                    If Not Utilitarios.TrySafeInt(N_OT, nOtInt) Then
                        cod_resp = 0
                        resp = "El número de OT debe ser un valor numérico válido."
                        Exit Sub
                    End If
                    Dim p_n_ot As SqlParameter = com.Parameters.AddWithValue("@num_ot", nOtInt)

                    Using DR As SqlDataReader = com.ExecuteReader
                        If DR.Read() Then
                            cod_resp = If(IsDBNull(DR(0)), -1, Convert.ToInt32(DR(0)))
                            resp = If(DR.FieldCount > 1 AndAlso Not IsDBNull(DR(1)), DR(1).ToString(), String.Empty)
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            cod_resp = -1
            RegistroErrores.MostrarYRegistrar(ex, "Anular OT")
        End Try
    End Sub


    Public Sub infPersonalOt(ByVal fecha_inicio As DateTime, ByVal fecha_fin As DateTime, ByRef DST As DataSet)
        Dim conexion As New Conexion
        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using DA As New SqlDataAdapter("INF_PERSONAL_OT", cnx)
                    DA.SelectCommand.CommandType = CommandType.StoredProcedure

                    Utilitarios.AgregarParametroFecha(DA.SelectCommand, "@fecha_inicio_ot", Utilitarios.SafeSqlDateStart(fecha_inicio))
                    Utilitarios.AgregarParametroFecha(DA.SelectCommand, "@fecha_fin_ot", Utilitarios.SafeSqlDateEnd(fecha_fin))

                    DA.Fill(DST)
                End Using
            End Using
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Informe Personal OT")
        End Try
    End Sub


    Private Sub LlenarHojaInfOt(ByVal worksheet As Excel.Worksheet, ByVal grilla As DataGridView, ByVal fecha_inicio As DateTime, ByVal fecha_fin As DateTime, ByVal planta As String)
        Utilitarios.ExcelCelda(worksheet, 5, 6).NumberFormat = "@"
        Utilitarios.ExcelCelda(worksheet, 6, 6).NumberFormat = "@"
        worksheet.Cells(5, 6) = fecha_inicio.ToString("dd-MM-yyyy")
        worksheet.Cells(6, 6) = fecha_fin.ToString("dd-MM-yyyy")

        If Not String.IsNullOrEmpty(planta) Then
            Dim celdaEnc As Excel.Range = Utilitarios.ExcelCelda(worksheet, 1, 4)
            Dim encabezadoActual As String = Convert.ToString(celdaEnc.Value)
            worksheet.Cells(1, 4) = Utilitarios.SanitizarValorExcel((encabezadoActual & " " & planta).Trim())
            Utilitarios.LiberarObjetoCom(celdaEnc)
        End If

        Dim filasExportar As New List(Of DataGridViewRow)(grilla.RowCount)
        For i As Integer = 0 To grilla.RowCount - 1
            Dim row As DataGridViewRow = grilla.Rows(i)
            If Not row.IsNewRow Then filasExportar.Add(row)
        Next
        Dim totalFilas As Integer = filasExportar.Count
        If totalFilas <= 0 Then Exit Sub

        If totalFilas > 1 Then
            Dim rangoInsert As Excel.Range = worksheet.Range("A11:O" & (9 + totalFilas).ToString())
            Try
                rangoInsert.EntireRow.Insert(Excel.XlInsertShiftDirection.xlShiftDown)
            Finally
                Utilitarios.LiberarObjetoCom(rangoInsert)
            End Try
        End If

        Dim datos(totalFilas - 1, 14) As Object
        Dim maxCols As Integer = Math.Min(15, grilla.ColumnCount)
        For i As Integer = 0 To totalFilas - 1
            Dim row As DataGridViewRow = filasExportar(i)
            For c As Integer = 0 To maxCols - 1
                Dim val As Object = row.Cells(c).Value
                If TypeOf val Is DateTime Then
                    datos(i, c) = DirectCast(val, DateTime).ToString("dd-MM-yyyy HH:mm")
                Else
                    datos(i, c) = Utilitarios.SanitizarValorExcel(val)
                End If
            Next
        Next

        Dim filaFin As Integer = 10 + totalFilas - 1
        Dim rangoDatos As Excel.Range = worksheet.Range("A10:O" & filaFin.ToString())
        Try
            rangoDatos.Value2 = datos
            Try
                rangoDatos.WrapText = True
                rangoDatos.VerticalAlignment = Excel.XlVAlign.xlVAlignTop
                rangoDatos.Font.Color = System.Drawing.ColorTranslator.ToOle(Utilitarios.ColorTextoPrincipal)
            Catch
            End Try
        Finally
            Utilitarios.LiberarObjetoCom(rangoDatos)
        End Try

        Dim rangoBordes As Excel.Range = worksheet.Range("A10:O" & filaFin.ToString())
        Try
            rangoBordes.Borders.LineStyle = Excel.XlLineStyle.xlContinuous
            Try
                rangoBordes.Borders.Color = System.Drawing.ColorTranslator.ToOle(Utilitarios.ColorBordeGrilla)
            Catch
            End Try
        Finally
            Utilitarios.LiberarObjetoCom(rangoBordes)
        End Try

        ' Ajustar configuración horizontal para que exportaciones extensas ocupen 100% del ancho de página sin encoger verticalmente
        Dim ps As Excel.PageSetup = Nothing
        Try
            ps = worksheet.PageSetup
            ps.Orientation = Excel.XlPageOrientation.xlLandscape
            ps.PaperSize = Excel.XlPaperSize.xlPaperLetter
            ps.Zoom = False
            ps.FitToPagesWide = 1
            ps.FitToPagesTall = False
            ps.CenterHorizontally = True
            ps.PrintTitleRows = "$1:$9"
        Catch
        Finally
            Utilitarios.LiberarObjetoCom(ps)
        End Try
    End Sub

    Public Sub exportarInfOtExcel(ByRef grilla As DataGridView, ByVal fecha_inicio As DateTime, ByVal fecha_fin As DateTime, ByVal planta As String)
        If grilla Is Nothing OrElse grilla.RowCount = 0 Then
            MsgBox("No hay registros en la grilla para exportar a Excel.", MsgBoxStyle.Exclamation, "Validación")
            Exit Sub
        End If

        Dim excelApp As Excel.Application = Nothing
        Dim workbook As Excel.Workbook = Nothing
        Dim worksheet As Excel.Worksheet = Nothing

        Try
            excelApp = New Excel.Application
            Utilitarios.ConfigurarModoRapidoExcel(excelApp, True)
            workbook = Utilitarios.CrearLibroDesdePlantilla(excelApp, "inf_ot.xls")
            worksheet = CType(workbook.Sheets(1), Excel.Worksheet)
            worksheet.Visible = Excel.XlSheetVisibility.xlSheetVisible
            worksheet.Activate()

            LlenarHojaInfOt(worksheet, grilla, fecha_inicio, fecha_fin, planta)

            Utilitarios.ConfigurarModoRapidoExcel(excelApp, False)
            MsgBox("Archivo Exportado Exitosamente", MsgBoxStyle.Information, "Exportar Excel")
            excelApp.Visible = True
        Catch ex As Exception
            Utilitarios.ConfigurarModoRapidoExcel(excelApp, False)
            Utilitarios.CerrarExcelEnError(excelApp, workbook)
            Dim subtitulo As String = "Período: " & fecha_inicio.ToString("dd-MM-yyyy") & " al " & fecha_fin.ToString("dd-MM-yyyy")
            If Not String.IsNullOrWhiteSpace(planta) Then subtitulo &= " | " & planta
            If Not Utilitarios.ExportarGrillaAExcelNativo(grilla, "Informe_OT", "INFORME DE ÓRDENES DE TRABAJO (OT)", subtitulo) AndAlso
               Not Utilitarios.UltimaExportacionCancelada Then
                RegistroErrores.MostrarYRegistrar(ex, "Exportar Informe OT a Excel")
            End If
        Finally
            Utilitarios.LiberarObjetoCom(worksheet)
            Utilitarios.LiberarObjetoCom(workbook)
            Utilitarios.LiberarObjetoCom(excelApp)
        End Try
    End Sub


    Public Sub exportarInfOtPDF(ByRef grilla As DataGridView, ByVal fecha_inicio As DateTime, ByVal fecha_fin As DateTime, Optional ByVal planta As String = "")
        If grilla Is Nothing OrElse grilla.RowCount = 0 Then
            MsgBox("No hay registros en la grilla para exportar a PDF.", MsgBoxStyle.Exclamation, "Validación")
            Exit Sub
        End If

        Dim rutaPdf As String = Utilitarios.SolicitarRutaGuardadoPdf("Informe_OT")
        If String.IsNullOrEmpty(rutaPdf) Then
            Exit Sub
        End If

        Dim excelApp As Excel.Application = Nothing
        Dim workbook As Excel.Workbook = Nothing
        Dim worksheet As Excel.Worksheet = Nothing

        Try
            excelApp = New Excel.Application
            Utilitarios.ConfigurarModoRapidoExcel(excelApp, True)
            workbook = Utilitarios.CrearLibroDesdePlantilla(excelApp, "inf_ot.xls")
            worksheet = CType(workbook.Sheets(1), Excel.Worksheet)
            worksheet.Visible = Excel.XlSheetVisibility.xlSheetVisible
            worksheet.Activate()

            LlenarHojaInfOt(worksheet, grilla, fecha_inicio, fecha_fin, planta)

            Utilitarios.ConfigurarModoRapidoExcel(excelApp, False)
            If Not Utilitarios.ImprimirLibroAPdfWindows(excelApp, workbook, rutaPdf, "Informe_OT", silencioso:=True) Then
                Throw New InvalidOperationException("No fue posible generar Informe OT en PDF mediante Excel.")
            End If
        Catch ex As Exception
            Utilitarios.ConfigurarModoRapidoExcel(excelApp, False)
            Utilitarios.LiberarObjetoCom(worksheet)
            Utilitarios.CerrarExcelEnError(excelApp, workbook)
            ' Respaldo directo con iTextSharp si falla la automatización de Excel
            Try
                Using dt As New DataTable("InformeOT")
                    For j As Integer = 0 To grilla.ColumnCount - 1
                        If grilla.Columns(j).Visible Then
                            Dim dc As New DataColumn("Col_" & j.ToString(), GetType(String))
                            dc.Caption = grilla.Columns(j).HeaderText
                            dt.Columns.Add(dc)
                        End If
                    Next
                    For i As Integer = 0 To grilla.RowCount - 1
                        If grilla.Rows(i).IsNewRow Then Continue For
                        Dim dr As DataRow = dt.NewRow()
                        Dim colIdx As Integer = 0
                        For j As Integer = 0 To grilla.ColumnCount - 1
                            If grilla.Columns(j).Visible Then
                                Dim val As Object = grilla.Rows(i).Cells(j).Value
                                dr(colIdx) = If(val Is Nothing OrElse IsDBNull(val), "", val.ToString())
                                colIdx += 1
                            End If
                        Next
                        dt.Rows.Add(dr)
                    Next
                    Dim rpt As New InfOt()
                    rpt.Titulo = "INFORME DE ÓRDENES DE TRABAJO (OT)"
                    rpt.Subtitulo = "Periodo: " & fecha_inicio.ToString("dd-MM-yyyy") & " al " & fecha_fin.ToString("dd-MM-yyyy")
                    rpt.Planta = planta
                    rpt.SetDataSource(dt)
                    rpt.ExportarPDF(rutaPdf)
                    If MessageBox.Show("Archivo PDF guardado exitosamente en:" & Environment.NewLine & rutaPdf & Environment.NewLine & Environment.NewLine & "¿Desea abrir el documento PDF ahora?", "Exportación PDF Exitosa", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = DialogResult.Yes Then
                        Utilitarios.AbrirDocumento(rutaPdf)
                    End If
                End Using
            Catch ex2 As Exception
                RegistroErrores.MostrarYRegistrar(ex2, "Exportar Informe OT PDF")
            End Try
        Finally
            Utilitarios.LiberarObjetoCom(worksheet)
            Utilitarios.LiberarExcel(workbook, excelApp)
        End Try
    End Sub


    Public Sub CrgDetalleResumenOt(ByVal personal As String, ByVal fecha_inicio As DateTime, ByVal fecha_termino As DateTime, ByVal opcion As Integer, ByVal tipo_falla As String, ByVal turno As String, ByVal fecha As DateTime, ByVal estado As String, ByVal nodo_padre As String, ByRef DS As DataSet)
        If opcion <= 0 Then Exit Sub
        If DS Is Nothing Then DS = New DataSet()
        Dim conexion As New Conexion
        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using DA As New SqlDataAdapter("CRG_DETALLE_RESUMEN_OT", cnx)
                    DA.SelectCommand.CommandType = CommandType.StoredProcedure
                    DA.SelectCommand.Parameters.AddWithValue("@personal", If(personal, String.Empty).Trim())

                    Utilitarios.AgregarParametroFecha(DA.SelectCommand, "@fecha_inicio", Utilitarios.SafeSqlDateStart(fecha_inicio))
                    Utilitarios.AgregarParametroFecha(DA.SelectCommand, "@fecha_termino", Utilitarios.SafeSqlDateEnd(fecha_termino))
                    DA.SelectCommand.Parameters.AddWithValue("@opcion", opcion)
                    DA.SelectCommand.Parameters.AddWithValue("@tipo_falla", If(tipo_falla, String.Empty).Trim())
                    DA.SelectCommand.Parameters.AddWithValue("@turno", If(turno, String.Empty).Trim())

                    Utilitarios.AgregarParametroFecha(DA.SelectCommand, "@fecha", Utilitarios.SafeSqlDateStart(fecha))
                    DA.SelectCommand.Parameters.AddWithValue("@estado", If(estado, String.Empty).Trim())
                    Dim idNodoPadre As Integer = Utilitarios.SafeInt(nodo_padre, 1)
                    If idNodoPadre <= 0 Then idNodoPadre = 1
                    DA.SelectCommand.Parameters.AddWithValue("@nodo_padre", idNodoPadre)

                    DA.Fill(DS)
                End Using
            End Using
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Cargar Detalle Resumen OT")
        End Try
    End Sub

    Public Shared Function ObtenerDatosFilaOt(ByVal fila As DataGridViewRow) As (NumOt As String, ItemMaquina As String)
        If fila Is Nothing OrElse fila.IsNewRow OrElse fila.DataGridView Is Nothing Then
            Return (String.Empty, String.Empty)
        End If

        Dim dgv As DataGridView = fila.DataGridView
        Dim numOtStr As String = String.Empty
        Dim colIdxOt As Integer = -1

        For Each nombreCol As String In New String() {"N° OT", "N°OT", "num_ot", "Num_OT"}
            If dgv.Columns.Contains(nombreCol) Then
                colIdxOt = dgv.Columns(nombreCol).Index
                Exit For
            End If
        Next
        If colIdxOt < 0 AndAlso dgv.Columns.Count > 0 Then colIdxOt = 0

        If colIdxOt >= 0 AndAlso colIdxOt < fila.Cells.Count Then
            Dim valOt = fila.Cells(colIdxOt).Value
            If valOt IsNot Nothing AndAlso Not IsDBNull(valOt) Then
                numOtStr = valOt.ToString().Trim()
            End If
        End If

        Dim numOtInt As Integer = 0
        If Not Utilitarios.TrySafeInt(numOtStr, numOtInt) OrElse numOtInt <= 0 Then
            Return (String.Empty, String.Empty)
        End If

        Dim seccionStr As String = ObtenerTextoColumnaPorNombreOIndice(fila, New String() {"Seccion", "Sección"}, 1)
        Dim maquinaStr As String = ObtenerTextoColumnaPorNombreOIndice(fila, New String() {"Item/Maquina", "Ítem/Máquina", "Maquina", "Máquina"}, 2)
        Dim itemTexto As String = String.Empty
        If Not String.IsNullOrEmpty(seccionStr) AndAlso Not String.IsNullOrEmpty(maquinaStr) Then
            itemTexto = seccionStr & "/" & maquinaStr
        ElseIf Not String.IsNullOrEmpty(maquinaStr) Then
            itemTexto = maquinaStr
        Else
            itemTexto = seccionStr
        End If

        Return (numOtInt.ToString(), itemTexto)
    End Function

    Private Shared Function ObtenerTextoColumnaPorNombreOIndice(ByVal fila As DataGridViewRow, ByVal nombres As String(), ByVal indiceRespaldo As Integer) As String
        If fila Is Nothing OrElse fila.DataGridView Is Nothing Then Return String.Empty
        Dim dgv As DataGridView = fila.DataGridView
        Dim colIdx As Integer = -1
        For Each nom As String In nombres
            If dgv.Columns.Contains(nom) Then
                colIdx = dgv.Columns(nom).Index
                Exit For
            End If
        Next
        If colIdx < 0 AndAlso indiceRespaldo >= 0 AndAlso indiceRespaldo < fila.Cells.Count Then
            colIdx = indiceRespaldo
        End If
        If colIdx < 0 OrElse colIdx >= fila.Cells.Count Then Return String.Empty
        Dim val = fila.Cells(colIdx).Value
        If val Is Nothing OrElse IsDBNull(val) Then Return String.Empty
        Return val.ToString().Trim()
    End Function

    Public Shared Sub VisualizarOtDesdeGrilla(ByVal owner As Form, ByVal fila As DataGridViewRow)
        Dim datos = ObtenerDatosFilaOt(fila)
        If String.IsNullOrEmpty(datos.NumOt) Then Exit Sub
        VisualizarOtPorNumero(owner, datos.NumOt, datos.ItemMaquina)
    End Sub

    Public Shared Sub VisualizarOtPorNumero(ByVal owner As Form, ByVal numOtTexto As String, Optional ByVal itemMaquinaTexto As String = "")
        Dim numOtInt As Integer = 0
        If Not Utilitarios.TrySafeInt(numOtTexto, numOtInt) OrElse numOtInt <= 0 Then Exit Sub

        Using dlg As New FrmDetalleOt()
            dlg.num_ot = numOtInt.ToString()
            dlg.itemMaquinaTexto = If(itemMaquinaTexto, String.Empty).Trim()
            If owner IsNot Nothing AndAlso Not owner.IsDisposed Then
                dlg.ShowDialog(owner)
            Else
                dlg.ShowDialog()
            End If
        End Using
    End Sub

    Public Shared Sub AbrirOtParaEdicion(ByVal origen As Form, ByVal numOtTexto As String)
        If Not Usuario.UsuarioAutenticado OrElse Not Usuario.PermisoModificarOt Then
            MessageBox.Show(If(origen IsNot Nothing AndAlso Not origen.IsDisposed, origen, DirectCast(principal, IWin32Window)),
                            "No posee permisos para modificar órdenes de trabajo.",
                            "Acceso restringido",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim numOtInt As Integer = 0
        If Not Utilitarios.TrySafeInt(numOtTexto, numOtInt) OrElse numOtInt <= 0 Then Exit Sub
        Dim numOtLimpio As String = numOtInt.ToString()

        If origen IsNot Nothing AndAlso Not origen.IsDisposed AndAlso origen.Modal Then
            Dim modalesDetalle As New System.Collections.Generic.List(Of Form)()
            For Each frm As Form In Application.OpenForms
                If frm IsNot Nothing AndAlso Not frm.IsDisposed AndAlso frm IsNot principal AndAlso Not frm.IsMdiChild AndAlso Not TypeOf frm Is Login Then
                    If frm.Modal Then modalesDetalle.Add(frm)
                End If
            Next
            For i As Integer = modalesDetalle.Count - 1 To 0 Step -1
                Dim mf As Form = modalesDetalle(i)
                If mf IsNot Nothing AndAlso Not mf.IsDisposed Then
                    mf.DialogResult = DialogResult.OK
                    mf.Close()
                End If
            Next
            If principal IsNot Nothing AndAlso Not principal.IsDisposed AndAlso principal.IsHandleCreated Then
                principal.BeginInvoke(New Action(Sub() AbrirEditorMdiConOt(numOtLimpio)))
                Exit Sub
            End If
        End If

        AbrirEditorMdiConOt(numOtLimpio)
    End Sub

    Private Shared Sub AbrirEditorMdiConOt(ByVal numOtLimpio As String)
        If principal Is Nothing OrElse principal.IsDisposed Then Exit Sub
        principal.AbrirAmbienteMdi(frm_OT)
        If frm_OT IsNot Nothing AndAlso Not frm_OT.IsDisposed Then
            frm_OT.CargarOrdenTrabajoExistente(numOtLimpio, False)
        End If
    End Sub

    Public Shared Sub ConfigurarMenuContextualOt(ByVal grilla As DataGridView, ByVal formularioOrigen As Form, Optional ByVal habilitarDobleClickVisualizar As Boolean = True)
        If grilla Is Nothing OrElse grilla.IsDisposed Then Exit Sub
        If grilla.ContextMenuStrip IsNot Nothing AndAlso String.Equals(grilla.ContextMenuStrip.Name, "cmsAccionesOt", StringComparison.Ordinal) Then
            Exit Sub
        End If

        Dim cms As New ContextMenuStrip()
        cms.Name = "cmsAccionesOt"
        cms.ShowImageMargin = True
        cms.Font = New System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular)

        Dim miVisualizar As New ToolStripMenuItem("Visualizar OT") With {
            .Name = "miVisualizarOt",
            .Image = My.Resources.Resources.icono_buscar1,
            .ImageScaling = ToolStripItemImageScaling.SizeToFit
        }
        miVisualizar.Font = New System.Drawing.Font(cms.Font, System.Drawing.FontStyle.Bold)

        Dim miEditar As New ToolStripMenuItem("Editar OT") With {
            .Name = "miEditarOt",
            .Image = My.Resources.Resources.icono_escritura_2,
            .ImageScaling = ToolStripItemImageScaling.SizeToFit
        }

        Dim miSeparador As New ToolStripSeparator()

        Dim miCopiar As New ToolStripMenuItem("Copiar N° OT") With {
            .Name = "miCopiarNumOt",
            .Image = My.Resources.Resources.notas,
            .ImageScaling = ToolStripItemImageScaling.SizeToFit
        }

        cms.Items.AddRange(New ToolStripItem() {miVisualizar, miEditar, miSeparador, miCopiar})
        grilla.ContextMenuStrip = cms

        Dim origenPorMouse As Boolean = False
        Dim clickEnFilaValida As Boolean = False

        AddHandler grilla.MouseDown, Sub(s, e)
                                         If e.Button = MouseButtons.Right Then
                                             origenPorMouse = True
                                             Dim hit = grilla.HitTest(e.X, e.Y)
                                             clickEnFilaValida = (hit.RowIndex >= 0 AndAlso hit.RowIndex < grilla.RowCount AndAlso
                                                 (hit.Type = DataGridViewHitTestType.Cell OrElse hit.Type = DataGridViewHitTestType.RowHeader) AndAlso
                                                 Not grilla.Rows(hit.RowIndex).IsNewRow)
                                             If clickEnFilaValida Then
                                                 SeleccionarFilaContextual(grilla, hit.RowIndex, hit.ColumnIndex)
                                             End If
                                         Else
                                             origenPorMouse = False
                                         End If
                                     End Sub

        AddHandler cms.Opening, Sub(s, e)
                                    Dim desdeMouse As Boolean = origenPorMouse
                                    Dim filaValidaMouse As Boolean = clickEnFilaValida
                                    origenPorMouse = False
                                    If desdeMouse AndAlso Not filaValidaMouse Then
                                        e.Cancel = True
                                        Return
                                    End If
                                    Dim datos = ObtenerDatosFilaOt(grilla.CurrentRow)
                                    If String.IsNullOrEmpty(datos.NumOt) Then
                                        e.Cancel = True
                                        Return
                                    End If
                                    miVisualizar.Text = String.Format("Visualizar OT N° {0}", datos.NumOt)
                                    miCopiar.Text = String.Format("Copiar N° OT ({0})", datos.NumOt)
                                    Dim puedeEditar As Boolean = Usuario.UsuarioAutenticado AndAlso Usuario.PermisoModificarOt
                                    miEditar.Enabled = puedeEditar
                                    miEditar.Text = If(puedeEditar,
                                                       String.Format("Editar OT N° {0}", datos.NumOt),
                                                       String.Format("Editar OT N° {0} (Sin permiso)", datos.NumOt))
                                End Sub

        AddHandler miVisualizar.Click, Sub(s, e)
                                           VisualizarOtDesdeGrilla(formularioOrigen, grilla.CurrentRow)
                                       End Sub

        AddHandler miEditar.Click, Sub(s, e)
                                       Dim datos = ObtenerDatosFilaOt(grilla.CurrentRow)
                                       If Not String.IsNullOrEmpty(datos.NumOt) Then
                                           AbrirOtParaEdicion(formularioOrigen, datos.NumOt)
                                       End If
                                   End Sub

        AddHandler miCopiar.Click, Sub(s, e)
                                       Dim datos = ObtenerDatosFilaOt(grilla.CurrentRow)
                                       If Not String.IsNullOrEmpty(datos.NumOt) Then
                                           Try
                                               Clipboard.SetText(datos.NumOt)
                                           Catch
                                           End Try
                                       End If
                                   End Sub

        If habilitarDobleClickVisualizar Then
            AddHandler grilla.CellDoubleClick, Sub(s, e)
                                                   If e.RowIndex < 0 OrElse e.RowIndex >= grilla.RowCount Then Exit Sub
                                                   VisualizarOtDesdeGrilla(formularioOrigen, grilla.Rows(e.RowIndex))
                                               End Sub
        End If

        AddHandler grilla.Disposed, Sub(s, e)
                                        If Not cms.IsDisposed Then
                                            cms.Dispose()
                                        End If
                                    End Sub
    End Sub

    Private Shared Sub SeleccionarFilaContextual(ByVal grilla As DataGridView, ByVal rowIndex As Integer, ByVal colIndex As Integer)
        If grilla Is Nothing OrElse rowIndex < 0 OrElse rowIndex >= grilla.RowCount Then Exit Sub
        Dim fila As DataGridViewRow = grilla.Rows(rowIndex)
        If fila.IsNewRow Then Exit Sub

        Dim targetCol As Integer = colIndex
        If targetCol < 0 OrElse targetCol >= grilla.ColumnCount OrElse Not grilla.Columns(targetCol).Visible Then
            targetCol = -1
            For Each col As DataGridViewColumn In grilla.Columns
                If col.Visible Then
                    targetCol = col.Index
                    Exit For
                End If
            Next
        End If

        grilla.ClearSelection()
        fila.Selected = True
        If targetCol >= 0 AndAlso targetCol < fila.Cells.Count Then
            grilla.CurrentCell = fila.Cells(targetCol)
        End If
    End Sub


End Class
