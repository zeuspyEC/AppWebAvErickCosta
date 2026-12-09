using System;
using System.Data;
using System.IO;
using System.Web.UI;

namespace WebAppPoliMusicV4
{
    public partial class Song : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindData();
                BindDataSet();
            }
        }

        private void BindData()
        {
            using (var client = new ServiceReferenceSong.WebServiceSongSoapClient())
            {
                ServiceReferenceSong.Song[] songs = client.Read();
                gridViewSong.DataSource = songs;
                gridViewSong.DataBind();
            }
        }

        private void BindDataSet()
        {
            using (var client = new ServiceReferenceSong.WebServiceSongSoapClient())
            {
                DataTable dtSong = client.ReadDataSet().Tables[0];
                gridViewSong1.DataSource = dtSong;
                gridViewSong1.DataBind();
            }
        }

        // Solo se muestra el reproductor si el .mp3 está en la carpeta SongFiles
        protected bool ExisteArchivo(object songPath)
        {
            string ruta = Convert.ToString(songPath);
            return ruta.StartsWith("~/") && File.Exists(Server.MapPath(ruta));
        }
    }
}
