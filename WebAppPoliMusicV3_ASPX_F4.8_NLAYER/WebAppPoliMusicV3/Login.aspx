<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="WebAppPoliMusicV3.Login" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Iniciar sesión - PoliMusic V3</title>
    <webopt:bundlereference runat="server" path="~/Content/css" />
    <link href="~/favicon.ico" rel="shortcut icon" type="image/x-icon" />
</head>
<body class="acceso">
    <main class="acceso-tarjeta">
        <section class="acceso-portada">
            <span class="onda grande" aria-hidden="true"><i></i><i></i><i></i><i></i><i></i></span>
            <h1>PoliMusic</h1>
            <p>Versión 3 · ASP.NET Web Forms 4.8</p>
            <ul class="capas" aria-label="Capas de la aplicación">
                <li>Presentación</li>
                <li>BLL</li>
                <li>DAL</li>
                <li>Entidades</li>
            </ul>
        </section>
        <form id="formLogin" runat="server" class="acceso-form">
            <h2>Iniciar sesión</h2>
            <div class="mb-3">
                <asp:Label ID="lblLogin" runat="server" AssociatedControlID="txtLogin" CssClass="form-label" Text="Usuario" />
                <asp:TextBox ID="txtLogin" runat="server" CssClass="form-control" MaxLength="50" placeholder="Nombre.Apellido" />
            </div>
            <div class="mb-3">
                <asp:Label ID="lblPassword" runat="server" AssociatedControlID="txtPassword" CssClass="form-label" Text="Contraseña" />
                <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" MaxLength="50" />
            </div>
            <asp:Label ID="lblMessage" runat="server" CssClass="alert alert-danger d-block" EnableViewState="false" Visible="false" />
            <asp:Button ID="btnLogin" runat="server" Text="Entrar" CssClass="btn btn-pm w-100" OnClick="BtnLogin_Click" />
            <p class="text-center mt-3 mb-0">¿No tienes cuenta?
                <asp:HyperLink ID="lnkSignUp" runat="server" NavigateUrl="~/SignUp">Regístrate</asp:HyperLink>
            </p>
        </form>
    </main>
</body>
</html>
