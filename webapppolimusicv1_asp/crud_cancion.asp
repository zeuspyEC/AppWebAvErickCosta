<%@ Language="VBScript" CodePage=65001 %>
<!--#include file="conexion.asp"-->
<%
' ---------------------------------------------------------------
'  crud_cancion.asp - crear, editar y eliminar canciones (solo admin)
' ---------------------------------------------------------------
ExigirAdmin

Const MAX_BYTES = 15728640          ' 15 MB por archivo de audio
Const EXTENSIONES = "|mp3|wav|ogg|"

Dim accion, id, nombre, archivoActual, errorMsg, cn, cmd, rs, nuevoArchivo
Dim campos, sDatos, esMultipart
errorMsg = ""
Set campos = Server.CreateObject("Scripting.Dictionary")

' ---------- Lectura del formulario multipart (texto + archivo) ----------
' Request.Form no sirve con enctype="multipart/form-data": se lee el cuerpo
' binario y se separa cada parte usando el "boundary" del Content-Type.
Function BytesDeTexto(texto)
    Dim i, r
    For i = 1 To Len(texto)
        r = r & ChrB(Asc(Mid(texto, i, 1)))
    Next
    BytesDeTexto = r
End Function

Function RangoComoTexto(inicio, largo)
    Dim s
    Set s = Server.CreateObject("ADODB.Stream")
    s.Type = 1: s.Open
    sDatos.Position = inicio - 1
    sDatos.CopyTo s, largo
    s.Position = 0: s.Type = 2: s.Charset = "utf-8"
    RangoComoTexto = s.ReadText
    s.Close
End Function

Function ValorCabecera(cabecera, clave)
    Dim p, f
    ValorCabecera = ""
    p = InStr(cabecera, clave & "=""")
    If p = 0 Then Exit Function
    p = p + Len(clave) + 2
    f = InStr(p, cabecera, """")
    ValorCabecera = Mid(cabecera, p, f - p)
End Function

Sub LeerMultipart()
    Dim datos, tipo, bLimite, bFinCabecera, pos, ini, fin, sig, cabecera, nombreCampo, inicioDatos
    datos = Request.BinaryRead(Request.TotalBytes)

    Set sDatos = Server.CreateObject("ADODB.Stream")
    sDatos.Type = 1: sDatos.Open: sDatos.Write datos

    tipo = Request.ServerVariables("CONTENT_TYPE")
    bLimite = BytesDeTexto("--" & Mid(tipo, InStr(tipo, "boundary=") + 9))
    bFinCabecera = BytesDeTexto(vbCrLf & vbCrLf)

    pos = InStrB(1, datos, bLimite)
    Do While pos > 0
        ini = pos + LenB(bLimite) + 2
        fin = InStrB(ini, datos, bFinCabecera)
        If fin = 0 Then Exit Do
        cabecera = RangoComoTexto(ini, fin - ini)
        inicioDatos = fin + 4
        sig = InStrB(inicioDatos, datos, bLimite)
        If sig = 0 Then Exit Do

        nombreCampo = ValorCabecera(cabecera, "name")
        If InStr(cabecera, "filename=""") > 0 Then
            ' Del archivo solo se guarda su nombre, dónde empieza y cuánto mide
            If ValorCabecera(cabecera, "filename") <> "" Then
                campos(nombreCampo) = Array(ValorCabecera(cabecera, "filename"), inicioDatos, sig - 2 - inicioDatos)
            End If
        ElseIf sig - 2 > inicioDatos Then
            campos(nombreCampo) = RangoComoTexto(inicioDatos, sig - 2 - inicioDatos)
        Else
            campos(nombreCampo) = ""
        End If
        pos = sig
    Loop
End Sub

Function Campo(nombreCampo)
    Campo = ""
    If campos.Exists(nombreCampo) Then
        If Not IsArray(campos(nombreCampo)) Then Campo = campos(nombreCampo)
    End If
End Function

' Guarda el audio subido en SongFiles con un nombre seguro y devuelve ese nombre
Function GuardarArchivo(info)
    Dim original, ext, base, limpio, re, destino, n, s, fso
    GuardarArchivo = ""
    original = Mid(info(0), InStrRev(Replace(info(0), "\", "/"), "/") + 1)
    If InStrRev(original, ".") = 0 Then
        errorMsg = "El archivo no tiene extensión."
        Exit Function
    End If
    ext = LCase(Mid(original, InStrRev(original, ".") + 1))
    If InStr(EXTENSIONES, "|" & ext & "|") = 0 Then
        errorMsg = "Solo se permiten archivos .mp3, .wav u .ogg."
    ElseIf info(2) <= 0 Then
        errorMsg = "El archivo está vacío."
    ElseIf info(2) > MAX_BYTES Then
        errorMsg = "El archivo supera los 15 MB."
    End If
    If errorMsg <> "" Then Exit Function

    ' Solo letras, números, guion y guion bajo: un nombre como ..\..\web.config no sale de la carpeta
    Set re = New RegExp
    re.Pattern = "[^A-Za-z0-9_-]+"
    re.Global = True
    base = Left(original, InStrRev(original, ".") - 1)
    limpio = LCase(Left(re.Replace(base, "-"), 60))
    ' Sin guiones sueltos al inicio o al final: "Mi canción (1)" -> "mi-canci-n-1"
    re.Pattern = "^-+|-+$"
    limpio = re.Replace(limpio, "")
    If limpio = "" Then limpio = "cancion"

    Set fso = Server.CreateObject("Scripting.FileSystemObject")
    destino = limpio & "." & ext
    n = 1
    Do While fso.FileExists(Server.MapPath(RUTA_CANCIONES & destino))
        n = n + 1
        destino = limpio & "-" & n & "." & ext
    Loop

    Set s = Server.CreateObject("ADODB.Stream")
    s.Type = 1: s.Open
    sDatos.Position = info(1) - 1
    sDatos.CopyTo s, info(2)
    s.SaveToFile Server.MapPath(RUTA_CANCIONES & destino), 2
    s.Close
    GuardarArchivo = destino
End Function

' ---------- Flujo principal ----------
Set cn = AbrirConexion()
esMultipart = InStr(LCase(Request.ServerVariables("CONTENT_TYPE")), "multipart/form-data") > 0

If Request.ServerVariables("REQUEST_METHOD") = "POST" Then
    If esMultipart Then
        LeerMultipart
        accion = Campo("accion")
        id = Campo("id")
        nombre = Trim(Campo("nombre"))
    Else
        accion = Request.Form("accion")
        id = Request.Form("id")
    End If

    Select Case accion
    Case "eliminar"
        If IsNumeric(id) Then
            ' La canción puede estar en álbumes, playlists o asociada a artistas:
            ' se borran esas relaciones y la canción en una sola transacción.
            cn.BeginTrans
            On Error Resume Next
            Dim tabla
            For Each tabla In Array("TBL_PLAYLIST_SONG", "TBL_TRACKLIST", "TBL_PLAYER", "TBL_SONG")
                Set cmd = NuevoComando(cn, "DELETE FROM " & tabla & " WHERE ID_SONG = ?")
                ParamEntero cmd, id
                cmd.Execute
            Next
            If Err.Number <> 0 Then
                cn.RollbackTrans
                On Error GoTo 0
                cn.Close
                Response.Redirect "canciones.asp"
            End If
            On Error GoTo 0
            cn.CommitTrans
        End If
        cn.Close
        Response.Redirect "canciones.asp?ok=eliminada"

    Case "guardar"
        If nombre = "" Then
            errorMsg = "El nombre de la canción es obligatorio."
        ElseIf Len(nombre) > 50 Then
            errorMsg = "El nombre admite máximo 50 caracteres."
        End If

        nuevoArchivo = ""
        If errorMsg = "" Then
            If campos.Exists("archivo") Then
                nuevoArchivo = GuardarArchivo(campos("archivo"))
            ElseIf Campo("existente") <> "" Then
                ' Archivo ya presente en la carpeta: se valida que exista de verdad
                Dim fsoE
                Set fsoE = Server.CreateObject("Scripting.FileSystemObject")
                If fsoE.FileExists(Server.MapPath(RUTA_CANCIONES & fsoE.GetFileName(Campo("existente")))) Then
                    nuevoArchivo = fsoE.GetFileName(Campo("existente"))
                Else
                    errorMsg = "El archivo seleccionado no existe."
                End If
            End If
        End If

        If errorMsg = "" Then
            If IsNumeric(id) And id <> "" Then
                If nuevoArchivo <> "" Then
                    Set cmd = NuevoComando(cn, "UPDATE TBL_SONG SET SONG_NAME = ?, SONG_PATH = ? WHERE ID_SONG = ?")
                    ParamTexto cmd, nombre, 50
                    ParamTexto cmd, "~/songFiles/" & nuevoArchivo, 255
                Else
                    Set cmd = NuevoComando(cn, "UPDATE TBL_SONG SET SONG_NAME = ? WHERE ID_SONG = ?")
                    ParamTexto cmd, nombre, 50
                End If
                ParamEntero cmd, id
                cmd.Execute
                cn.Close
                Response.Redirect "canciones.asp?ok=editada"
            ElseIf nuevoArchivo = "" Then
                errorMsg = "Suba un archivo de audio o elija uno de la carpeta."
            Else
                Set cmd = NuevoComando(cn, "INSERT INTO TBL_SONG (SONG_NAME, SONG_PATH, PLAYS) VALUES (?, ?, 0)")
                ParamTexto cmd, nombre, 50
                ParamTexto cmd, "~/songFiles/" & nuevoArchivo, 255
                cmd.Execute
                cn.Close
                Response.Redirect "canciones.asp?ok=creada"
            End If
        End If
        If IsNumeric(id) And id <> "" Then accion = "editar" Else accion = "nuevo"
    End Select
Else
    accion = Request.QueryString("accion")
    id = Request.QueryString("id")
    If accion = "editar" Then
        If Not IsNumeric(id) Or id = "" Then Response.Redirect "canciones.asp"
        Set cmd = NuevoComando(cn, "SELECT SONG_NAME, SONG_PATH FROM TBL_SONG WHERE ID_SONG = ?")
        ParamEntero cmd, id
        Set rs = cmd.Execute
        If rs.EOF Then
            cn.Close
            Response.Redirect "canciones.asp"
        End If
        nombre = rs("SONG_NAME") & ""
        archivoActual = Mid(rs("SONG_PATH"), InStrRev(Replace(rs("SONG_PATH"), "\", "/"), "/") + 1)
        rs.Close
    ElseIf accion <> "nuevo" Then
        cn.Close
        Response.Redirect "canciones.asp"
    End If
End If
cn.Close

' Archivos de audio que ya están en la carpeta (para reutilizarlos sin subirlos otra vez)
Dim fso, archivoF, opciones
Set fso = Server.CreateObject("Scripting.FileSystemObject")
For Each archivoF In fso.GetFolder(Server.MapPath(RUTA_CANCIONES)).Files
    If InStr(EXTENSIONES, "|" & LCase(fso.GetExtensionName(archivoF.Name)) & "|") > 0 Then
        opciones = opciones & "<option value=""" & H(archivoF.Name) & """>" & H(archivoF.Name) & "</option>"
    End If
Next
%>
<!DOCTYPE html>
<html lang="es">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>PoliMusic · <% If accion = "editar" Then %>Editar<% Else %>Nueva<% End If %> canción</title>
    <link rel="stylesheet" href="css/estilos.css">
</head>
<body>
    <header class="barra">
        <a class="logo" href="canciones.asp"><span class="disco mini" aria-hidden="true"></span>PoliMusic</a>
        <div class="sesion">
            <span>Bienvenido, <strong><%= H(Session("usuario")) %></strong></span>
            <span class="rol rol-<%= Session("rol") %>"><%= NombreRol(Session("rol")) %></span>
            <a class="boton boton-claro" href="logout.asp">Cerrar sesión</a>
        </div>
    </header>

    <main class="contenido estrecho">
        <a class="volver" href="canciones.asp">&larr; Volver a Song List</a>
        <h1><% If accion = "editar" Then %>Editar canción #<%= H(id) %><% Else %>Nueva canción<% End If %></h1>

        <% If errorMsg <> "" Then %>
        <p class="alerta" role="alert"><%= H(errorMsg) %></p>
        <% End If %>

        <form class="tarjeta formulario" method="post" action="crud_cancion.asp" enctype="multipart/form-data" id="formCancion">
            <input type="hidden" name="accion" value="guardar">
            <input type="hidden" name="id" value="<% If accion = "editar" Then Response.Write H(id) %>">

            <label for="nombre">Nombre de la canción</label>
            <input type="text" id="nombre" name="nombre" maxlength="50" required value="<%= H(nombre) %>">

            <% If accion = "editar" Then %>
            <p class="ayuda">Archivo actual: <strong><%= H(archivoActual) %></strong>. Déjelo vacío para conservarlo.</p>
            <% End If %>

            <label for="archivo">Subir archivo de audio (.mp3, .wav, .ogg · máx. 15 MB)</label>
            <input type="file" id="archivo" name="archivo" accept=".mp3,.wav,.ogg,audio/*">

            <label for="existente">o elegir uno que ya está en la carpeta SongFiles</label>
            <select id="existente" name="existente">
                <option value="">— Ninguno —</option>
                <%= opciones %>
            </select>

            <div class="botones">
                <button type="submit" class="boton">Guardar</button>
                <a class="boton boton-claro-oscuro" href="canciones.asp">Cancelar</a>
            </div>
        </form>
    </main>
    <script src="js/app.js"></script>
</body>
</html>
