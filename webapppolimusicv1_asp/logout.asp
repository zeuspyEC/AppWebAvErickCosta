<%@ Language="VBScript" CodePage=65001 %>
<%
' Limpia las variables de sesión y destruye la sesión antes de volver al login
Session.Contents.RemoveAll
Session.Abandon
Response.Redirect "login.asp"
%>
