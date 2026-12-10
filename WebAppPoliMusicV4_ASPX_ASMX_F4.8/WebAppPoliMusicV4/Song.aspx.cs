using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web.UI;
using System.Xml.Serialization;
using WebAppPoliMusicV4.Models;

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
                RegisterAsyncTask(new PageAsyncTask(LoadSongsRestXml));
            }
        }

        private async Task LoadSongsRestXml()
        {
            string apiSongUrl = ConfigurationManager.AppSettings["ApiSongUrl"];
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/xml"));
                    HttpResponseMessage response = await client.GetAsync(apiSongUrl);
                    response.EnsureSuccessStatusCode();

                    using (Stream xml = await response.Content.ReadAsStreamAsync())
                    {
                        var serializer = new XmlSerializer(typeof(List<SongModel>));
                        gridViewSongRestXml.DataSource = (List<SongModel>)serializer.Deserialize(xml);
                        gridViewSongRestXml.DataBind();
                    }
                }
            }
            catch (HttpRequestException)
            {
                lblErrorRest.Text = "No se pudo consultar la API REST en " + apiSongUrl;
                lblErrorRest.Visible = true;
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
