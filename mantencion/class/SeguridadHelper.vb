Imports System.Security.Cryptography
Imports System.Text

''' <summary>
''' Utilidades criptográficas y de validación de identidad para el Sistema de Gestión de Mantención.
''' Implementa hashing de contraseñas con PBKDF2-SHA256 salteado y validación de RUT chileno.
''' </summary>
Public NotInheritable Class SeguridadHelper

    Public Const IteracionesPbkdf2 As Integer = 100000
    Public Const PrefijoPbkdf2 As String = "PBKDF2$"
    Private Const TamanoSaltBytes As Integer = 16
    Private Const TamanoHashBytes As Integer = 32

    Private Sub New()
    End Sub

    ''' <summary>
    ''' Indica si una credencial almacenada ya corresponde a un hash PBKDF2-SHA256 vigente.
    ''' </summary>
    Public Shared Function EsHashSeguro(ByVal claveAlmacenada As String) As Boolean
        If String.IsNullOrWhiteSpace(claveAlmacenada) Then Return False
        Return claveAlmacenada.Trim().StartsWith(PrefijoPbkdf2, StringComparison.Ordinal)
    End Function

    ''' <summary>
    ''' Genera un hash salteado PBKDF2-SHA256 con 100.000 iteraciones.
    ''' Formato: PBKDF2$&lt;iteraciones&gt;$&lt;saltBase64&gt;$&lt;hashBase64&gt;.
    ''' </summary>
    Public Shared Function GenerarHashPBKDF2(ByVal clavePlano As String) As String
        If String.IsNullOrEmpty(clavePlano) Then
            Throw New ArgumentException("La contraseña no puede estar vacía.", NameOf(clavePlano))
        End If

        Dim salt(TamanoSaltBytes - 1) As Byte
        RandomNumberGenerator.Fill(salt)
        Dim claveBytes As Byte() = Encoding.UTF8.GetBytes(clavePlano)
        Dim hashBytes As Byte() = Rfc2898DeriveBytes.Pbkdf2(claveBytes, salt, IteracionesPbkdf2, HashAlgorithmName.SHA256, TamanoHashBytes)

        Return String.Concat(
            PrefijoPbkdf2,
            IteracionesPbkdf2.ToString(Globalization.CultureInfo.InvariantCulture), "$",
            Convert.ToBase64String(salt), "$",
            Convert.ToBase64String(hashBytes))
    End Function

    ''' <summary>
    ''' Verifica en tiempo constante una contraseña ingresada frente a un hash PBKDF2 o una clave heredada en transición.
    ''' </summary>
    Public Shared Function VerificarClave(ByVal claveIngresada As String, ByVal claveAlmacenada As String) As Boolean
        If String.IsNullOrEmpty(claveIngresada) OrElse String.IsNullOrEmpty(claveAlmacenada) Then
            Return False
        End If

        If EsHashSeguro(claveAlmacenada) Then
            Dim partes As String() = claveAlmacenada.Trim().Split("$"c)
            If partes.Length <> 4 Then Return False

            Dim iter As Integer = 0
            If Not Integer.TryParse(partes(1), Globalization.NumberStyles.Integer, Globalization.CultureInfo.InvariantCulture, iter) OrElse iter < 10000 Then
                Return False
            End If

            Try
                Dim salt As Byte() = Convert.FromBase64String(partes(2))
                Dim hashEsperado As Byte() = Convert.FromBase64String(partes(3))
                Dim claveBytes As Byte() = Encoding.UTF8.GetBytes(claveIngresada)
                Dim hashCalculado As Byte() = Rfc2898DeriveBytes.Pbkdf2(claveBytes, salt, iter, HashAlgorithmName.SHA256, hashEsperado.Length)
                Return CryptographicOperations.FixedTimeEquals(hashCalculado, hashEsperado)
            Catch
                Return False
            End Try
        End If

        ' Compatibilidad con credenciales legadas previas a la migración automática en primer login
        Dim ingBytes As Byte() = Encoding.UTF8.GetBytes(claveIngresada)
        Dim almBytes As Byte() = Encoding.UTF8.GetBytes(claveAlmacenada)
        If ingBytes.Length <> almBytes.Length Then Return False
        Return CryptographicOperations.FixedTimeEquals(ingBytes, almBytes)
    End Function

    ''' <summary>
    ''' Normaliza un RUT numérico eliminando espacios, puntos y guion (conservar solo cuerpo numérico).
    ''' </summary>
    Public Shared Function NormalizarCuerpoRut(ByVal rut As String) As String
        If String.IsNullOrWhiteSpace(rut) Then Return String.Empty
        Dim sb As New StringBuilder()
        For Each ch As Char In rut.Trim()
            If Char.IsDigit(ch) Then sb.Append(ch)
        Next
        Return sb.ToString()
    End Function

    ''' <summary>
    ''' Calcula el dígito verificador chileno módulo 11 (0-9 o K). Devuelve cadena vacía si el cuerpo no es numérico.
    ''' </summary>
    Public Shared Function CalcularDigitoVerificador(ByVal rutSinDv As String) As String
        Dim cuerpo As String = NormalizarCuerpoRut(rutSinDv)
        If String.IsNullOrEmpty(cuerpo) Then Return String.Empty

        Dim suma As Integer = 0
        Dim factor As Integer = 2
        For i As Integer = cuerpo.Length - 1 To 0 Step -1
            Dim d As Integer = AscW(cuerpo(i)) - AscW("0"c)
            suma += d * factor
            factor += 1
            If factor > 7 Then factor = 2
        Next

        Dim dvNum As Integer = 11 - (suma Mod 11)
        If dvNum = 11 Then Return "0"
        If dvNum = 10 Then Return "K"
        Return dvNum.ToString(Globalization.CultureInfo.InvariantCulture)
    End Function

    ''' <summary>
    ''' Valida RUT y dígito verificador según módulo 11 chileno.
    ''' </summary>
    Public Shared Function ValidarRutChileno(ByVal rutSinDv As String, ByVal dv As String) As Boolean
        Dim esperado As String = CalcularDigitoVerificador(rutSinDv)
        If String.IsNullOrEmpty(esperado) Then Return False
        Dim dvNorm As String = If(dv, String.Empty).Trim().ToUpperInvariant()
        Return String.Equals(esperado, dvNorm, StringComparison.OrdinalIgnoreCase)
    End Function

    ''' <summary>
    ''' Devuelve texto seguro para logs sin exponer contraseñas, tokens ni cadenas de conexión con secretos.
    ''' </summary>
    Public Shared Function OcultarSecretosTexto(ByVal texto As String) As String
        If String.IsNullOrEmpty(texto) Then Return String.Empty
        Return System.Text.RegularExpressions.Regex.Replace(
            texto,
            "(?i)(Password|Pwd|Clave|Token|Secret)\s*=\s*[^;\r\n]+",
            "$1=***")
    End Function

End Class
