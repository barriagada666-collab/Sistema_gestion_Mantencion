Imports System.Data
Imports System.Text
Imports System.Text.Json
Imports Microsoft.Data.SqlClient

''' <summary>
''' Servicio transaccional centralizado para el módulo "FUSIONAR PERSONAL Y USUARIOS".
''' Gestiona análisis de duplicados, trazabilidad previa, detección de conflictos, fusión atómica
''' de claves foráneas preservando la historia sin duplicar métricas y reversión controlada.
''' </summary>
Public Class FusionPersonalService

    Public Class PersonaCandidataInfo
        Public Property RutAlmacenado As String = String.Empty
        Public Property RutNormalizado As String = String.Empty
        Public Property Dv As String = String.Empty
        Public Property CodInterno As String = String.Empty
        Public Property Nombres As String = String.Empty
        Public Property ApPaterno As String = String.Empty
        Public Property ApMaterno As String = String.Empty
        Public Property Email As String = String.Empty
        Public Property AliasNombre As String = String.Empty
        Public Property Fono As String = String.Empty
        Public Property Celular As String = String.Empty
        Public Property Direccion As String = String.Empty
        Public Property FechaNacimiento As String = String.Empty
        Public Property FechaIngreso As String = String.Empty
        Public Property IdCargo As Integer
        Public Property CargoDesc As String = String.Empty
        Public Property IdSeccion As Integer
        Public Property SeccionDesc As String = String.Empty
        Public Property IdCentro As Integer
        Public Property PlantaDesc As String = String.Empty
        Public Property Activo As Boolean
        Public Property Fusionado As Boolean
        Public Property RutFusionPrincipal As String = String.Empty
        Public Property UsuarioCuenta As String = String.Empty
        Public Property PerfilCuenta As String = String.Empty
        Public Property EstadoCuenta As String = String.Empty
        Public Property CantOtDistinct As Integer
        Public Property CantRelacionesTotal As Integer
        Public Property UltimoMovimiento As String = String.Empty
        Public Property RutValido As Boolean
        Public Property PosibleDuplicado As String = String.Empty
    End Class

    Public Class CampoPersonalDecision
        Public Property CampoTecnico As String = String.Empty
        Public Property Etiqueta As String = String.Empty
        Public Property ValorPrincipal As String = String.Empty
        Public Property ValorSecundarioResumen As String = String.Empty
        Public Property Decision As String = "Mantener Principal"
        Public Property ValorFinalElegido As String = String.Empty
    End Class

    Public Class OtRelacionFusionItem
        Public Property Incorporar As Boolean = True
        Public Property OrigenTabla As String = String.Empty
        Public Property NumOt As Integer
        Public Property FechaOt As String = String.Empty
        Public Property Maquina As String = String.Empty
        Public Property Planta As String = String.Empty
        Public Property Seccion As String = String.Empty
        Public Property EstadoOt As String = String.Empty
        Public Property RutOrigen As String = String.Empty
        Public Property TecnicoOrigen As String = String.Empty
        Public Property Solicitante As String = String.Empty
        Public Property Responsable As String = String.Empty
        Public Property HorasDetencion As String = String.Empty
        Public Property ObservacionOt As String = String.Empty
        Public Property ObsPersonal As String = String.Empty
        Public Property YaExisteEnPrincipal As Boolean
        Public Property RolAliasColumna As String = String.Empty
    End Class

    Public Class CategoriaRelacionResumen
        Public Property Incorporar As Boolean = True
        Public Property CodigoCategoria As String = String.Empty
        Public Property DescripcionCategoria As String = String.Empty
        Public Property CantidadReal As Integer
        Public Property CantidadDuplicados As Integer
        Public Property Observacion As String = String.Empty
    End Class

    Public Class ConflictoFusionItem
        Public Property Severidad As String = "ADVERTENCIA"
        Public Property Categoria As String = String.Empty
        Public Property Descripcion As String = String.Empty
        Public Property EsBloqueante As Boolean
    End Class

    Public Class OpcionCuentaUsuario
        Public Shared ReadOnly ConservarPrincipalYDesactivarSecundarias As String = "CONSERVAR_PRINCIPAL_DESACTIVAR_SECUNDARIAS"
        Public Shared ReadOnly DesactivarTodasSecundarias As String = "DESACTIVAR_SECUNDARIAS"
        Public Shared ReadOnly NoModificarCuentas As String = "SIN_CAMBIOS_CUENTAS"
    End Class

    Public Class SolicitudFusionPersonal
        Public Property RutPrincipalAlmacenado As String = String.Empty
        Public Property RutsSecundariosAlmacenados As New List(Of String)()
        Public Property Motivo As String = String.Empty
        Public Property DecisionesCampos As New List(Of CampoPersonalDecision)()
        Public Property OrdenesSeleccionadas As New List(Of OtRelacionFusionItem)()
        Public Property CategoriasSeleccionadas As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        Public Property AccionCuentasUsuario As String = OpcionCuentaUsuario.ConservarPrincipalYDesactivarSecundarias
        Public Property PermisoReversionHabilitado As Boolean = True
    End Class

    Public Class ResultadoFusionPersonal
        Public Property Exito As Boolean
        Public Property IdLote As Integer
        Public Property Mensaje As String = String.Empty
        Public Property ReferenciasMigradas As Integer
        Public Property DuplicadosEvitados As Integer
        Public Property CamposActualizados As Integer
        Public Property CuentasDesactivadas As Integer
    End Class

    Private Shared Function LeerStr(ByVal row As DataRow, ByVal col As String) As String
        If row Is Nothing OrElse Not row.Table.Columns.Contains(col) OrElse IsDBNull(row(col)) Then Return String.Empty
        Return row(col).ToString().Trim()
    End Function

    Private Shared Function LeerInt(ByVal row As DataRow, ByVal col As String) As Integer
        If row Is Nothing OrElse Not row.Table.Columns.Contains(col) OrElse IsDBNull(row(col)) Then Return 0
        Dim val As Integer = 0
        Integer.TryParse(row(col).ToString().Trim(), val)
        Return val
    End Function

    Private Shared Function LeerBool(ByVal row As DataRow, ByVal col As String, Optional ByVal def As Boolean = False) As Boolean
        If row Is Nothing OrElse Not row.Table.Columns.Contains(col) OrElse IsDBNull(row(col)) Then Return def
        Dim raw As String = row(col).ToString().Trim()
        Dim b As Boolean = def
        If Boolean.TryParse(raw, b) Then Return b
        Return raw = "1"
    End Function

    ''' <summary>
    ''' Carga el listado completo de personal con conteos reales de OT/relaciones, cuenta de usuario asociada y heurística de duplicados.
    ''' </summary>
    Public Function CargarCandidatosFusion() As List(Of PersonaCandidataInfo)
        Dim resultado As New List(Of PersonaCandidataInfo)()
        Dim dt As New DataTable()

        Using cnx As New SqlConnection()
            Dim conexion As New Conexion()
            conexion.Conectar(cnx)
            Dim hasFusionCol As Boolean = False
            Using cmdCol As New SqlCommand("SELECT COL_LENGTH('dbo.personal','fusionado')", cnx)
                hasFusionCol = Not IsDBNull(cmdCol.ExecuteScalar())
            End Using

            Dim colsFusion As String = If(hasFusionCol,
                                          "ISNULL(p.fusionado, 0) AS fusionado, ISNULL(p.rut_fusion_principal, '') AS rut_fusion_principal,",
                                          "CAST(0 AS BIT) AS fusionado, CAST('' AS VARCHAR(20)) AS rut_fusion_principal,")

            Dim sql As String =
                "SELECT p.rut AS rut_almacenado, LTRIM(RTRIM(p.rut)) AS rut_norm, LTRIM(RTRIM(ISNULL(p.dv,''))) AS dv, " &
                "ISNULL(CAST(p.cod_interno AS VARCHAR(20)),'') AS cod_interno, " &
                "LTRIM(RTRIM(ISNULL(p.nombres,''))) AS nombres, LTRIM(RTRIM(ISNULL(p.ap_paterno,''))) AS ap_paterno, LTRIM(RTRIM(ISNULL(p.ap_materno,''))) AS ap_materno, " &
                "LTRIM(RTRIM(ISNULL(p.email,''))) AS email, LTRIM(RTRIM(ISNULL(p.alias,''))) AS alias_nom, " &
                "ISNULL(CAST(p.fono AS VARCHAR(20)),'') AS fono, ISNULL(CAST(p.celular AS VARCHAR(20)),'') AS celular, " &
                "LTRIM(RTRIM(ISNULL(p.direccion,''))) AS direccion, " &
                "p.fecha_nacimiento, p.fecha_ingreso, " &
                "p.idcargo, ISNULL(c.desc_cargo,'') AS desc_cargo, " &
                "p.idseccion, ISNULL(s.desc_seccion,'') AS desc_seccion, " &
                "p.idcentro, ISNULL(ct.desc_centro,'') AS desc_centro, " &
                "ISNULL(p.activo, 1) AS activo, " & colsFusion & " " &
                "ISNULL(u.usuario, '') AS usuario_cuenta, ISNULL(perf.desc_perfil, '') AS perfil_cuenta, ISNULL(u.estado, '') AS estado_cuenta, " &
                "(SELECT COUNT(*) FROM dbo.personal_ot po WHERE po.rut = p.rut) AS cnt_pot, " &
                "(SELECT COUNT(*) FROM dbo.personal_ot_historico poh WHERE poh.rut = p.rut) AS cnt_poth, " &
                "(SELECT COUNT(*) FROM dbo.ciclo_mp_personal cmp WHERE cmp.rut = p.rut) AS cnt_mp, " &
                "(SELECT MAX(otm.fecha_inicio_ot) FROM dbo.personal_ot pot2 INNER JOIN dbo.orden_trabajo otm ON otm.num_ot = pot2.num_ot WHERE pot2.rut = p.rut) AS ult_ot " &
                "FROM dbo.personal p " &
                "LEFT JOIN dbo.cargos c ON c.idcargo = p.idcargo " &
                "LEFT JOIN dbo.seccion s ON s.idseccion = p.idseccion " &
                "LEFT JOIN dbo.centro_trabajo ct ON ct.idcentro = p.idcentro " &
                "LEFT JOIN dbo.usuario u ON LTRIM(RTRIM(u.rut)) = LTRIM(RTRIM(p.rut)) " &
                "LEFT JOIN dbo.perfiles_usuario perf ON perf.idperfil = u.idperfil " &
                "ORDER BY p.nombres, p.ap_paterno, p.rut;"

            Using da As New SqlDataAdapter(sql, cnx)
                da.SelectCommand.CommandTimeout = 45
                da.Fill(dt)
            End Using
        End Using

        ' Construir mapas de posibles duplicados por cuerpo de RUT, alias, correo y nombre+apellido
        Dim cntRuts As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
        Dim cntAlias As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
        Dim cntMail As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
        Dim cntNomAp As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)

        For Each r As DataRow In dt.Rows
            Dim rutLim As String = SeguridadHelper.NormalizarCuerpoRut(LeerStr(r, "rut_norm"))
            If Not String.IsNullOrEmpty(rutLim) Then
                cntRuts(rutLim) = If(cntRuts.ContainsKey(rutLim), cntRuts(rutLim) + 1, 1)
            End If
            Dim al As String = LeerStr(r, "alias_nom").ToUpperInvariant()
            If Not String.IsNullOrEmpty(al) Then
                cntAlias(al) = If(cntAlias.ContainsKey(al), cntAlias(al) + 1, 1)
            End If
            Dim mail As String = LeerStr(r, "email").ToUpperInvariant()
            If Not String.IsNullOrEmpty(mail) AndAlso mail.Contains("@") Then
                cntMail(mail) = If(cntMail.ContainsKey(mail), cntMail(mail) + 1, 1)
            End If
            Dim nomKey As String = (LeerStr(r, "nombres") & " " & LeerStr(r, "ap_paterno")).Trim().ToUpperInvariant()
            If Not String.IsNullOrWhiteSpace(nomKey) Then
                cntNomAp(nomKey) = If(cntNomAp.ContainsKey(nomKey), cntNomAp(nomKey) + 1, 1)
            End If
        Next

        For Each r As DataRow In dt.Rows
            Dim rutRaw As String = If(IsDBNull(r("rut_almacenado")), String.Empty, r("rut_almacenado").ToString())
            Dim rutNorm As String = LeerStr(r, "rut_norm")
            Dim dv As String = LeerStr(r, "dv")
            Dim al As String = LeerStr(r, "alias_nom")
            Dim mail As String = LeerStr(r, "email")
            Dim nomKey As String = (LeerStr(r, "nombres") & " " & LeerStr(r, "ap_paterno")).Trim().ToUpperInvariant()
            Dim rutDigits As String = SeguridadHelper.NormalizarCuerpoRut(rutNorm)

            Dim tags As New List(Of String)()
            If Not String.IsNullOrEmpty(rutDigits) AndAlso cntRuts.ContainsKey(rutDigits) AndAlso cntRuts(rutDigits) > 1 Then tags.Add("RUT similar")
            If Not String.IsNullOrEmpty(al) AndAlso cntAlias.ContainsKey(al.ToUpperInvariant()) AndAlso cntAlias(al.ToUpperInvariant()) > 1 Then tags.Add("Alias repetido")
            If Not String.IsNullOrEmpty(mail) AndAlso cntMail.ContainsKey(mail.ToUpperInvariant()) AndAlso cntMail(mail.ToUpperInvariant()) > 1 Then tags.Add("Correo repetido")
            If Not String.IsNullOrEmpty(nomKey) AndAlso cntNomAp.ContainsKey(nomKey) AndAlso cntNomAp(nomKey) > 1 Then tags.Add("Nombre/Apellido coincidente")
            If rutRaw <> rutRaw.Trim() Then tags.Add("RUT con espacios")

            Dim cntPot As Integer = LeerInt(r, "cnt_pot")
            Dim cntPoth As Integer = LeerInt(r, "cnt_poth")
            Dim cntMp As Integer = LeerInt(r, "cnt_mp")
            Dim tieneUsr As Integer = If(String.IsNullOrWhiteSpace(LeerStr(r, "usuario_cuenta")), 0, 1)

            Dim fNac As String = If(IsDBNull(r("fecha_nacimiento")), String.Empty, Utilitarios.ObtenerFechaSegura(r("fecha_nacimiento")).ToString("dd-MM-yyyy"))
            Dim fIng As String = If(IsDBNull(r("fecha_ingreso")), String.Empty, Utilitarios.ObtenerFechaSegura(r("fecha_ingreso")).ToString("dd-MM-yyyy"))
            Dim fUlt As String = If(IsDBNull(r("ult_ot")), "(Sin OT)", Utilitarios.ObtenerFechaSegura(r("ult_ot")).ToString("dd-MM-yyyy"))

            resultado.Add(New PersonaCandidataInfo() With {
                .RutAlmacenado = rutRaw,
                .RutNormalizado = rutNorm,
                .Dv = dv,
                .CodInterno = LeerStr(r, "cod_interno"),
                .Nombres = LeerStr(r, "nombres"),
                .ApPaterno = LeerStr(r, "ap_paterno"),
                .ApMaterno = LeerStr(r, "ap_materno"),
                .Email = mail,
                .AliasNombre = al,
                .Fono = LeerStr(r, "fono"),
                .Celular = LeerStr(r, "celular"),
                .Direccion = LeerStr(r, "direccion"),
                .FechaNacimiento = fNac,
                .FechaIngreso = fIng,
                .IdCargo = LeerInt(r, "idcargo"),
                .CargoDesc = LeerStr(r, "desc_cargo"),
                .IdSeccion = LeerInt(r, "idseccion"),
                .SeccionDesc = LeerStr(r, "desc_seccion"),
                .IdCentro = LeerInt(r, "idcentro"),
                .PlantaDesc = LeerStr(r, "desc_centro"),
                .Activo = LeerBool(r, "activo", True),
                .Fusionado = LeerBool(r, "fusionado", False),
                .RutFusionPrincipal = LeerStr(r, "rut_fusion_principal"),
                .UsuarioCuenta = LeerStr(r, "usuario_cuenta"),
                .PerfilCuenta = LeerStr(r, "perfil_cuenta"),
                .EstadoCuenta = LeerStr(r, "estado_cuenta"),
                .CantOtDistinct = cntPot + cntPoth,
                .CantRelacionesTotal = cntPot + cntPoth + cntMp + tieneUsr,
                .UltimoMovimiento = fUlt,
                .RutValido = SeguridadHelper.ValidarRutChileno(rutNorm, dv),
                .PosibleDuplicado = String.Join(", ", tags)
            })
        Next

        Return resultado
    End Function

    ''' <summary>
    ''' Etapa A: construye la matriz editable de campos personales comparando el registro principal vs los secundarios.
    ''' </summary>
    Public Function ConstruirMatrizCamposPersonales(ByVal principalInfo As PersonaCandidataInfo, ByVal secundarios As List(Of PersonaCandidataInfo)) As List(Of CampoPersonalDecision)
        Dim lista As New List(Of CampoPersonalDecision)()
        If principalInfo Is Nothing Then Return lista

        Dim agregarCampo = Sub(cod As String, eti As String, valPrin As String, getter As Func(Of PersonaCandidataInfo, String))
                               Dim valsSec As New List(Of String)()
                               For Each s In secundarios
                                   Dim vs As String = If(getter(s), String.Empty).Trim()
                                   If Not String.IsNullOrEmpty(vs) AndAlso Not valsSec.Contains(vs) Then
                                       valsSec.Add(vs)
                                   End If
                               Next
                               Dim secResumen As String = String.Join(" | ", valsSec)
                               Dim decisionIni As String = "Mantener Principal"
                               Dim finalIni As String = valPrin
                               If String.IsNullOrWhiteSpace(valPrin) AndAlso valsSec.Count > 0 Then
                                   decisionIni = "Completar si Vacío"
                                   finalIni = valsSec(0)
                               End If
                               lista.Add(New CampoPersonalDecision() With {
                                   .CampoTecnico = cod,
                                   .Etiqueta = eti,
                                   .ValorPrincipal = valPrin,
                                   .ValorSecundarioResumen = secResumen,
                                   .Decision = decisionIni,
                                   .ValorFinalElegido = finalIni
                               })
                           End Sub

        agregarCampo("nombres", "Nombres", principalInfo.Nombres, Function(p) p.Nombres)
        agregarCampo("ap_paterno", "Apellido Paterno", principalInfo.ApPaterno, Function(p) p.ApPaterno)
        agregarCampo("ap_materno", "Apellido Materno", principalInfo.ApMaterno, Function(p) p.ApMaterno)
        agregarCampo("email", "Correo Electrónico", principalInfo.Email, Function(p) p.Email)
        agregarCampo("alias", "Alias / Firma", principalInfo.AliasNombre, Function(p) p.AliasNombre)
        agregarCampo("fono", "Teléfono", principalInfo.Fono, Function(p) p.Fono)
        agregarCampo("celular", "Celular", principalInfo.Celular, Function(p) p.Celular)
        agregarCampo("direccion", "Dirección", principalInfo.Direccion, Function(p) p.Direccion)
        agregarCampo("cargo", "Cargo", principalInfo.CargoDesc, Function(p) p.CargoDesc)
        agregarCampo("planta", "Planta", principalInfo.PlantaDesc, Function(p) p.PlantaDesc)
        agregarCampo("seccion", "Sección", principalInfo.SeccionDesc, Function(p) p.SeccionDesc)

        Return lista
    End Function

    ''' <summary>
    ''' Etapa B y C: inspecciona órdenes de trabajo y todas las relaciones cruzadas de los registros secundarios seleccionados.
    ''' </summary>
    Public Sub AnalizarRelacionesYOrdenes(ByVal principalInfo As PersonaCandidataInfo,
                                          ByVal secundarios As List(Of PersonaCandidataInfo),
                                          ByRef outOrdenes As List(Of OtRelacionFusionItem),
                                          ByRef outCategorias As List(Of CategoriaRelacionResumen),
                                          ByRef outConflictos As List(Of ConflictoFusionItem))
        outOrdenes = New List(Of OtRelacionFusionItem)()
        outCategorias = New List(Of CategoriaRelacionResumen)()
        outConflictos = New List(Of ConflictoFusionItem)()
        If principalInfo Is Nothing OrElse secundarios Is Nothing OrElse secundarios.Count = 0 Then Exit Sub

        If Not principalInfo.RutValido Then
            outConflictos.Add(New ConflictoFusionItem() With {
                .Severidad = "ADVERTENCIA",
                .Categoria = "Identificación RUT/DV",
                .Descripcion = String.Format("El registro principal ({0}-{1}) posee un dígito verificador inválido según módulo 11.", principalInfo.RutNormalizado, principalInfo.Dv),
                .EsBloqueante = False
            })
        End If
        If principalInfo.Fusionado Then
            outConflictos.Add(New ConflictoFusionItem() With {
                .Severidad = "BLOQUEANTE",
                .Categoria = "Registro ya fusionado",
                .Descripcion = String.Format("El registro principal elegido ({0}) ya fue marcado como fusionado hacia {1}.", principalInfo.RutNormalizado, principalInfo.RutFusionPrincipal),
                .EsBloqueante = True
            })
        End If

        For Each s In secundarios
            If Not s.RutValido Then
                outConflictos.Add(New ConflictoFusionItem() With {
                    .Severidad = "ADVERTENCIA",
                    .Categoria = "Identificación RUT/DV",
                    .Descripcion = String.Format("Registro secundario {0}-{1} ({2} {3}) tiene DV inválido.", s.RutNormalizado, s.Dv, s.Nombres, s.ApPaterno),
                    .EsBloqueante = False
                })
            End If
            If s.Fusionado Then
                outConflictos.Add(New ConflictoFusionItem() With {
                    .Severidad = "BLOQUEANTE",
                    .Categoria = "Registro ya fusionado",
                    .Descripcion = String.Format("El registro secundario {0} ya fue fusionado anteriormente hacia {1}.", s.RutNormalizado, s.RutFusionPrincipal),
                    .EsBloqueante = True
                })
            End If
            If Not String.Equals(principalInfo.ApPaterno, s.ApPaterno, StringComparison.OrdinalIgnoreCase) AndAlso
               Not String.Equals(principalInfo.Nombres, s.Nombres, StringComparison.OrdinalIgnoreCase) Then
                outConflictos.Add(New ConflictoFusionItem() With {
                    .Severidad = "ADVERTENCIA",
                    .Categoria = "Posible persona distinta",
                    .Descripcion = String.Format("Nombre diferente entre principal ('{0} {1}') y secundario ('{2} {3}'). Verifique identidad antes de confirmar.",
                                                 principalInfo.Nombres, principalInfo.ApPaterno, s.Nombres, s.ApPaterno),
                    .EsBloqueante = False
                })
            End If
            If Not String.IsNullOrWhiteSpace(principalInfo.UsuarioCuenta) AndAlso Not String.IsNullOrWhiteSpace(s.UsuarioCuenta) Then
                outConflictos.Add(New ConflictoFusionItem() With {
                    .Severidad = "SEGURIDAD",
                    .Categoria = "Cuentas de Acceso Múltiples",
                    .Descripcion = String.Format("Tanto principal ('{0}', perfil '{1}') como secundario ('{2}', perfil '{3}') tienen cuenta en dbo.usuario. Revise la acción de cuenta antes de fusionar.",
                                                 principalInfo.UsuarioCuenta, principalInfo.PerfilCuenta, s.UsuarioCuenta, s.PerfilCuenta),
                    .EsBloqueante = False
                })
            End If
        Next

        Dim secRuts As New List(Of String)()
        Dim secAliases As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        For Each s In secundarios
            secRuts.Add(s.RutAlmacenado)
            If Not String.IsNullOrWhiteSpace(s.AliasNombre) Then secAliases.Add(s.AliasNombre.Trim())
        Next

        Dim dupPot As Integer = 0, dupPoth As Integer = 0, cntMp As Integer = 0, dupMp As Integer = 0
        Dim cntAliasOt As Integer = 0, cntTurnos As Integer = 0, cntUsuariosSec As Integer = 0, cntDetReg As Integer = 0

        Using cnx As New SqlConnection()
            Dim conexion As New Conexion()
            conexion.Conectar(cnx)

            ' Construir parámetros dinámicos seguros para secundarios
            Dim paramDefs As New List(Of String)()
            For i As Integer = 0 To secRuts.Count - 1
                paramDefs.Add("@r" & i.ToString())
            Next
            Dim inClause As String = String.Join(",", paramDefs)

            ' 1. personal_ot
            Dim sqlPot As String =
                "SELECT po.num_ot, po.rut, ISNULL(po.obs_personal,'') AS obs_personal, " &
                "ot.fecha_inicio_ot, ot.estado, ot.desc_breve, ot.per_solicita, ot.per_recepcion, ot.per_cierre, ot.tiempo_detencion, " &
                "ISNULL(n.desc_nodo,'') AS maquina, ISNULL(ct.desc_centro,'') AS planta, ISNULL(s.desc_seccion,'') AS seccion, " &
                "LTRIM(RTRIM(CONCAT(p.nombres,' ',p.ap_paterno))) AS tec_nombre, " &
                "CASE WHEN EXISTS (SELECT 1 FROM dbo.personal_ot po2 WHERE po2.num_ot = po.num_ot AND po2.rut = @prin) THEN 1 ELSE 0 END AS dup_en_prin " &
                "FROM dbo.personal_ot po " &
                "INNER JOIN dbo.orden_trabajo ot ON ot.num_ot = po.num_ot " &
                "LEFT JOIN dbo.nodo n ON n.idnodo = ot.idnodo " &
                "LEFT JOIN dbo.personal p ON p.rut = po.rut " &
                "LEFT JOIN dbo.centro_trabajo ct ON ct.idcentro = p.idcentro " &
                "LEFT JOIN dbo.seccion s ON s.idseccion = p.idseccion " &
                "WHERE po.rut IN (" & inClause & ") ORDER BY ot.fecha_inicio_ot DESC, po.num_ot DESC;"

            Using cmdPot As New SqlCommand(sqlPot, cnx)
                cmdPot.CommandTimeout = 45
                cmdPot.Parameters.AddWithValue("@prin", principalInfo.RutAlmacenado)
                For i As Integer = 0 To secRuts.Count - 1
                    cmdPot.Parameters.AddWithValue("@r" & i.ToString(), secRuts(i))
                Next
                Using dr = cmdPot.ExecuteReader()
                    While dr.Read()
                        Dim yaDup As Boolean = Convert.ToInt32(dr("dup_en_prin")) = 1
                        If yaDup Then dupPot += 1
                        outOrdenes.Add(New OtRelacionFusionItem() With {
                            .Incorporar = True,
                            .OrigenTabla = "personal_ot",
                            .NumOt = Convert.ToInt32(dr("num_ot")),
                            .FechaOt = If(IsDBNull(dr("fecha_inicio_ot")), "", Utilitarios.ObtenerFechaSegura(dr("fecha_inicio_ot")).ToString("dd-MM-yyyy")),
                            .Maquina = If(IsDBNull(dr("maquina")), "", dr("maquina").ToString().Trim()),
                            .Planta = If(IsDBNull(dr("planta")), "", dr("planta").ToString().Trim()),
                            .Seccion = If(IsDBNull(dr("seccion")), "", dr("seccion").ToString().Trim()),
                            .EstadoOt = If(IsDBNull(dr("estado")), "", dr("estado").ToString().Trim()),
                            .RutOrigen = dr("rut").ToString(),
                            .TecnicoOrigen = If(IsDBNull(dr("tec_nombre")), "", dr("tec_nombre").ToString().Trim()),
                            .Solicitante = If(IsDBNull(dr("per_solicita")), "", dr("per_solicita").ToString().Trim()),
                            .Responsable = If(Not IsDBNull(dr("per_cierre")) AndAlso Not String.IsNullOrWhiteSpace(dr("per_cierre").ToString()), dr("per_cierre").ToString().Trim(), If(IsDBNull(dr("per_recepcion")), "", dr("per_recepcion").ToString().Trim())),
                            .HorasDetencion = If(IsDBNull(dr("tiempo_detencion")), "0", Utilitarios.SafeDouble(dr("tiempo_detencion"), 0.0R).ToString("0.0")),
                            .ObservacionOt = If(IsDBNull(dr("desc_breve")), "", dr("desc_breve").ToString().Trim()),
                            .ObsPersonal = If(IsDBNull(dr("obs_personal")), "", dr("obs_personal").ToString().Trim()),
                            .YaExisteEnPrincipal = yaDup
                        })
                    End While
                End Using
            End Using

            ' 2. personal_ot_historico
            Dim sqlPoth As String =
                "SELECT po.num_ot, po.rut, ISNULL(po.obs_personal,'') AS obs_personal, " &
                "ot.fecha_inicio_ot, ot.estado, ot.desc_breve, ot.per_solicita, ot.per_recepcion, ot.per_cierre, ot.tiempo_detencion, " &
                "ISNULL(n.desc_nodo,'') AS maquina, " &
                "CASE WHEN EXISTS (SELECT 1 FROM dbo.personal_ot_historico po2 WHERE po2.num_ot = po.num_ot AND po2.rut = @prin) THEN 1 ELSE 0 END AS dup_en_prin " &
                "FROM dbo.personal_ot_historico po " &
                "INNER JOIN dbo.orden_trabajo_historico ot ON ot.num_ot = po.num_ot " &
                "LEFT JOIN dbo.nodo n ON n.idnodo = ot.idnodo " &
                "WHERE po.rut IN (" & inClause & ") ORDER BY ot.fecha_inicio_ot DESC;"

            Using cmdPoth As New SqlCommand(sqlPoth, cnx)
                cmdPoth.CommandTimeout = 45
                cmdPoth.Parameters.AddWithValue("@prin", principalInfo.RutAlmacenado)
                For i As Integer = 0 To secRuts.Count - 1
                    cmdPoth.Parameters.AddWithValue("@r" & i.ToString(), secRuts(i))
                Next
                Using dr = cmdPoth.ExecuteReader()
                    While dr.Read()
                        Dim yaDup As Boolean = Convert.ToInt32(dr("dup_en_prin")) = 1
                        If yaDup Then dupPoth += 1
                        outOrdenes.Add(New OtRelacionFusionItem() With {
                            .Incorporar = True,
                            .OrigenTabla = "personal_ot_historico",
                            .NumOt = Convert.ToInt32(dr("num_ot")),
                            .FechaOt = If(IsDBNull(dr("fecha_inicio_ot")), "", Utilitarios.ObtenerFechaSegura(dr("fecha_inicio_ot")).ToString("dd-MM-yyyy")),
                            .Maquina = If(IsDBNull(dr("maquina")), "", dr("maquina").ToString().Trim()),
                            .Planta = "(Histórico)",
                            .Seccion = "(Histórico)",
                            .EstadoOt = If(IsDBNull(dr("estado")), "", dr("estado").ToString().Trim()),
                            .RutOrigen = dr("rut").ToString(),
                            .TecnicoOrigen = "",
                            .Solicitante = If(IsDBNull(dr("per_solicita")), "", dr("per_solicita").ToString().Trim()),
                            .Responsable = If(IsDBNull(dr("per_cierre")), "", dr("per_cierre").ToString().Trim()),
                            .HorasDetencion = If(IsDBNull(dr("tiempo_detencion")), "0", Utilitarios.SafeDouble(dr("tiempo_detencion"), 0.0R).ToString("0.0")),
                            .ObservacionOt = If(IsDBNull(dr("desc_breve")), "", dr("desc_breve").ToString().Trim()),
                            .ObsPersonal = If(IsDBNull(dr("obs_personal")), "", dr("obs_personal").ToString().Trim()),
                            .YaExisteEnPrincipal = yaDup
                        })
                    End While
                End Using
            End Using

            ' 3. ciclo_mp_personal
            Dim sqlMp As String =
                "SELECT COUNT(*) AS tot, " &
                "ISNULL(SUM(CASE WHEN c2.rut IS NOT NULL THEN 1 ELSE 0 END), 0) AS dups " &
                "FROM dbo.ciclo_mp_personal c " &
                "LEFT JOIN dbo.ciclo_mp_personal c2 ON c2.idmant = c.idmant AND c2.idciclo = c.idciclo AND c2.rut = @prin " &
                "WHERE c.rut IN (" & inClause & ");"
            Using cmdMp As New SqlCommand(sqlMp, cnx)
                cmdMp.Parameters.AddWithValue("@prin", principalInfo.RutAlmacenado)
                For i As Integer = 0 To secRuts.Count - 1
                    cmdMp.Parameters.AddWithValue("@r" & i.ToString(), secRuts(i))
                Next
                Using dr = cmdMp.ExecuteReader()
                    If dr.Read() Then
                        cntMp = If(IsDBNull(dr("tot")), 0, Convert.ToInt32(dr("tot")))
                        dupMp = If(IsDBNull(dr("dups")), 0, Convert.ToInt32(dr("dups")))
                    End If
                End Using
            End Using

            ' 4. calendario_asignaciones_turno y ot_detenciones
            Dim tieneCal As Boolean = False
            Dim tieneDet As Boolean = False
            Using cmdObjs As New SqlCommand("SELECT OBJECT_ID('dbo.calendario_asignaciones_turno','U'), OBJECT_ID('dbo.ot_detenciones','U')", cnx)
                Using rObjs = cmdObjs.ExecuteReader()
                    If rObjs.Read() Then
                        tieneCal = Not IsDBNull(rObjs(0))
                        tieneDet = Not IsDBNull(rObjs(1))
                    End If
                End Using
            End Using

            If tieneCal Then
                Using cmdCal As New SqlCommand("SELECT COUNT(*) FROM dbo.calendario_asignaciones_turno WHERE rut IN (" & inClause & ")", cnx)
                    For i As Integer = 0 To secRuts.Count - 1
                        cmdCal.Parameters.AddWithValue("@r" & i.ToString(), secRuts(i).Trim())
                    Next
                    cntTurnos = Convert.ToInt32(cmdCal.ExecuteScalar())
                End Using
            End If

            Using cmdUsrCnt As New SqlCommand("SELECT COUNT(*) FROM dbo.usuario WHERE LTRIM(RTRIM(rut)) IN (" & inClause & ")", cnx)
                For i As Integer = 0 To secRuts.Count - 1
                    cmdUsrCnt.Parameters.AddWithValue("@r" & i.ToString(), secRuts(i).Trim())
                Next
                cntUsuariosSec = Convert.ToInt32(cmdUsrCnt.ExecuteScalar())
            End Using

            ' 5. Alias en orden_trabajo (solicitante/recepcion/cierre) si el secundario tiene alias distinto al del principal
            For Each s In secundarios
                If Not String.IsNullOrWhiteSpace(s.AliasNombre) AndAlso
                   Not String.Equals(s.AliasNombre.Trim(), principalInfo.AliasNombre.Trim(), StringComparison.OrdinalIgnoreCase) Then
                    Using cmdAl As New SqlCommand("SELECT COUNT(*) FROM dbo.orden_trabajo WHERE per_solicita = @al OR per_recepcion = @al OR per_cierre = @al", cnx)
                        cmdAl.Parameters.AddWithValue("@al", s.AliasNombre.Trim())
                        cntAliasOt += Convert.ToInt32(cmdAl.ExecuteScalar())
                    End Using
                    If tieneDet AndAlso Not String.IsNullOrWhiteSpace(s.UsuarioCuenta) Then
                        Using cmdDetU As New SqlCommand("SELECT COUNT(*) FROM dbo.ot_detenciones WHERE UPPER(LTRIM(RTRIM(ISNULL(usuario_registro,'')))) = UPPER(@u)", cnx)
                            cmdDetU.Parameters.AddWithValue("@u", s.UsuarioCuenta.Trim())
                            cntDetReg += Convert.ToInt32(cmdDetU.ExecuteScalar())
                        End Using
                    End If
                End If
            Next
        End Using

        outCategorias.Add(New CategoriaRelacionResumen() With {
            .Incorporar = True,
            .CodigoCategoria = "PERSONAL_OT",
            .DescripcionCategoria = "OT como Técnico Participante (orden_trabajo / personal_ot)",
            .CantidadReal = outOrdenes.FindAll(Function(o) o.OrigenTabla = "personal_ot").Count,
            .CantidadDuplicados = dupPot,
            .Observacion = If(dupPot > 0, dupPot.ToString() & " OT ya asociadas al principal se consolidarán sin duplicar.", "Migración directa de participación técnica.")
        })
        outCategorias.Add(New CategoriaRelacionResumen() With {
            .Incorporar = True,
            .CodigoCategoria = "PERSONAL_OT_HIST",
            .DescripcionCategoria = "OT Históricas como Técnico (personal_ot_historico)",
            .CantidadReal = outOrdenes.FindAll(Function(o) o.OrigenTabla = "personal_ot_historico").Count,
            .CantidadDuplicados = dupPoth,
            .Observacion = If(dupPoth > 0, dupPoth.ToString() & " históricas compartidas se consolidarán sin duplicar.", "Preserva antigüedad histórica pre-2012.")
        })
        outCategorias.Add(New CategoriaRelacionResumen() With {
            .Incorporar = True,
            .CodigoCategoria = "CICLO_MP_PERSONAL",
            .DescripcionCategoria = "Mantenciones Preventivas asignadas (ciclo_mp_personal)",
            .CantidadReal = cntMp,
            .CantidadDuplicados = dupMp,
            .Observacion = If(dupMp > 0, dupMp.ToString() & " ciclos ya vinculados al principal se deduplicarán.", "Mantiene cumplimiento preventivo.")
        })
        outCategorias.Add(New CategoriaRelacionResumen() With {
            .Incorporar = True,
            .CodigoCategoria = "CALENDARIO_TURNOS",
            .DescripcionCategoria = "Asignaciones en Calendario de Turnos",
            .CantidadReal = cntTurnos,
            .CantidadDuplicados = 0,
            .Observacion = "Reasigna rut del calendario hacia el registro principal."
        })
        outCategorias.Add(New CategoriaRelacionResumen() With {
            .Incorporar = False,
            .CodigoCategoria = "ALIAS_OT_CABECERA",
            .DescripcionCategoria = "Menciones por Alias en Solicita/Recibe/Cierre de OT",
            .CantidadReal = cntAliasOt,
            .CantidadDuplicados = 0,
            .Observacion = "Por defecto conserva la identidad histórica impresa en la OT; activar solo si corresponde unificar alias."
        })
        outCategorias.Add(New CategoriaRelacionResumen() With {
            .Incorporar = True,
            .CodigoCategoria = "CUENTAS_USUARIO",
            .DescripcionCategoria = "Cuentas de Acceso en dbo.usuario",
            .CantidadReal = cntUsuariosSec,
            .CantidadDuplicados = 0,
            .Observacion = "Desactiva cuentas secundarias sin copiar contraseñas ni alterar privilegios."
        })
    End Sub

    ''' <summary>
    ''' Etapa E: Ejecuta la consolidación integral dentro de una única transacción atómica, con snapshot completo
    ''' en dbo.personal_fusion_lotes / equivalencias / detalle para auditoría y reversión segura.
    ''' </summary>
    Public Function EjecutarFusionTransaccional(ByVal req As SolicitudFusionPersonal) As ResultadoFusionPersonal
        Dim res As New ResultadoFusionPersonal()
        If req Is Nothing OrElse String.IsNullOrWhiteSpace(req.RutPrincipalAlmacenado) OrElse req.RutsSecundariosAlmacenados.Count = 0 Then
            res.Mensaje = "Debe seleccionar un registro principal y al menos un registro secundario."
            Return res
        End If
        If Not Usuario.TienePermisoModulo(Usuario.PermisoFusionPersonal) Then
            res.Mensaje = "No posee autorización para ejecutar fusión de personal."
            Return res
        End If
        If String.IsNullOrWhiteSpace(req.Motivo) Then
            res.Mensaje = "Debe ingresar el motivo de la fusión para la auditoría."
            Return res
        End If

        Dim sw As New Stopwatch()
        sw.Start()
        Dim sesion As String = Usuario.ObtenerSesionActualSegura()

        Using cnx As New SqlConnection()
            Dim conexion As New Conexion()
            conexion.Conectar(cnx)

            Using cmdChk As New SqlCommand("SELECT OBJECT_ID('dbo.personal_fusion_lotes','U')", cnx)
                If IsDBNull(cmdChk.ExecuteScalar()) Then
                    res.Mensaje = "Las tablas de auditoría de fusión (dbo.personal_fusion_lotes) no existen. Ejecute migración DBA v2026.4.0."
                    Return res
                End If
            End Using

            Using tx As SqlTransaction = cnx.BeginTransaction(IsolationLevel.ReadCommitted)
                Try
                    ' 1. Bloquear filas origen y destino
                    Dim todosRuts As New List(Of String) From {req.RutPrincipalAlmacenado}
                    todosRuts.AddRange(req.RutsSecundariosAlmacenados)
                    For Each rCheck In todosRuts
                        Using cmdLk As New SqlCommand("SELECT TOP 1 rut, ISNULL(fusionado,0) FROM dbo.personal WITH (UPDLOCK, HOLDLOCK) WHERE rut = @r", cnx, tx)
                            cmdLk.Parameters.AddWithValue("@r", rCheck)
                            Using dr = cmdLk.ExecuteReader()
                                If Not dr.Read() Then
                                    tx.Rollback()
                                    res.Mensaje = "El registro con RUT '" & rCheck.Trim() & "' no fue encontrado en base de datos."
                                    Return res
                                End If
                                If Convert.ToBoolean(dr(1)) Then
                                    tx.Rollback()
                                    res.Mensaje = "El registro '" & rCheck.Trim() & "' ya se encuentra marcado como fusionado."
                                    Return res
                                End If
                            End Using
                        End Using
                    Next

                    ' 2. Crear lote maestro
                    Dim idLote As Integer = 0
                    Dim resumenJson As String = JsonSerializer.Serialize(New With {
                        .Principal = req.RutPrincipalAlmacenado.Trim(),
                        .Secundarios = req.RutsSecundariosAlmacenados.ConvertAll(Function(x) x.Trim()),
                        .AccionCuentas = req.AccionCuentasUsuario,
                        .Fecha = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                    })
                    Using cmdLote As New SqlCommand(
                        "INSERT INTO dbo.personal_fusion_lotes (rut_principal, usuario_ejecutor, nombre_pc, motivo, estado, resumen_json) " &
                        "VALUES (@prin, @usr, @pc, @mot, 'APLICADA', @json); SELECT CAST(SCOPE_IDENTITY() AS INT);", cnx, tx)
                        cmdLote.Parameters.AddWithValue("@prin", req.RutPrincipalAlmacenado)
                        cmdLote.Parameters.AddWithValue("@usr", sesion)
                        cmdLote.Parameters.AddWithValue("@pc", My.Computer.Name)
                        cmdLote.Parameters.AddWithValue("@mot", req.Motivo.Trim())
                        cmdLote.Parameters.AddWithValue("@json", resumenJson)
                        idLote = Convert.ToInt32(cmdLote.ExecuteScalar())
                    End Using

                    ' 3. Aplicar decisiones de campos personales elegidas sobre Principal (guardando valor previo en detalle)
                    For Each dec In req.DecisionesCampos
                        If String.Equals(dec.Decision, "Mantener Principal", StringComparison.OrdinalIgnoreCase) Then Continue For
                        Dim colUpdate As String = String.Empty
                        Select Case dec.CampoTecnico
                            Case "nombres", "ap_paterno", "ap_materno", "email", "alias", "direccion"
                                colUpdate = dec.CampoTecnico
                        End Select
                        If String.IsNullOrEmpty(colUpdate) Then Continue For
                        If String.Equals(dec.ValorPrincipal, dec.ValorFinalElegido, StringComparison.Ordinal) Then Continue For

                        Using cmdUpdC As New SqlCommand("UPDATE dbo.personal SET " & colUpdate & " = @val WHERE rut = @prin", cnx, tx)
                            cmdUpdC.Parameters.AddWithValue("@val", If(dec.ValorFinalElegido, String.Empty).Trim())
                            cmdUpdC.Parameters.AddWithValue("@prin", req.RutPrincipalAlmacenado)
                            cmdUpdC.ExecuteNonQuery()
                        End Using

                        InsertarDetalleFusion(cnx, tx, idLote, "personal." & colUpdate, req.RutPrincipalAlmacenado, "CAMPO_PERSONAL",
                                              req.RutPrincipalAlmacenado, req.RutPrincipalAlmacenado, dec.ValorPrincipal, dec.ValorFinalElegido)
                        res.CamposActualizados += 1
                    Next

                    ' 4. Migrar Órdenes de Trabajo seleccionadas en Etapa B (personal_ot y personal_ot_historico)
                    Dim incluirPot As Boolean = req.CategoriasSeleccionadas.Contains("PERSONAL_OT")
                    Dim incluirPoth As Boolean = req.CategoriasSeleccionadas.Contains("PERSONAL_OT_HIST")
                    If req.OrdenesSeleccionadas IsNot Nothing Then
                        For Each otItem In req.OrdenesSeleccionadas
                            If Not otItem.Incorporar Then Continue For
                            If otItem.OrigenTabla = "personal_ot" AndAlso Not incluirPot Then Continue For
                            If otItem.OrigenTabla = "personal_ot_historico" AndAlso Not incluirPoth Then Continue For

                            Dim tbl As String = If(otItem.OrigenTabla = "personal_ot_historico", "personal_ot_historico", "personal_ot")
                            Dim existePrin As Boolean = False
                            Using cmdEx As New SqlCommand("SELECT COUNT(1) FROM dbo." & tbl & " WHERE num_ot = @ot AND rut = @prin", cnx, tx)
                                cmdEx.Parameters.AddWithValue("@ot", otItem.NumOt)
                                cmdEx.Parameters.AddWithValue("@prin", req.RutPrincipalAlmacenado)
                                existePrin = Convert.ToInt32(cmdEx.ExecuteScalar()) > 0
                            End Using

                            If existePrin Then
                                ' Ya está vinculado al principal: no duplicar relación; conservar snapshot y limpiar vínculo redundante
                                Using cmdDelDup As New SqlCommand("DELETE FROM dbo." & tbl & " WHERE num_ot = @ot AND rut = @sec", cnx, tx)
                                    cmdDelDup.Parameters.AddWithValue("@ot", otItem.NumOt)
                                    cmdDelDup.Parameters.AddWithValue("@sec", otItem.RutOrigen)
                                    If cmdDelDup.ExecuteNonQuery() > 0 Then
                                        InsertarDetalleFusion(cnx, tx, idLote, tbl, otItem.NumOt.ToString(), "OMITIDO_DUPLICADO",
                                                              otItem.RutOrigen, req.RutPrincipalAlmacenado, otItem.ObsPersonal, "(Consolidado sobre principal sin duplicar)")
                                        res.DuplicadosEvitados += 1
                                    End If
                                End Using
                            Else
                                Using cmdMig As New SqlCommand("UPDATE dbo." & tbl & " SET rut = @prin WHERE num_ot = @ot AND rut = @sec", cnx, tx)
                                    cmdMig.Parameters.AddWithValue("@prin", req.RutPrincipalAlmacenado)
                                    cmdMig.Parameters.AddWithValue("@ot", otItem.NumOt)
                                    cmdMig.Parameters.AddWithValue("@sec", otItem.RutOrigen)
                                    If cmdMig.ExecuteNonQuery() > 0 Then
                                        InsertarDetalleFusion(cnx, tx, idLote, tbl, otItem.NumOt.ToString(), "REASIGNADO",
                                                              otItem.RutOrigen, req.RutPrincipalAlmacenado, otItem.RutOrigen, req.RutPrincipalAlmacenado)
                                        res.ReferenciasMigradas += 1
                                    End If
                                End Using
                            End If
                        Next
                    End If

                    ' 5. Migrar ciclos MP (ciclo_mp_personal) si está marcado
                    If req.CategoriasSeleccionadas.Contains("CICLO_MP_PERSONAL") Then
                        For Each rutSec In req.RutsSecundariosAlmacenados
                            Dim dtMpRows As New DataTable()
                            Using daMp As New SqlDataAdapter("SELECT idmant, idciclo FROM dbo.ciclo_mp_personal WHERE rut = @sec", cnx)
                                daMp.SelectCommand.Transaction = tx
                                daMp.SelectCommand.Parameters.AddWithValue("@sec", rutSec)
                                daMp.Fill(dtMpRows)
                            End Using
                            For Each mr As DataRow In dtMpRows.Rows
                                Dim idm As Integer = Convert.ToInt32(mr("idmant"))
                                Dim idc As Integer = Convert.ToInt32(mr("idciclo"))
                                Dim existeMp As Boolean = False
                                Using cmdChkM As New SqlCommand("SELECT COUNT(1) FROM dbo.ciclo_mp_personal WHERE idmant = @m AND idciclo = @c AND rut = @prin", cnx, tx)
                                    cmdChkM.Parameters.AddWithValue("@m", idm)
                                    cmdChkM.Parameters.AddWithValue("@c", idc)
                                    cmdChkM.Parameters.AddWithValue("@prin", req.RutPrincipalAlmacenado)
                                    existeMp = Convert.ToInt32(cmdChkM.ExecuteScalar()) > 0
                                End Using
                                If existeMp Then
                                    Using cmdDelM As New SqlCommand("DELETE FROM dbo.ciclo_mp_personal WHERE idmant = @m AND idciclo = @c AND rut = @sec", cnx, tx)
                                        cmdDelM.Parameters.AddWithValue("@m", idm)
                                        cmdDelM.Parameters.AddWithValue("@c", idc)
                                        cmdDelM.Parameters.AddWithValue("@sec", rutSec)
                                        cmdDelM.ExecuteNonQuery()
                                    End Using
                                    InsertarDetalleFusion(cnx, tx, idLote, "ciclo_mp_personal", idm.ToString() & "|" & idc.ToString(), "OMITIDO_DUPLICADO",
                                                          rutSec, req.RutPrincipalAlmacenado, rutSec, "(Consolidado MP)")
                                    res.DuplicadosEvitados += 1
                                Else
                                    Using cmdUpdM As New SqlCommand("UPDATE dbo.ciclo_mp_personal SET rut = @prin WHERE idmant = @m AND idciclo = @c AND rut = @sec", cnx, tx)
                                        cmdUpdM.Parameters.AddWithValue("@prin", req.RutPrincipalAlmacenado)
                                        cmdUpdM.Parameters.AddWithValue("@m", idm)
                                        cmdUpdM.Parameters.AddWithValue("@c", idc)
                                        cmdUpdM.Parameters.AddWithValue("@sec", rutSec)
                                        cmdUpdM.ExecuteNonQuery()
                                    End Using
                                    InsertarDetalleFusion(cnx, tx, idLote, "ciclo_mp_personal", idm.ToString() & "|" & idc.ToString(), "REASIGNADO",
                                                          rutSec, req.RutPrincipalAlmacenado, rutSec, req.RutPrincipalAlmacenado)
                                    res.ReferenciasMigradas += 1
                                End If
                            Next
                        Next
                    End If

                    ' 6. Migrar calendario_asignaciones_turno si está marcado
                    If req.CategoriasSeleccionadas.Contains("CALENDARIO_TURNOS") Then
                        For Each rutSec In req.RutsSecundariosAlmacenados
                            Using cmdT As New SqlCommand(
                                "IF OBJECT_ID('dbo.calendario_asignaciones_turno','U') IS NOT NULL " &
                                "SELECT idasignacion FROM dbo.calendario_asignaciones_turno WHERE LTRIM(RTRIM(ISNULL(rut,''))) = LTRIM(RTRIM(@sec))", cnx, tx)
                                cmdT.Parameters.AddWithValue("@sec", rutSec)
                                Dim idsTurnos As New List(Of Integer)()
                                Using drT = cmdT.ExecuteReader()
                                    While drT.Read()
                                        idsTurnos.Add(Convert.ToInt32(drT(0)))
                                    End While
                                End Using
                                For Each idAsig In idsTurnos
                                    Using cmdUt As New SqlCommand("UPDATE dbo.calendario_asignaciones_turno SET rut = @prin WHERE idasignacion = @id", cnx, tx)
                                        cmdUt.Parameters.AddWithValue("@prin", req.RutPrincipalAlmacenado.Trim())
                                        cmdUt.Parameters.AddWithValue("@id", idAsig)
                                        cmdUt.ExecuteNonQuery()
                                    End Using
                                    InsertarDetalleFusion(cnx, tx, idLote, "calendario_asignaciones_turno", idAsig.ToString(), "REASIGNADO",
                                                          rutSec, req.RutPrincipalAlmacenado, rutSec.Trim(), req.RutPrincipalAlmacenado.Trim())
                                    res.ReferenciasMigradas += 1
                                Next
                            End Using
                        Next
                    End If

                    ' 6b. Opcional: Alias histórico en orden_trabajo si el usuario lo activó explícitamente en Etapa C
                    If req.CategoriasSeleccionadas.Contains("ALIAS_OT_CABECERA") Then
                        Dim prinAlias As String = String.Empty
                        Using cmdPal As New SqlCommand("SELECT TOP 1 LTRIM(RTRIM(ISNULL(alias,''))) FROM dbo.personal WHERE rut = @prin", cnx, tx)
                            cmdPal.Parameters.AddWithValue("@prin", req.RutPrincipalAlmacenado)
                            prinAlias = Convert.ToString(cmdPal.ExecuteScalar()).Trim()
                        End Using
                        If Not String.IsNullOrEmpty(prinAlias) Then
                            For Each rutSec In req.RutsSecundariosAlmacenados
                                Dim secAlias As String = String.Empty
                                Using cmdSal As New SqlCommand("SELECT TOP 1 LTRIM(RTRIM(ISNULL(alias,''))) FROM dbo.personal WHERE rut = @sec", cnx, tx)
                                    cmdSal.Parameters.AddWithValue("@sec", rutSec)
                                    secAlias = Convert.ToString(cmdSal.ExecuteScalar()).Trim()
                                End Using
                                If Not String.IsNullOrEmpty(secAlias) AndAlso Not String.Equals(secAlias, prinAlias, StringComparison.OrdinalIgnoreCase) Then
                                    For Each colNom In New String() {"per_solicita", "per_recepcion", "per_cierre"}
                                        Dim idsOt As New List(Of Integer)()
                                        Using cmdSelOtAl As New SqlCommand("SELECT num_ot FROM dbo.orden_trabajo WHERE " & colNom & " = @al", cnx, tx)
                                            cmdSelOtAl.Parameters.AddWithValue("@al", secAlias)
                                            Using drAl = cmdSelOtAl.ExecuteReader()
                                                While drAl.Read()
                                                    idsOt.Add(Convert.ToInt32(drAl(0)))
                                                End While
                                            End Using
                                        End Using
                                        For Each otId In idsOt
                                            Using cmdUpdAl As New SqlCommand("UPDATE dbo.orden_trabajo SET " & colNom & " = @prinAl WHERE num_ot = @ot", cnx, tx)
                                                cmdUpdAl.Parameters.AddWithValue("@prinAl", prinAlias)
                                                cmdUpdAl.Parameters.AddWithValue("@ot", otId)
                                                cmdUpdAl.ExecuteNonQuery()
                                            End Using
                                            InsertarDetalleFusion(cnx, tx, idLote, "orden_trabajo." & colNom, otId.ToString(), "REASIGNADO_ALIAS",
                                                                  rutSec, req.RutPrincipalAlmacenado, secAlias, prinAlias)
                                            res.ReferenciasMigradas += 1
                                        Next
                                    Next
                                End If
                            Next
                        End If
                    End If

                    ' 7. Cuentas de Usuario (NUNCA copia contraseñas ni fusiona permisos automáticamente)
                    If req.CategoriasSeleccionadas.Contains("CUENTAS_USUARIO") AndAlso
                       Not String.Equals(req.AccionCuentasUsuario, OpcionCuentaUsuario.NoModificarCuentas, StringComparison.Ordinal) Then
                        For Each rutSec In req.RutsSecundariosAlmacenados
                            Using cmdUsrSel As New SqlCommand("SELECT TOP 1 rut, usuario, estado FROM dbo.usuario WHERE LTRIM(RTRIM(rut)) = LTRIM(RTRIM(@sec))", cnx, tx)
                                cmdUsrSel.Parameters.AddWithValue("@sec", rutSec)
                                Dim rUsrDb As String = String.Empty, nomUsr As String = String.Empty, estPrev As String = String.Empty
                                Using drU = cmdUsrSel.ExecuteReader()
                                    If drU.Read() Then
                                        rUsrDb = drU(0).ToString()
                                        nomUsr = drU(1).ToString().Trim()
                                        estPrev = drU(2).ToString().Trim()
                                    End If
                                End Using
                                If Not String.IsNullOrEmpty(rUsrDb) AndAlso Not String.Equals(estPrev, "D", StringComparison.OrdinalIgnoreCase) Then
                                    If String.Equals(nomUsr, Usuario.NombreUsuarioActual, StringComparison.OrdinalIgnoreCase) Then
                                        tx.Rollback()
                                        res.Mensaje = "No es posible desactivar la cuenta de usuario de la sesión actualmente conectada."
                                        Return res
                                    End If
                                    Using cmdDesU As New SqlCommand("UPDATE dbo.usuario SET estado = 'D' WHERE rut = @rDb", cnx, tx)
                                        cmdDesU.Parameters.AddWithValue("@rDb", rUsrDb)
                                        cmdDesU.ExecuteNonQuery()
                                    End Using
                                    InsertarDetalleFusion(cnx, tx, idLote, "usuario", rUsrDb, "USUARIO_DESACTIVADO",
                                                          rutSec, req.RutPrincipalAlmacenado, estPrev, "D")
                                    res.CuentasDesactivadas += 1
                                End If
                            End Using
                        Next
                    End If

                    ' 8. Marcar registros secundarios como fusionados e inactivos conservando equivalencia histórica
                    For Each rutSec In req.RutsSecundariosAlmacenados
                        Dim actPrev As Boolean = True
                        Using cmdGetAct As New SqlCommand("SELECT TOP 1 ISNULL(activo,1) FROM dbo.personal WHERE rut = @sec", cnx, tx)
                            cmdGetAct.Parameters.AddWithValue("@sec", rutSec)
                            actPrev = Convert.ToBoolean(cmdGetAct.ExecuteScalar())
                        End Using

                        Using cmdMarkSec As New SqlCommand(
                            "UPDATE dbo.personal SET activo = 0, fusionado = 1, rut_fusion_principal = @prin WHERE rut = @sec", cnx, tx)
                            cmdMarkSec.Parameters.AddWithValue("@prin", req.RutPrincipalAlmacenado)
                            cmdMarkSec.Parameters.AddWithValue("@sec", rutSec)
                            cmdMarkSec.ExecuteNonQuery()
                        End Using

                        Using cmdEq As New SqlCommand(
                            "INSERT INTO dbo.personal_fusion_equivalencias (idlote, rut_origen, rut_destino, activa) VALUES (@lote, @ori, @dest, 1)", cnx, tx)
                            cmdEq.Parameters.AddWithValue("@lote", idLote)
                            cmdEq.Parameters.AddWithValue("@ori", rutSec)
                            cmdEq.Parameters.AddWithValue("@dest", req.RutPrincipalAlmacenado)
                            cmdEq.ExecuteNonQuery()
                        End Using

                        InsertarDetalleFusion(cnx, tx, idLote, "personal", rutSec, "DESACTIVADO_SECUNDARIO",
                                              rutSec, req.RutPrincipalAlmacenado, If(actPrev, "1", "0"), "0")
                    Next

                    ' 9. Auditoría SQL
                    Using cmdAud As New SqlCommand("ING_OPERACION", cnx, tx)
                        cmdAud.CommandType = CommandType.StoredProcedure
                        cmdAud.Parameters.AddWithValue("@sesion", sesion)
                        cmdAud.Parameters.AddWithValue("@operacion", "FUSION_PERSONAL")
                        cmdAud.Parameters.AddWithValue("@tabla", "personal")
                        cmdAud.Parameters.AddWithValue("@reg_afectado", "LOTE#" & idLote.ToString() & "->" & req.RutPrincipalAlmacenado.Trim())
                        cmdAud.Parameters.AddWithValue("@nombre_pc", My.Computer.Name)
                        cmdAud.ExecuteNonQuery()
                    End Using

                    tx.Commit()
                    sw.Stop()

                    OT.InvalidarCachePersonal()
                    Conexion.InvalidarCacheCatalogos()
                    FrmResumenes.InvalidarCacheJerarquia()

                    RegistroErrores.RegistrarOperacionCritica("Personal", "FusionarPersonal",
                        String.Format("Lote #{0} aplicado: Principal={1}, Secundarios={2}, Migradas={3}, DuplicadosEvitados={4}, CuentasDesactivadas={5}",
                                      idLote, req.RutPrincipalAlmacenado.Trim(), req.RutsSecundariosAlmacenados.Count,
                                      res.ReferenciasMigradas, res.DuplicadosEvitados, res.CuentasDesactivadas),
                        sw.ElapsedMilliseconds)

                    res.Exito = True
                    res.IdLote = idLote
                    res.Mensaje = String.Format("Fusión Lote #{0} completada correctamente.{1}• Referencias migradas: {2:N0}{1}• Duplicados evitados sin sobrescribir: {3:N0}{1}• Campos actualizados: {4}{1}• Cuentas secundarias desactivadas: {5}",
                                                idLote, Environment.NewLine, res.ReferenciasMigradas, res.DuplicadosEvitados, res.CamposActualizados, res.CuentasDesactivadas)
                    Return res
                Catch exTx As Exception
                    Try
                        tx.Rollback()
                    Catch
                    End Try
                    RegistroErrores.MostrarYRegistrar(exTx, "Ejecutar Fusión de Personal")
                    res.Mensaje = "Error transaccional durante la fusión (operación revertida íntegramente): " & exTx.Message
                    Return res
                End Try
            End Using
        End Using
    End Function

    ''' <summary>
    ''' Consulta el historial de lotes de fusión realizados.
    ''' </summary>
    Public Function ObtenerHistorialLotes() As DataTable
        Dim dt As New DataTable()
        Try
            Using cnx As New SqlConnection()
                Dim conexion As New Conexion()
                conexion.Conectar(cnx)
                Using cmdChk As New SqlCommand("SELECT OBJECT_ID('dbo.personal_fusion_lotes','U')", cnx)
                    If IsDBNull(cmdChk.ExecuteScalar()) Then Return dt
                End Using
                Dim sql As String =
                    "SELECT l.idlote AS [ID Lote], LTRIM(RTRIM(l.rut_principal)) AS [RUT Principal], " &
                    "l.usuario_ejecutor AS [Ejecutor], l.fecha_fusion AS [Fecha Fusión], l.estado AS [Estado], " &
                    "l.motivo AS [Motivo], " &
                    "(SELECT COUNT(*) FROM dbo.personal_fusion_equivalencias eq WHERE eq.idlote = l.idlote) AS [Secundarios], " &
                    "(SELECT COUNT(*) FROM dbo.personal_fusion_detalle d WHERE d.idlote = l.idlote) AS [Operaciones], " &
                    "l.fecha_reversion AS [Fecha Reversión], l.usuario_reversion AS [Revertido Por] " &
                    "FROM dbo.personal_fusion_lotes l ORDER BY l.idlote DESC;"
                Using da As New SqlDataAdapter(sql, cnx)
                    da.Fill(dt)
                End Using
            End Using
        Catch ex As Exception
            RegistroErrores.RegistrarAdvertencia("Personal", "ObtenerHistorialLotes", ex.Message)
        End Try
        Return dt
    End Function

    ''' <summary>
    ''' Revierte de forma controlada e íntegra un lote de fusión previamente aplicado utilizando el snapshot exacto en personal_fusion_detalle.
    ''' </summary>
    Public Function RevertirLoteFusion(ByVal idLote As Integer) As (Exito As Boolean, Mensaje As String)
        If idLote <= 0 Then Return (False, "Debe seleccionar un lote válido para revertir.")
        If Not Usuario.TienePermisoModulo(Usuario.PermisoFusionPersonal) Then
            Return (False, "No posee autorización para revertir fusiones.")
        End If

        Dim sesion As String = Usuario.ObtenerSesionActualSegura()
        Using cnx As New SqlConnection()
            Dim conexion As New Conexion()
            conexion.Conectar(cnx)
            Using tx As SqlTransaction = cnx.BeginTransaction()
                Try
                    Dim estadoActual As String = String.Empty
                    Using cmdChk As New SqlCommand("SELECT TOP 1 estado FROM dbo.personal_fusion_lotes WITH (UPDLOCK, HOLDLOCK) WHERE idlote = @id", cnx, tx)
                        cmdChk.Parameters.AddWithValue("@id", idLote)
                        Dim o = cmdChk.ExecuteScalar()
                        If o Is Nothing OrElse IsDBNull(o) Then
                            tx.Rollback()
                            Return (False, "El lote #" & idLote.ToString() & " no existe.")
                        End If
                        estadoActual = o.ToString().Trim()
                    End Using

                    If Not String.Equals(estadoActual, "APLICADA", StringComparison.OrdinalIgnoreCase) Then
                        tx.Rollback()
                        Return (False, "El lote #" & idLote.ToString() & " ya se encuentra en estado '" & estadoActual & "'.")
                    End If

                    Dim dtDet As New DataTable()
                    Using daDet As New SqlDataAdapter("SELECT iddetalle, tabla, clave_registro, accion, rut_origen, rut_destino, valor_anterior, valor_nuevo FROM dbo.personal_fusion_detalle WHERE idlote = @id ORDER BY iddetalle DESC", cnx)
                        daDet.SelectCommand.Transaction = tx
                        daDet.SelectCommand.Parameters.AddWithValue("@id", idLote)
                        daDet.Fill(dtDet)
                    End Using

                    For Each r As DataRow In dtDet.Rows
                        Dim tbl As String = r("tabla").ToString()
                        Dim clave As String = r("clave_registro").ToString()
                        Dim accion As String = r("accion").ToString()
                        Dim rOri As String = If(IsDBNull(r("rut_origen")), "", r("rut_origen").ToString())
                        Dim rDest As String = If(IsDBNull(r("rut_destino")), "", r("rut_destino").ToString())
                        Dim vAnt As String = If(IsDBNull(r("valor_anterior")), "", r("valor_anterior").ToString())

                        Select Case accion
                            Case "DESACTIVADO_SECUNDARIO"
                                Dim actRest As Boolean = (vAnt = "1")
                                Using cmdP As New SqlCommand("UPDATE dbo.personal SET activo = @act, fusionado = 0, rut_fusion_principal = NULL WHERE rut = @ori", cnx, tx)
                                    cmdP.Parameters.AddWithValue("@act", actRest)
                                    cmdP.Parameters.AddWithValue("@ori", rOri)
                                    cmdP.ExecuteNonQuery()
                                End Using

                            Case "USUARIO_DESACTIVADO"
                                Using cmdU As New SqlCommand("UPDATE dbo.usuario SET estado = @est WHERE rut = @rDb", cnx, tx)
                                    cmdU.Parameters.AddWithValue("@est", If(String.IsNullOrWhiteSpace(vAnt), "A", vAnt))
                                    cmdU.Parameters.AddWithValue("@rDb", clave)
                                    cmdU.ExecuteNonQuery()
                                End Using

                            Case "REASIGNADO"
                                If tbl = "personal_ot" OrElse tbl = "personal_ot_historico" Then
                                    Dim numOtVal As Integer = Utilitarios.SafeInt(clave, 0)
                                    Using cmdRevOt As New SqlCommand("UPDATE dbo." & tbl & " SET rut = @ori WHERE num_ot = @ot AND rut = @dest", cnx, tx)
                                        cmdRevOt.Parameters.AddWithValue("@ori", rOri)
                                        cmdRevOt.Parameters.AddWithValue("@ot", numOtVal)
                                        cmdRevOt.Parameters.AddWithValue("@dest", rDest)
                                        cmdRevOt.ExecuteNonQuery()
                                    End Using
                                ElseIf tbl = "ciclo_mp_personal" Then
                                    Dim p() As String = clave.Split("|"c)
                                    If p.Length = 2 Then
                                        Using cmdRevMp As New SqlCommand("UPDATE dbo.ciclo_mp_personal SET rut = @ori WHERE idmant = @m AND idciclo = @c AND rut = @dest", cnx, tx)
                                            cmdRevMp.Parameters.AddWithValue("@ori", rOri)
                                            cmdRevMp.Parameters.AddWithValue("@m", Utilitarios.SafeInt(p(0), 0))
                                            cmdRevMp.Parameters.AddWithValue("@c", Utilitarios.SafeInt(p(1), 0))
                                            cmdRevMp.Parameters.AddWithValue("@dest", rDest)
                                            cmdRevMp.ExecuteNonQuery()
                                        End Using
                                    End If
                                ElseIf tbl = "calendario_asignaciones_turno" Then
                                    Using cmdRevCal As New SqlCommand("UPDATE dbo.calendario_asignaciones_turno SET rut = @ori WHERE idasignacion = @id", cnx, tx)
                                        cmdRevCal.Parameters.AddWithValue("@ori", rOri.Trim())
                                        cmdRevCal.Parameters.AddWithValue("@id", Utilitarios.SafeInt(clave, 0))
                                        cmdRevCal.ExecuteNonQuery()
                                    End Using
                                End If

                            Case "OMITIDO_DUPLICADO"
                                If tbl = "personal_ot" OrElse tbl = "personal_ot_historico" Then
                                    Dim numOtVal As Integer = Utilitarios.SafeInt(clave, 0)
                                    Using cmdInsBack As New SqlCommand(
                                        "IF NOT EXISTS (SELECT 1 FROM dbo." & tbl & " WHERE num_ot = @ot AND rut = @ori) " &
                                        "INSERT INTO dbo." & tbl & " (num_ot, rut, obs_personal) VALUES (@ot, @ori, @obs);", cnx, tx)
                                        cmdInsBack.Parameters.AddWithValue("@ot", numOtVal)
                                        cmdInsBack.Parameters.AddWithValue("@ori", rOri)
                                        cmdInsBack.Parameters.AddWithValue("@obs", vAnt)
                                        cmdInsBack.ExecuteNonQuery()
                                    End Using
                                ElseIf tbl = "ciclo_mp_personal" Then
                                    Dim p() As String = clave.Split("|"c)
                                    If p.Length = 2 Then
                                        Using cmdInsMp As New SqlCommand(
                                            "IF NOT EXISTS (SELECT 1 FROM dbo.ciclo_mp_personal WHERE idmant = @m AND idciclo = @c AND rut = @ori) " &
                                            "INSERT INTO dbo.ciclo_mp_personal (idmant, idciclo, rut) VALUES (@m, @c, @ori);", cnx, tx)
                                            cmdInsMp.Parameters.AddWithValue("@m", Utilitarios.SafeInt(p(0), 0))
                                            cmdInsMp.Parameters.AddWithValue("@c", Utilitarios.SafeInt(p(1), 0))
                                            cmdInsMp.Parameters.AddWithValue("@ori", rOri)
                                            cmdInsMp.ExecuteNonQuery()
                                        End Using
                                    End If
                                End If

                            Case "REASIGNADO_ALIAS"
                                If tbl.StartsWith("orden_trabajo.", StringComparison.Ordinal) Then
                                    Dim colAl As String = tbl.Substring("orden_trabajo.".Length)
                                    If colAl = "per_solicita" OrElse colAl = "per_recepcion" OrElse colAl = "per_cierre" Then
                                        Using cmdRevAl As New SqlCommand("UPDATE dbo.orden_trabajo SET " & colAl & " = @ant WHERE num_ot = @ot", cnx, tx)
                                            cmdRevAl.Parameters.AddWithValue("@ant", vAnt)
                                            cmdRevAl.Parameters.AddWithValue("@ot", Utilitarios.SafeInt(clave, 0))
                                            cmdRevAl.ExecuteNonQuery()
                                        End Using
                                    End If
                                End If

                            Case "CAMPO_PERSONAL"
                                If tbl.StartsWith("personal.", StringComparison.Ordinal) Then
                                    Dim colNom As String = tbl.Substring("personal.".Length)
                                    Select Case colNom
                                        Case "nombres", "ap_paterno", "ap_materno", "email", "alias", "direccion"
                                            Using cmdF As New SqlCommand("UPDATE dbo.personal SET " & colNom & " = @ant WHERE rut = @prin", cnx, tx)
                                                cmdF.Parameters.AddWithValue("@ant", vAnt)
                                                cmdF.Parameters.AddWithValue("@prin", rDest)
                                                cmdF.ExecuteNonQuery()
                                            End Using
                                    End Select
                                End If
                        End Select
                    Next

                    Using cmdEqOff As New SqlCommand("UPDATE dbo.personal_fusion_equivalencias SET activa = 0 WHERE idlote = @id", cnx, tx)
                        cmdEqOff.Parameters.AddWithValue("@id", idLote)
                        cmdEqOff.ExecuteNonQuery()
                    End Using

                    Using cmdLoteRev As New SqlCommand("UPDATE dbo.personal_fusion_lotes SET estado = 'REVERTIDA', fecha_reversion = GETDATE(), usuario_reversion = @usr WHERE idlote = @id", cnx, tx)
                        cmdLoteRev.Parameters.AddWithValue("@usr", sesion)
                        cmdLoteRev.Parameters.AddWithValue("@id", idLote)
                        cmdLoteRev.ExecuteNonQuery()
                    End Using

                    Using cmdAud As New SqlCommand("ING_OPERACION", cnx, tx)
                        cmdAud.CommandType = CommandType.StoredProcedure
                        cmdAud.Parameters.AddWithValue("@sesion", sesion)
                        cmdAud.Parameters.AddWithValue("@operacion", "REVERTIR_FUSION")
                        cmdAud.Parameters.AddWithValue("@tabla", "personal_fusion_lotes")
                        cmdAud.Parameters.AddWithValue("@reg_afectado", "LOTE#" & idLote.ToString())
                        cmdAud.Parameters.AddWithValue("@nombre_pc", My.Computer.Name)
                        cmdAud.ExecuteNonQuery()
                    End Using

                    tx.Commit()
                    OT.InvalidarCachePersonal()
                    Conexion.InvalidarCacheCatalogos()
                    FrmResumenes.InvalidarCacheJerarquia()

                    RegistroErrores.RegistrarOperacionCritica("Personal", "RevertirFusionPersonal", "Lote #" & idLote.ToString() & " revertido completamente.")
                    Return (True, "Lote #" & idLote.ToString() & " revertido íntegramente. Todos los vínculos y estados originales fueron restaurados.")
                Catch ex As Exception
                    Try
                        tx.Rollback()
                    Catch
                    End Try
                    RegistroErrores.MostrarYRegistrar(ex, "Revertir Fusión de Personal")
                    Return (False, "Error al revertir el lote #" & idLote.ToString() & ": " & ex.Message)
                End Try
            End Using
        End Using
    End Function

    Private Shared Sub InsertarDetalleFusion(ByVal cnx As SqlConnection,
                                             ByVal tx As SqlTransaction,
                                             ByVal idLote As Integer,
                                             ByVal tabla As String,
                                             ByVal clave As String,
                                             ByVal accion As String,
                                             ByVal rutOrigen As String,
                                             ByVal rutDestino As String,
                                             ByVal valAnterior As String,
                                             ByVal valNuevo As String)
        Using cmd As New SqlCommand(
            "INSERT INTO dbo.personal_fusion_detalle (idlote, tabla, clave_registro, accion, rut_origen, rut_destino, valor_anterior, valor_nuevo) " &
            "VALUES (@lote, @tbl, @clave, @acc, @ori, @dest, @vant, @vnvo)", cnx, tx)
            cmd.Parameters.AddWithValue("@lote", idLote)
            cmd.Parameters.AddWithValue("@tbl", tabla)
            cmd.Parameters.AddWithValue("@clave", If(clave, String.Empty))
            cmd.Parameters.AddWithValue("@acc", accion)
            cmd.Parameters.AddWithValue("@ori", If(rutOrigen, String.Empty))
            cmd.Parameters.AddWithValue("@dest", If(rutDestino, String.Empty))
            cmd.Parameters.AddWithValue("@vant", If(valAnterior, String.Empty))
            cmd.Parameters.AddWithValue("@vnvo", If(valNuevo, String.Empty))
            cmd.ExecuteNonQuery()
        End Using
    End Sub
End Class
