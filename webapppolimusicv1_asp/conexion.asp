<%
' ---------------------------------------------------------------
'  conexion.asp - conexión a BDD_PoliMusic y utilidades comunes
'  Se incluye en todas las páginas con <!--#include file="conexion.asp"-->
' ---------------------------------------------------------------
Option Explicit
Session.CodePage = 65001
Response.Charset = "utf-8"

' ADODB + proveedor OLE DB. Se usa el login de la aplicación creado por el
' script de base de datos (no el usuario sa).
' SQLOLEDB es el proveedor clásico que pide la guía y viene con Windows.
' Requisito: TCP/IP habilitado en SQL Server (puerto 1433), porque SQLOLEDB
' no usa memoria compartida. Si TCP/IP está apagado, cambiar el proveedor por
' MSOLEDBSQL (su reemplazo actual) y agregar TrustServerCertificate=yes;
Const CADENA_CONEXION = "Provider=SQLOLEDB;Data Source=localhost,1433;Initial Catalog=BDD_PoliMusic;User ID=usr_polimusic;Password=Politecnica1;"

' Constantes de ADO (no vienen definidas en VBScript)
Const adInteger = 3
Const adVarChar = 200
Const adParamInput = 1
Const adCmdText = 1

Const RUTA_CANCIONES = "SongFilesAndImages_resources/SongFiles/"
Const ROL_NORMAL = 0
Const ROL_ADMIN = 1

Function AbrirConexion()
    Dim cn
    Set cn = Server.CreateObject("ADODB.Connection")
    cn.Open CADENA_CONEXION
    Set AbrirConexion = cn
End Function

' Crea un comando parametrizado: los valores nunca se concatenan al SQL,
' así se evita la inyección SQL en el login y en el CRUD.
Function NuevoComando(cn, sql)
    Dim cmd
    Set cmd = Server.CreateObject("ADODB.Command")
    Set cmd.ActiveConnection = cn
    cmd.CommandText = sql
    cmd.CommandType = adCmdText
    Set NuevoComando = cmd
End Function

Sub ParamTexto(cmd, valor, largo)
    cmd.Parameters.Append cmd.CreateParameter(, adVarChar, adParamInput, largo, valor)
End Sub

Sub ParamEntero(cmd, valor)
    cmd.Parameters.Append cmd.CreateParameter(, adInteger, adParamInput, , CLng(valor))
End Sub

' Escapa texto antes de escribirlo en el HTML (evita XSS)
Function H(texto)
    H = Server.HTMLEncode(texto & "")
End Function

' El script guarda rutas al estilo ASP.NET ("~/songFiles/x.mp3"); aquí se
' convierten a la carpeta de recursos de esta aplicación.
Function UrlCancion(ruta)
    Dim archivo
    archivo = Mid(ruta, InStrRev(Replace(ruta, "\", "/"), "/") + 1)
    UrlCancion = RUTA_CANCIONES & Server.URLPathEncode(archivo)
End Function

' Hash SHA1 en hexadecimal (mismo formato que Util.Hash de la versión ASP.NET).
' VBScript no trae SHA1: se usan las clases COM de .NET Framework.
Function Sha1Hex(texto)
    Dim enc, sha, bytes, i, r
    Set enc = Server.CreateObject("System.Text.UTF8Encoding")
    Set sha = Server.CreateObject("System.Security.Cryptography.SHA1Managed")
    bytes = sha.ComputeHash_2(enc.GetBytes_4(texto))
    For i = 1 To LenB(bytes)
        r = r & Right("0" & Hex(AscB(MidB(bytes, i, 1))), 2)
    Next
    Sha1Hex = r
End Function

' La base guarda claves en texto plano (datos iniciales) y en SHA1 (usuarios
' registrados desde la versión ASP.NET); se aceptan ambas.
Function ClaveCorrecta(guardada, ingresada)
    ClaveCorrecta = (guardada = ingresada) Or (UCase(guardada) = Sha1Hex(ingresada))
End Function

Function EsAdmin()
    EsAdmin = (Session("rol") = ROL_ADMIN)
End Function

Sub ExigirSesion()
    If Session("usuario") = "" Then
        Response.Redirect "login.asp"
    End If
End Sub

Sub ExigirAdmin()
    ExigirSesion
    If Not EsAdmin() Then
        Response.Status = "403 Forbidden"
        Response.Write "Acceso denegado: solo el administrador puede modificar canciones."
        Response.End
    End If
End Sub

Function NombreRol(rol)
    If rol = ROL_ADMIN Then NombreRol = "Administrador" Else NombreRol = "Usuario"
End Function
%>
