<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="WebAppPoliMusicV2.Login" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>PoliMusic V2 · Iniciar sesión</title>
    <link rel="stylesheet" href="Styles/Site.css" />
</head>
<body class="pagina-login">
    <main class="login">
        <section class="login-marca">
            <div class="disco" aria-hidden="true"></div>
            <h1>PoliMusic</h1>
            <p>Versión 2 · ASP.NET Web Forms 2.0</p>
        </section>
        <form id="formLogin" runat="server" class="login-form">
            <h2>Iniciar sesión</h2>
            <asp:Label ID="lblLogin" runat="server" AssociatedControlID="txtLogin" Text="Usuario" />
            <asp:TextBox ID="txtLogin" runat="server" MaxLength="50" placeholder="Nombre.Apellido" />
            <asp:Label ID="lblPassword" runat="server" AssociatedControlID="txtPassword" Text="Contraseña" />
            <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" MaxLength="50" />
            <asp:Label ID="lblMessage" runat="server" CssClass="alerta" EnableViewState="false" />
            <asp:Button ID="btnLogin" runat="server" Text="Entrar" CssClass="boton" OnClick="BtnLogin_Click" />
            <p class="pie-form">¿No tienes cuenta?
                <asp:HyperLink ID="lnkSignUp" runat="server" NavigateUrl="~/SignUp.aspx" CssClass="enlace">Regístrate</asp:HyperLink>
            </p>
        </form>
    </main>
</body>
</html>
