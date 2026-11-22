using System;
using System.Configuration;
using System.IO;
using System.Web;
using System.Web.UI.WebControls;

namespace WebAppPoliMusicV3
{
    public partial class Song : PaginaProtegida
    {
        private const int COLUMNA_ACCIONES = 4;
        private readonly string strConnString = ConfigurationManager.ConnectionStrings["BDD_PoliMusicConnectionString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            // El CRUD solo existe para el administrador: se oculta y además se valida en cada evento
            pnlAdmin.Visible = EsAdmin;
            gvSongs.Columns[COLUMNA_ACCIONES].Visible = EsAdmin;

            if (!IsPostBack) CargarCanciones();
        }

        protected override void OnPreRender(EventArgs e)
        {
            base.OnPreRender(e);
            // <thead> real para que Bootstrap y los lectores de pantalla traten bien la cabecera
            if (gvSongs.HeaderRow != null) gvSongs.HeaderRow.TableSection = TableRowSection.TableHeader;
        }

        private void CargarCanciones()
        {
            gvSongs.DataSource = new BLL.PoliMusicV3.Song(strConnString).Read(txtBuscar.Text);
            gvSongs.DataBind();
        }

        protected void BtnBuscar_Click(object sender, EventArgs e)
        {
            CargarCanciones();
        }

        protected void BtnLimpiar_Click(object sender, EventArgs e)
        {
            txtBuscar.Text = string.Empty;
            CargarCanciones();
        }

        protected void GvSongs_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!EsAdmin) return;
            int id;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id)) return;

            BLL.PoliMusicV3.Song bll = new BLL.PoliMusicV3.Song(strConnString);
            if (e.CommandName == "Editar")
            {
                EntityLayer.PoliMusicV3.Song song = bll.ReadById(id);
                if (song == null)
                {
                    MostrarError("La canción ya no existe.");
                }
                else
                {
                    hfIdSong.Value = song.ID.ToString();
                    txtNombre.Text = song.SongName;
                    litTituloForm.Text = "Editar canción #" + song.ID;
                    btnGuardar.Text = "Guardar";
                    btnCancelar.Visible = true;
                    lblAyudaArchivo.Text = "Archivo actual: " + Server.HtmlEncode(NombreArchivo(song.SongPath)) + ". Suba otro .mp3 solo si desea reemplazarlo.";
                    lblAyudaArchivo.Visible = true;
                }
            }
            else if (e.CommandName == "Eliminar")
            {
                if (bll.Delete(id) > 0) MostrarExito("Canción eliminada.");
                LimpiarFormulario();
            }
            CargarCanciones();
        }

        protected void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (!EsAdmin) return;

            BLL.PoliMusicV3.Song bll = new BLL.PoliMusicV3.Song(strConnString);
            EntityLayer.PoliMusicV3.Song song;
            bool esNueva = hfIdSong.Value == string.Empty;
            if (esNueva)
            {
                song = new EntityLayer.PoliMusicV3.Song();
            }
            else
            {
                song = bll.ReadById(Convert.ToInt32(hfIdSong.Value));
                if (song == null)
                {
                    MostrarError("La canción ya no existe.");
                    LimpiarFormulario();
                    CargarCanciones();
                    return;
                }
            }
            song.SongName = txtNombre.Text;

            // Archivo: obligatorio al crear, opcional al editar
            if (fupCancion.HasFile)
            {
                string carpeta = ConfigurationManager.AppSettings["songFolderPath"];
                string archivo;
                string errorArchivo = new FileManagement().SaveSongOnServer(fupCancion, carpeta, out archivo);
                if (errorArchivo != string.Empty)
                {
                    MostrarError(errorArchivo);
                    return;
                }
                song.SongPath = carpeta + archivo;
            }
            else if (esNueva)
            {
                MostrarError("Seleccione el archivo .mp3 de la canción.");
                return;
            }

            string error = esNueva ? bll.Save(song) : bll.Update(song);
            if (error != string.Empty)
            {
                MostrarError(error);
                return;
            }
            MostrarExito(esNueva ? "Canción agregada correctamente." : "Canción actualizada.");
            LimpiarFormulario();
            CargarCanciones();
        }

        protected void BtnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            CargarCanciones();
        }

        private void LimpiarFormulario()
        {
            hfIdSong.Value = string.Empty;
            txtNombre.Text = string.Empty;
            litTituloForm.Text = "Nueva canción";
            btnGuardar.Text = "Agregar";
            btnCancelar.Visible = false;
            lblAyudaArchivo.Visible = false;
        }

        private void MostrarExito(string texto)
        {
            lblExito.Text = Server.HtmlEncode(texto);
            lblExito.Visible = true;
        }

        private void MostrarError(string texto)
        {
            lblError.Text = Server.HtmlEncode(texto);
            lblError.Visible = true;
        }

        // ---------- Ayudantes usados desde el GridView ----------

        protected string NombreArchivo(object ruta)
        {
            return Path.GetFileName(Convert.ToString(ruta).Replace('/', '\\'));
        }

        /// <summary>
        /// Botón que envía la canción a la barra de reproducción. Si el archivo no está en el
        /// servidor se muestra un aviso (el material del curso trae solo una de las canciones).
        /// </summary>
        protected string BotonReproducir(object ruta, object id, object nombre)
        {
            string virtualPath = Convert.ToString(ruta);
            string fisico;
            try
            {
                fisico = Server.MapPath(virtualPath);
            }
            catch (HttpException)
            {
                return "<span class=\"sin-archivo\" title=\"Ruta no válida\">No disponible</span>";
            }
            if (!File.Exists(fisico))
            {
                return "<span class=\"sin-archivo\" title=\"El archivo no está en el servidor\">No disponible</span>";
            }

            string titulo = Convert.ToString(nombre);
            return string.Format(
                "<button type=\"button\" class=\"btn-play\" data-id=\"{0}\" data-src=\"{1}\" data-nombre=\"{2}\" aria-label=\"Reproducir {2}\"></button>",
                Convert.ToInt32(id),
                HttpUtility.HtmlAttributeEncode(ResolveUrl(virtualPath)),
                HttpUtility.HtmlAttributeEncode(titulo));
        }
    }
}
