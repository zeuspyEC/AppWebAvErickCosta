<%@ Page Title="Acerca de" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="About.aspx.cs" Inherits="WebAppPoliMusicV4.About" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <main class="pagina-texto">
        <h2><%: Title %></h2>
        <div class="tarjeta-pm">
            <h3>Versiones de PoliMusic</h3>
            <ul>
                <li><strong>V1</strong> ASP clásico (VBScript + ADO).</li>
                <li><strong>V2</strong> ASP.NET Web Forms 2.0 monolítico.</li>
                <li><strong>V3</strong> ASP.NET Web Forms 4.8 en capas.</li>
                <li><strong>V4</strong> ASP.NET Web Forms 4.8 que consume servicios web.</li>
            </ul>
        </div>
    </main>
</asp:Content>
