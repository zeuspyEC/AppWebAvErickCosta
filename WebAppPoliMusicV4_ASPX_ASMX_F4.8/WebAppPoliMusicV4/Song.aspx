<%@ Page Title="Song" Async="true" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Song.aspx.cs" Inherits="WebAppPoliMusicV4.Song" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <main>
        <div class="encabezado">
            <p class="sobretitulo">Catálogo</p>
            <h1>Canciones</h1>
        </div>

        <section class="tarjeta-pm consumo">
            <h2 class="consumo-titulo">Datos obtenidos de llamada a servicio <span class="servicio rest">REST + XML</span><code>GET /api/Song</code></h2>
            <asp:GridView ID="gridViewSongRestXml" runat="server" CssClass="table tabla-canciones" GridLines="None" />
            <asp:Label ID="lblErrorRest" runat="server" CssClass="alert alert-danger d-block m-3" Visible="false" />
        </section>

        <section class="tarjeta-pm consumo">
            <h2 class="consumo-titulo">Datos obtenidos de llamada a servicio <span class="servicio">SOAP + XML</span><code>Read()</code></h2>
            <asp:GridView ID="gridViewSong" runat="server" CssClass="table tabla-canciones" GridLines="None" />
        </section>

        <section class="tarjeta-pm consumo">
            <h2 class="consumo-titulo">Datos obtenidos de llamada a servicio <span class="servicio">SOAP + XML</span><code>ReadDataSet()</code></h2>
            <asp:GridView ID="gridViewSong1" runat="server" AutoGenerateColumns="False" DataKeyNames="ID_SONG" CssClass="table tabla-canciones" GridLines="None">
                <Columns>
                    <asp:TemplateField HeaderText="Id">
                        <ItemTemplate>
                            <asp:Label ID="lblId" runat="server" Text='<%# Eval("ID_SONG") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Song Name">
                        <ItemTemplate>
                            <asp:Label ID="lblName" runat="server" Text='<%#: Eval("SONG_NAME") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Song File">
                        <ItemTemplate>
                            <audio id="mp3PlayerHtml5" runat="server" controls="controls" preload="metadata"
                                visible='<%# ExisteArchivo(Eval("SONG_PATH")) %>' src='<%# Eval("SONG_PATH") %>'></audio>
                            <asp:Label ID="lblSinArchivo" runat="server" CssClass="sin-archivo" Text="Archivo no disponible en el servidor"
                                Visible='<%# !ExisteArchivo(Eval("SONG_PATH")) %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </section>
    </main>
</asp:Content>
