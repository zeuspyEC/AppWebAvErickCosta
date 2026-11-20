<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Song.aspx.cs" Inherits="WebAppPoliMusicV2.Song" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>PoliMusic V2 · Song List</title>
    <link rel="stylesheet" href="Styles/Site.css" />
</head>
<body>
    <form id="formSong" runat="server">
        <header class="barra">
            <a class="logo" href="Song.aspx"><span class="disco mini" aria-hidden="true"></span>PoliMusic</a>
            <div class="sesion">
                <asp:Image ID="imgFoto" runat="server" CssClass="avatar" AlternateText="" />
                <span>Bienvenido, <strong><asp:Literal ID="litUsuario" runat="server" /></strong></span>
                <asp:Label ID="lblRol" runat="server" CssClass="rol" />
                <asp:HyperLink ID="lnkLogout" runat="server" NavigateUrl="~/Logout.aspx" CssClass="boton boton-claro">Cerrar sesión</asp:HyperLink>
            </div>
        </header>

        <main class="contenido">
            <div class="titulo">
                <div>
                    <h1>Song List</h1>
                    <p>Listado de canciones de BDD_PoliMusic</p>
                </div>
            </div>

            <asp:Label ID="lblExito" runat="server" CssClass="exito" EnableViewState="false" />
            <asp:Label ID="lblError" runat="server" CssClass="alerta" EnableViewState="false" />

            <asp:Panel ID="pnlAdmin" runat="server" CssClass="tarjeta panel" Visible="false">
                <h2><asp:Literal ID="litTituloForm" runat="server" Text="Nueva canción" /></h2>
                <asp:HiddenField ID="hfIdSong" runat="server" />
                <div class="fila-form">
                    <div>
                        <asp:Label ID="lblNombre" runat="server" AssociatedControlID="txtNombre" Text="Nombre de la canción" />
                        <asp:TextBox ID="txtNombre" runat="server" MaxLength="50" />
                    </div>
                    <div>
                        <asp:Label ID="lblArchivo" runat="server" AssociatedControlID="fupCancion" Text="Archivo .mp3" />
                        <asp:FileUpload ID="fupCancion" runat="server" accept=".mp3,audio/mpeg" />
                    </div>
                    <div class="botones">
                        <asp:Button ID="btnGuardar" runat="server" Text="Agregar" CssClass="boton" OnClick="BtnGuardar_Click" />
                        <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="boton boton-claro-oscuro" OnClick="BtnCancelar_Click" Visible="false" />
                    </div>
                </div>
                <asp:Label ID="lblAyudaArchivo" runat="server" CssClass="ayuda" Visible="false" />
            </asp:Panel>

            <asp:Panel ID="pnlBuscar" runat="server" CssClass="herramientas" DefaultButton="btnBuscar">
                <asp:TextBox ID="txtBuscar" runat="server" MaxLength="50" placeholder="Buscar por nombre de canción" />
                <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="boton" OnClick="BtnBuscar_Click" />
                <asp:Button ID="btnLimpiar" runat="server" Text="Ver todas" CssClass="boton boton-claro-oscuro" OnClick="BtnLimpiar_Click" />
            </asp:Panel>

            <div class="tabla-contenedor">
                <asp:GridView ID="gvSongs" runat="server" AutoGenerateColumns="false" CssClass="tabla" GridLines="None"
                    DataKeyNames="ID_SONG" OnRowCommand="GvSongs_RowCommand" EmptyDataText="No se encontraron canciones.">
                    <EmptyDataRowStyle CssClass="vacio" />
                    <Columns>
                        <asp:BoundField DataField="ID_SONG" HeaderText="ID" />
                        <asp:TemplateField HeaderText="Canción">
                            <ItemTemplate>
                                <span class="nombre"><%# Server.HtmlEncode(Eval("SONG_NAME").ToString()) %></span>
                                <small class="nombre-archivo"><%# Server.HtmlEncode(NombreArchivo(Eval("SONG_PATH"))) %></small>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Reproducciones">
                            <ItemTemplate>
                                <span class="plays" id="plays-<%# Eval("ID_SONG") %>"><%# Eval("PLAYS") %></span>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Reproductor">
                            <ItemTemplate><%# Reproductor(Eval("SONG_PATH"), Eval("ID_SONG")) %></ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Acciones" ItemStyle-CssClass="acciones">
                            <ItemTemplate>
                                <asp:LinkButton ID="btnEditar" runat="server" CommandName="Editar" CommandArgument='<%# Eval("ID_SONG") %>'
                                    CssClass="boton boton-chico" Text="Editar" />
                                <asp:LinkButton ID="btnEliminar" runat="server" CommandName="Eliminar" CommandArgument='<%# Eval("ID_SONG") %>'
                                    CssClass="boton boton-chico boton-peligro" Text="Eliminar"
                                    OnClientClick="return confirm('¿Eliminar esta canción? También se quitará de álbumes y playlists.');" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </main>
    </form>
    <script src="Scripts/song.js"></script>
</body>
</html>
