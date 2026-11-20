<%@ Language="VBScript" CodePage=65001 %>
<%
' Página de inicio: con sesión va a la lista de canciones, sin sesión al login
If Session("usuario") <> "" Then
    Response.Redirect "canciones.asp"
Else
    Response.Redirect "login.asp"
End If
%>
