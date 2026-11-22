<%@ Page Title="Acerca de" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="About.aspx.cs" Inherits="WebAppPoliMusicV3.About" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <main aria-labelledby="title" class="pagina-texto">
        <h2 id="title"><%: Title %></h2>
        <p class="lead">PoliMusic V3 es la tercera versión del reproductor de la materia Aplicaciones Web Avanzadas, ahora con arquitectura N-Layer sobre .NET Framework 4.8.</p>
        <div class="row g-3">
            <div class="col-md-6">
                <div class="tarjeta-pm">
                    <h3>Versiones de PoliMusic</h3>
                    <ul>
                        <li><strong>V1</strong> ASP clásico (VBScript + ADO).</li>
                        <li><strong>V2</strong> ASP.NET Web Forms 2.0 monolítico.</li>
                        <li><strong>V3</strong> ASP.NET Web Forms 4.8 en capas.</li>
                    </ul>
                </div>
            </div>
            <div class="col-md-6">
                <div class="tarjeta-pm">
                    <h3>Funcionalidades de la plantilla</h3>
                    <ul>
                        <li>FriendlyUrls (rutas sin .aspx)</li>
                        <li>Página maestra Site.Master</li>
                        <li>Ajax (ScriptManager), Bootstrap 5, jQuery y Modernizr</li>
                    </ul>
                </div>
            </div>
        </div>
    </main>
</asp:Content>
