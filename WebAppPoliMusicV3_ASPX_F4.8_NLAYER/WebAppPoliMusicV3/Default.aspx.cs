using System;
using System.Configuration;
using System.Data;

namespace WebAppPoliMusicV3
{
    public partial class _Default : PaginaProtegida
    {
        private readonly string strConnString = ConfigurationManager.ConnectionStrings["BDD_PoliMusicConnectionString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            litNombre.Text = Server.HtmlEncode(Usuario.UserName);

            // Resumen del catálogo calculado con los datos que entrega la capa de negocio
            DataTable canciones = new BLL.PoliMusicV3.Song(strConnString).Read(null);
            int totalPlays = 0;
            DataRow top = null;
            foreach (DataRow fila in canciones.Rows)
            {
                int plays = Convert.ToInt32(fila["PLAYS"]);
                totalPlays += plays;
                if (top == null || plays > Convert.ToInt32(top["PLAYS"])) top = fila;
            }

            litTotalCanciones.Text = canciones.Rows.Count.ToString();
            litTotalPlays.Text = totalPlays.ToString();
            litTop.Text = top == null ? "—" : Server.HtmlEncode(top["SONG_NAME"].ToString());
        }
    }
}
