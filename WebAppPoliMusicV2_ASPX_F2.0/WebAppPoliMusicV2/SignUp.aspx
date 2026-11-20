<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SignUp.aspx.cs" Inherits="WebAppPoliMusicV2.SignUp" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>PoliMusic V2 · Registro</title>
    <link rel="stylesheet" href="Styles/Site.css" />
</head>
<body class="pagina-login">
    <main class="login">
        <section class="login-marca">
            <div class="disco" aria-hidden="true"></div>
            <h1>PoliMusic</h1>
            <p>Crea tu cuenta para escuchar las canciones.</p>
        </section>
        <form id="formSignUp" runat="server" class="login-form">
            <h2>Registro de usuario</h2>
            <div class="grid-dos">
                <div>
                    <asp:Label ID="lblUserName" runat="server" AssociatedControlID="txtUserName" Text="Usuario *" />
                    <asp:TextBox ID="txtUserName" runat="server" MaxLength="50" />
                </div>
                <div>
                    <asp:Label ID="lblEmail" runat="server" AssociatedControlID="txtEmail" Text="Correo *" />
                    <asp:TextBox ID="txtEmail" runat="server" MaxLength="50" />
                </div>
                <div>
                    <asp:Label ID="lblPassword" runat="server" AssociatedControlID="txtPassword" Text="Contraseña *" />
                    <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" MaxLength="50" />
                </div>
                <div>
                    <asp:Label ID="lblConfirm" runat="server" AssociatedControlID="txtConfirmPassword" Text="Confirmar contraseña *" />
                    <asp:TextBox ID="txtConfirmPassword" runat="server" TextMode="Password" MaxLength="50" />
                </div>
                <div>
                    <asp:Label ID="lblBirth" runat="server" AssociatedControlID="txtBirthDate" Text="Fecha de nacimiento (dd/MM/aaaa)" />
                    <asp:TextBox ID="txtBirthDate" runat="server" MaxLength="10" placeholder="20/05/2003" />
                </div>
                <div>
                    <asp:Label ID="lblPhoto" runat="server" AssociatedControlID="fupPhoto" Text="Foto (JPG o PNG)" />
                    <asp:FileUpload ID="fupPhoto" runat="server" />
                </div>
            </div>
            <asp:Label ID="lblMessage" runat="server" CssClass="alerta" EnableViewState="false" />
            <asp:Button ID="btnSubmit" runat="server" Text="Crear cuenta" CssClass="boton" OnClick="BtnSubmit_Click" />
            <p class="pie-form">¿Ya tienes cuenta?
                <asp:HyperLink ID="lnkLogin" runat="server" NavigateUrl="~/Login.aspx" CssClass="enlace">Inicia sesión</asp:HyperLink>
            </p>
        </form>
    </main>
</body>
</html>
