<%@ Language="VBScript" CodePage=65001 %>
<!--#include file="conexion.asp"-->
<%
ExigirSesion

Dim cn, cmd, rs, fso, carpeta, aviso, archivo
Set cn = AbrirConexion()

' Cualquier usuario con sesión suma una reproducción al iniciar una canción (lo llama js/app.js)
If Request.ServerVariables("REQUEST_METHOD") = "POST" And Request.Form("accion") = "play" Then
    If IsNumeric(Request.Form("id")) Then
        Set cmd = NuevoComando(cn, "UPDATE TBL_SONG SET PLAYS = ISNULL(PLAYS, 0) + 1 WHERE ID_SONG = ?")
        ParamEntero cmd, Request.Form("id")
        cmd.Execute
    End If
    cn.Close
    Response.Status = "204 No Content"
    Response.End
End If

Select Case Request.QueryString("ok")
    Case "creada": aviso = "Canción agregada correctamente."
    Case "editada": aviso = "Canción actualizada."
    Case "eliminada": aviso = "Canción eliminada."
End Select

Set fso = Server.CreateObject("Scripting.FileSystemObject")
carpeta = Server.MapPath(RUTA_CANCIONES)
Set rs = cn.Execute("SELECT ID_SONG, SONG_NAME, SONG_PATH, ISNULL(PLAYS, 0) AS PLAYS FROM TBL_SONG ORDER BY ID_SONG")
%>
<!DOCTYPE html>
<html lang="es">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>PoliMusic · Song List</title>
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

    <main class="contenido">
        <div class="titulo">
            <div>
                <h1>Song List</h1>
                <p>Listado de canciones disponibles en PoliMusic</p>
            </div>
            <% If EsAdmin() Then %>
            <a class="boton" href="crud_cancion.asp?accion=nuevo">+ Nueva canción</a>
            <% End If %>
        </div>

        <% If aviso <> "" Then %>
        <p class="exito" role="status"><%= H(aviso) %></p>
        <% End If %>

        <div class="tabla-contenedor">
        <table class="tabla">
            <thead>
                <tr>
                    <th>ID</th>
                    <th>Canción</th>
                    <th>Reproducciones</th>
                    <th>Reproductor</th>
                    <% If EsAdmin() Then %><th>Acciones</th><% End If %>
                </tr>
            </thead>
            <tbody>
            <% If rs.EOF Then %>
                <tr><td colspan="5" class="vacio">No hay canciones registradas.</td></tr>
            <% End If
               Do While Not rs.EOF
                   archivo = Mid(rs("SONG_PATH"), InStrRev(Replace(rs("SONG_PATH"), "\", "/"), "/") + 1)
            %>
                <tr>
                    <td><%= rs("ID_SONG") %></td>
                    <td class="nombre"><%= H(rs("SONG_NAME")) %><small><%= H(archivo) %></small></td>
                    <td><span class="plays" id="plays-<%= rs("ID_SONG") %>"><%= rs("PLAYS") %></span></td>
                    <td>
                    <% If fso.FileExists(carpeta & "\" & archivo) Then %>
                        <audio controls preload="none" data-id="<%= rs("ID_SONG") %>" src="<%= UrlCancion(rs("SONG_PATH")) %>"></audio>
                    <% Else %>
                        <span class="sin-archivo">Archivo no disponible</span>
                    <% End If %>
                    </td>
                    <% If EsAdmin() Then %>
                    <td class="acciones">
                        <a class="boton boton-chico" href="crud_cancion.asp?accion=editar&amp;id=<%= rs("ID_SONG") %>">Editar</a>
                        <form method="post" action="crud_cancion.asp" class="form-eliminar" data-nombre="<%= H(rs("SONG_NAME")) %>">
                            <input type="hidden" name="accion" value="eliminar">
                            <input type="hidden" name="id" value="<%= rs("ID_SONG") %>">
                            <button type="submit" class="boton boton-chico boton-peligro">Eliminar</button>
                        </form>
                    </td>
                    <% End If %>
                </tr>
            <%
                   rs.MoveNext
               Loop
               rs.Close
               cn.Close
            %>
            </tbody>
        </table>
        </div>
    </main>
    <script src="js/app.js"></script>
</body>
</html>
