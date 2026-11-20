using System;
using System.Configuration;
using System.IO;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebAppPoliMusicV2
{
    public partial class Song : Page
    {
        private const int COLUMNA_ACCIONES = 4;
        private readonly string strConnString = ConfigurationManager.ConnectionStrings["BDD_PoliMusicConnectionString"].ConnectionString;
        private Entities.User usuario;

        private bool EsAdmin
        {
            get { return usuario != null && usuario.UserType == Util.Constants.ID_USER_ADMIN; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            usuario = Session[Util.Constants.USER] as Entities.User;
            if (usuario == null)
            {
                // La cookie de formularios puede seguir viva aunque la sesión haya expirado
                FormsAuthentication.SignOut();
                FormsAuthentication.RedirectToLoginPage();
                Response.End();
                return;
            }

            litUsuario.Text = Server.HtmlEncode(usuario.UserName);
            lblRol.Text = EsAdmin ? "Administrador" : "Usuario";
            lblRol.CssClass = "rol rol-" + usuario.UserType;
            imgFoto.ImageUrl = string.IsNullOrEmpty(usuario.Photo) ? "~/UserImages/default.jpg" : usuario.Photo;

            // El CRUD solo existe para el administrador: se oculta y además se valida en el servidor
            pnlAdmin.Visible = EsAdmin;
            gvSongs.Columns[COLUMNA_ACCIONES].Visible = EsAdmin;

            if (!IsPostBack) CargarCanciones();
        }

        private void CargarCanciones()
        {
            gvSongs.DataSource = new BLL.Song(strConnString).Read(txtBuscar.Text);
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

            BLL.Song bll = new BLL.Song(strConnString);
            if (e.CommandName == "Editar")
            {
                Entities.Song song = bll.ReadById(id);
                if (song == null)
                {
                    lblError.Text = "La canción ya no existe.";
                }
                else
                {
                    hfIdSong.Value = song.ID.ToString();
                    txtNombre.Text = song.SongName;
                    litTituloForm.Text = "Editar canción #" + song.ID;
                    btnGuardar.Text = "Guardar cambios";
                    btnCancelar.Visible = true;
                    lblAyudaArchivo.Text = "Archivo actual: " + Server.HtmlEncode(NombreArchivo(song.SongPath)) + ". Suba otro .mp3 solo si desea reemplazarlo.";
                    lblAyudaArchivo.Visible = true;
                }
            }
            else if (e.CommandName == "Eliminar")
            {
                if (bll.Delete(id) > 0) lblExito.Text = "Canción eliminada.";
                LimpiarFormulario();
            }
            CargarCanciones();
        }

        protected void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (!EsAdmin) return;

            BLL.Song bll = new BLL.Song(strConnString);
            Entities.Song song;
            bool esNueva = hfIdSong.Value == string.Empty;
            if (esNueva)
            {
                song = new Entities.Song();
            }
            else
            {
                song = bll.ReadById(Convert.ToInt32(hfIdSong.Value));
                if (song == null)
                {
                    lblError.Text = "La canción ya no existe.";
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
                    lblError.Text = errorArchivo;
                    return;
                }
                song.SongPath = carpeta + archivo;
            }
            else if (esNueva)
            {
                lblError.Text = "Seleccione el archivo .mp3 de la canción.";
                return;
            }

            string error = esNueva ? bll.Save(song) : bll.Update(song);
            if (error != string.Empty)
            {
                lblError.Text = error;
                return;
            }
            lblExito.Text = esNueva ? "Canción agregada correctamente." : "Canción actualizada.";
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

        // ---------- Ayudantes usados desde el GridView ----------

        protected string NombreArchivo(object ruta)
        {
            return Path.GetFileName(Convert.ToString(ruta).Replace('/', '\\'));
        }

        /// <summary>
        /// Devuelve el reproductor HTML5 si el archivo existe en el servidor;
        /// si no, un aviso (el zip del curso trae solo una de las cinco canciones).
        /// </summary>
        protected string Reproductor(object ruta, object id)
        {
            string virtualPath = Convert.ToString(ruta);
            string fisico;
            try
            {
                fisico = Server.MapPath(virtualPath);
            }
            catch (HttpException)
            {
                return "<span class=\"sin-archivo\">Ruta no válida</span>";
            }
            if (!File.Exists(fisico)) return "<span class=\"sin-archivo\">Archivo no disponible</span>";

            return string.Format("<audio controls preload=\"none\" data-id=\"{0}\" src=\"{1}\"></audio>",
                Convert.ToInt32(id), HttpUtility.HtmlAttributeEncode(ResolveUrl(virtualPath)));
        }
    }
}
