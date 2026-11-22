<%@ Page Title="Inicio" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="WebAppPoliMusicV3._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <main>
        <section class="portada" aria-labelledby="titulo">
            <div>
                <p class="sobretitulo">PoliMusic V3 · N-Layer</p>
                <h1 id="titulo">Hola, <asp:Literal ID="litNombre" runat="server" /></h1>
                <p class="lead">Tu catálogo de canciones desde <strong>BDD_PoliMusic</strong>, ahora separado en capas de presentación, negocio, acceso a datos y entidades.</p>
                <a runat="server" href="~/Song" class="btn btn-pm btn-lg">Ver canciones</a>
            </div>
            <span class="onda gigante" aria-hidden="true"><i></i><i></i><i></i><i></i><i></i><i></i><i></i></span>
        </section>

        <div class="row g-3 my-4">
            <section class="col-md-4">
                <div class="dato">
                    <span class="dato-valor"><asp:Literal ID="litTotalCanciones" runat="server" /></span>
                    <span class="dato-texto">canciones en el catálogo</span>
                </div>
            </section>
            <section class="col-md-4">
                <div class="dato">
                    <span class="dato-valor"><asp:Literal ID="litTotalPlays" runat="server" /></span>
                    <span class="dato-texto">reproducciones registradas</span>
                </div>
            </section>
            <section class="col-md-4">
                <div class="dato">
                    <span class="dato-valor dato-texto-largo"><asp:Literal ID="litTop" runat="server" /></span>
                    <span class="dato-texto">la más escuchada</span>
                </div>
            </section>
        </div>

        <section class="capas-app" aria-labelledby="tituloCapas">
            <h2 id="tituloCapas">Cómo está construida</h2>
            <ol>
                <li><strong>WebAppPoliMusicV3</strong> Páginas Web Forms con Site.Master. Solo conoce a BLL y a las entidades.</li>
                <li><strong>BLL.PoliMusicV3</strong> Reglas de negocio: validaciones, hash de la contraseña y duplicados.</li>
                <li><strong>DAL.PoliMusicV3</strong> Consultas parametrizadas con SqlClient contra SQL Server.</li>
                <li><strong>EntityLayer.PoliMusicV3</strong> Clases User y Song, constantes y utilidades compartidas.</li>
            </ol>
        </section>
    </main>

</asp:Content>
