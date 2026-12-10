<%@ Page Title="Inicio" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="WebAppPoliMusicV4._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <main>
        <section class="portada">
            <div>
                <p class="sobretitulo">PoliMusic V4</p>
                <h1>Canciones servidas por servicios web</h1>
                <p class="lead">Esta aplicación no accede a la base de datos: obtiene el catálogo desde WebServicePoliMusicV4 (SOAP + XML) y WebApiPoliMusicRestXMLV4 (REST + XML).</p>
                <a class="btn btn-pm btn-lg mt-2" runat="server" href="~/Song">Ver canciones</a>
            </div>
            <span class="onda gigante" aria-hidden="true"><i></i><i></i><i></i><i></i><i></i><i></i><i></i></span>
        </section>
    </main>
</asp:Content>
