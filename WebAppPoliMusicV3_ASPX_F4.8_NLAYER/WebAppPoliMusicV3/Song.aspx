<%@ Page Title="Canciones" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Song.aspx.cs" Inherits="WebAppPoliMusicV3.Song" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <main class="pagina-canciones">
        <div class="encabezado">
            <div>
                <p class="sobretitulo">Catálogo</p>
                <h1>Canciones</h1>
                <p class="text-muted mb-0">Listado de <strong>TBL_SONG</strong> consultado a través de BLL.PoliMusicV3.</p>
            </div>
            <asp:Panel ID="pnlBuscar" runat="server" CssClass="buscador" DefaultButton="btnBuscar">
                <asp:TextBox ID="txtBuscar" runat="server" CssClass="form-control" MaxLength="50" placeholder="Buscar canción" aria-label="Buscar canción" />
                <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="btn btn-pm" OnClick="BtnBuscar_Click" />
                <asp:Button ID="btnLimpiar" runat="server" Text="Todas" CssClass="btn btn-outline-secondary" OnClick="BtnLimpiar_Click" />
            </asp:Panel>
        </div>

        <asp:Label ID="lblExito" runat="server" CssClass="alert alert-success d-block" EnableViewState="false" Visible="false" />
        <asp:Label ID="lblError" runat="server" CssClass="alert alert-danger d-block" EnableViewState="false" Visible="false" />

        <asp:Panel ID="pnlAdmin" runat="server" CssClass="tarjeta-pm form-cancion" Visible="false">
            <h2 class="h5"><asp:Literal ID="litTituloForm" runat="server" Text="Nueva canción" /></h2>
            <asp:HiddenField ID="hfIdSong" runat="server" />
            <div class="row g-3 align-items-end">
                <div class="col-md-5">
                    <asp:Label ID="lblNombre" runat="server" AssociatedControlID="txtNombre" CssClass="form-label" Text="Nombre de la canción" />
                    <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control" MaxLength="50" />
                </div>
                <div class="col-md-4">
                    <asp:Label ID="lblArchivo" runat="server" AssociatedControlID="fupCancion" CssClass="form-label" Text="Archivo .mp3" />
                    <asp:FileUpload ID="fupCancion" runat="server" CssClass="form-control" accept=".mp3,audio/mpeg" />
                </div>
                <div class="col-md-3 d-flex gap-2">
                    <asp:Button ID="btnGuardar" runat="server" Text="Agregar" CssClass="btn btn-pm flex-fill" OnClick="BtnGuardar_Click" />
                    <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="btn btn-outline-secondary" OnClick="BtnCancelar_Click" Visible="false" />
                </div>
            </div>
            <asp:Label ID="lblAyudaArchivo" runat="server" CssClass="form-text d-block mt-2" Visible="false" />
        </asp:Panel>

        <div class="tarjeta-pm p-0 overflow-hidden">
            <asp:GridView ID="gvSongs" runat="server" AutoGenerateColumns="false" CssClass="table tabla-canciones mb-0" GridLines="None"
                DataKeyNames="ID_SONG" OnRowCommand="GvSongs_RowCommand" EmptyDataText="No se encontraron canciones."
                UseAccessibleHeader="true">
                <EmptyDataRowStyle CssClass="text-center text-muted py-4" />
                <Columns>
                    <asp:TemplateField HeaderText="" ItemStyle-CssClass="col-play" HeaderStyle-CssClass="col-play">
                        <ItemTemplate><%# BotonReproducir(Eval("SONG_PATH"), Eval("ID_SONG"), Eval("SONG_NAME")) %></ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="ID_SONG" HeaderText="#" ItemStyle-CssClass="col-id" HeaderStyle-CssClass="col-id" />
                    <asp:TemplateField HeaderText="Canción">
                        <ItemTemplate>
                            <span class="nombre-cancion"><%# Server.HtmlEncode(Eval("SONG_NAME").ToString()) %></span>
                            <small class="archivo"><%# Server.HtmlEncode(NombreArchivo(Eval("SONG_PATH"))) %></small>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Reproducciones" ItemStyle-CssClass="col-plays" HeaderStyle-CssClass="col-plays">
                        <ItemTemplate>
                            <span class="plays" id="plays-<%# Eval("ID_SONG") %>"><%# Eval("PLAYS") %></span>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Acciones" ItemStyle-CssClass="col-acciones" HeaderStyle-CssClass="col-acciones">
                        <ItemTemplate>
                            <asp:LinkButton ID="btnEditar" runat="server" CommandName="Editar" CommandArgument='<%# Eval("ID_SONG") %>'
                                CssClass="btn btn-sm btn-outline-primary" Text="Editar" />
                            <asp:LinkButton ID="btnEliminar" runat="server" CommandName="Eliminar" CommandArgument='<%# Eval("ID_SONG") %>'
                                CssClass="btn btn-sm btn-outline-danger" Text="Eliminar"
                                OnClientClick="return confirm('¿Eliminar esta canción? También se quitará de álbumes y playlists.');" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </main>

    <%-- Barra fija de reproducción: un solo <audio> para toda la tabla --%>
    <div id="reproductor" class="reproductor" data-play-url="<%: ResolveUrl("~/Play.ashx") %>" hidden>
        <div class="reproductor-info">
            <span class="onda" aria-hidden="true"><i></i><i></i><i></i><i></i></span>
            <div>
                <small>Reproduciendo</small>
                <strong id="reproductor-titulo"></strong>
            </div>
        </div>
        <audio id="reproductor-audio" controls preload="none"></audio>
    </div>
    <script src="<%: ResolveUrl("~/Scripts/reproductor.js") %>"></script>
</asp:Content>
