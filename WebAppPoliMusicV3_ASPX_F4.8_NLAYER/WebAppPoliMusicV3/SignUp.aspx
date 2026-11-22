<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SignUp.aspx.cs" Inherits="WebAppPoliMusicV3.SignUp" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Registro - PoliMusic V3</title>
    <webopt:bundlereference runat="server" path="~/Content/css" />
    <link href="~/favicon.ico" rel="shortcut icon" type="image/x-icon" />
</head>
<body class="acceso">
    <main class="acceso-tarjeta ancha">
        <section class="acceso-portada">
            <span class="onda grande" aria-hidden="true"><i></i><i></i><i></i><i></i><i></i></span>
            <h1>PoliMusic</h1>
            <p>Crea tu cuenta para escuchar el catálogo.</p>
        </section>
        <form id="formSignUp" runat="server" class="acceso-form">
            <h2>Registro de usuario</h2>
            <div class="row g-3">
                <div class="col-sm-6">
                    <asp:Label ID="lblUserName" runat="server" AssociatedControlID="txtUserName" CssClass="form-label" Text="Usuario *" />
                    <asp:TextBox ID="txtUserName" runat="server" CssClass="form-control" MaxLength="50" placeholder="Nombre.Apellido" />
                </div>
                <div class="col-sm-6">
                    <asp:Label ID="lblEmail" runat="server" AssociatedControlID="txtEmail" CssClass="form-label" Text="Correo *" />
                    <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" MaxLength="50" TextMode="Email" />
                </div>
                <div class="col-sm-6">
                    <asp:Label ID="lblPassword" runat="server" AssociatedControlID="txtPassword" CssClass="form-label" Text="Contraseña * (mínimo 8)" />
                    <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" MaxLength="50" />
                </div>
                <div class="col-sm-6">
                    <asp:Label ID="lblConfirm" runat="server" AssociatedControlID="txtConfirmPassword" CssClass="form-label" Text="Confirmar contraseña *" />
                    <asp:TextBox ID="txtConfirmPassword" runat="server" CssClass="form-control" TextMode="Password" MaxLength="50" />
                </div>
                <div class="col-sm-6">
                    <asp:Label ID="lblBirth" runat="server" AssociatedControlID="txtBirthDate" CssClass="form-label" Text="Fecha de nacimiento" />
                    <asp:TextBox ID="txtBirthDate" runat="server" CssClass="form-control" TextMode="Date" />
                </div>
                <div class="col-sm-6">
                    <asp:Label ID="lblPhoto" runat="server" AssociatedControlID="fupPhoto" CssClass="form-label" Text="Foto (JPG o PNG)" />
                    <asp:FileUpload ID="fupPhoto" runat="server" CssClass="form-control" accept=".jpg,.jpeg,.png" />
                </div>
            </div>
            <asp:Label ID="lblMessage" runat="server" CssClass="alert alert-danger d-block mt-3" EnableViewState="false" Visible="false" />
            <asp:Button ID="btnSubmit" runat="server" Text="Crear cuenta" CssClass="btn btn-pm w-100 mt-3" OnClick="BtnSubmit_Click" />
            <p class="text-center mt-3 mb-0">¿Ya tienes cuenta?
                <asp:HyperLink ID="lnkLogin" runat="server" NavigateUrl="~/Login">Inicia sesión</asp:HyperLink>
            </p>
        </form>
    </main>
</body>
</html>
