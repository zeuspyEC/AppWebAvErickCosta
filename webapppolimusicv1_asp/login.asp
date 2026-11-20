<%@ Language="VBScript" CodePage=65001 %>
<!--#include file="conexion.asp"-->
<%
Dim usuario, clave, mensaje
mensaje = ""

If Session("usuario") <> "" Then Response.Redirect "canciones.asp"

If Request.ServerVariables("REQUEST_METHOD") = "POST" Then
    usuario = Trim(Request.Form("usuario"))
    clave = Request.Form("clave")

    If usuario = "" Or clave = "" Then
        mensaje = "Ingrese su usuario y contraseña."
    Else
        Dim cn, cmd, rs
        Set cn = AbrirConexion()
        Set cmd = NuevoComando(cn, "SELECT ID_USER, USERNAME, PASSWORD, USER_TYPE FROM TBL_USER WHERE USERNAME = ?")
        ParamTexto cmd, usuario, 50
        Set rs = cmd.Execute

        ' Se compara la clave en el servidor; el mensaje no dice si falló el usuario o la clave
        If Not rs.EOF Then
            If ClaveCorrecta(rs("PASSWORD") & "", clave) Then
                Session("idUsuario") = CLng(rs("ID_USER"))
                Session("usuario") = rs("USERNAME") & ""
                Session("rol") = CLng(rs("USER_TYPE"))
            End If
        End If
        rs.Close
        cn.Close

        If Session("usuario") <> "" Then
            Response.Redirect "canciones.asp"
        Else
            mensaje = "Usuario o contraseña incorrectos."
        End If
    End If
End If
%>
<!DOCTYPE html>
<html lang="es">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>PoliMusic · Iniciar sesión</title>
    <link rel="stylesheet" href="css/estilos.css">
</head>
<body class="pagina-login">
    <main class="login">
        <section class="login-marca">
            <div class="disco" aria-hidden="true"></div>
            <h1>PoliMusic</h1>
            <p>Tu música de la Poli, en un solo lugar.</p>
        </section>
        <form class="login-form" method="post" action="login.asp" autocomplete="on">
            <h2>Iniciar sesión</h2>
            <label for="usuario">Usuario</label>
            <input type="text" id="usuario" name="usuario" maxlength="50" value="<%= H(usuario) %>" required autofocus>
            <label for="clave">Contraseña</label>
            <input type="password" id="clave" name="clave" maxlength="50" required>
            <% If mensaje <> "" Then %>
            <p class="alerta" role="alert"><%= H(mensaje) %></p>
            <% End If %>
            <button type="submit" class="boton">Entrar</button>
        </form>
    </main>
</body>
</html>
