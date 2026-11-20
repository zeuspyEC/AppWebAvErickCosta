using System;
using System.Configuration;
using System.IO;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI.WebControls;

namespace WebAppPoliMusicV2
{
    /// <summary>
    /// Guarda en el servidor las fotos de usuario y los archivos de canciones.
    /// Cada método devuelve string.Empty si todo salió bien o el mensaje de error.
    /// </summary>
    public class FileManagement
    {
        private const int MAX_IMAGEN = 10485760; // 10 MB

        public string SaveImageOnServer(FileUpload fileUpload, string strFolder, string newFileName)
        {
            if (!fileUpload.HasFile) return "La imagen es obligatoria.";

            // Se valida la extensión además del ContentType: el ContentType lo envía el navegador
            string ext = Path.GetExtension(fileUpload.FileName).ToLower();
            if (ext != ".jpg" && ext != ".jpeg" && ext != ".png") return "Solo se aceptan imágenes JPG o PNG.";
            if (fileUpload.PostedFile.ContentLength > MAX_IMAGEN) return "La imagen debe pesar menos de 10 MB.";

            return Guardar(fileUpload, strFolder, NombreSeguro(newFileName, fileUpload.FileName) + ext);
        }

        public string SaveDefaultImageOnServer(string strFolder, string newFileName)
        {
            try
            {
                string carpeta = HttpContext.Current.Server.MapPath(strFolder);
                File.Copy(Path.Combine(carpeta, "default.jpg"), Path.Combine(carpeta, NombreSeguro(newFileName, "foto") + ".jpg"), true);
                return string.Empty;
            }
            catch (IOException ex)
            {
                return "No se pudo copiar la imagen por defecto: " + ex.Message;
            }
        }

        /// <summary>
        /// Guarda un .mp3 en la carpeta de canciones. Devuelve el nombre final del archivo en savedFileName.
        /// </summary>
        public string SaveSongOnServer(FileUpload fileUpload, string strFolder, out string savedFileName)
        {
            savedFileName = string.Empty;
            if (!fileUpload.HasFile) return "Seleccione primero un archivo de canción.";
            if (Path.GetExtension(fileUpload.FileName).ToLower() != ".mp3") return "Solo se permiten archivos .mp3.";

            string strMax = ConfigurationManager.AppSettings["maxSongLength"];
            int maxFileSize = string.IsNullOrEmpty(strMax) ? 10485760 : Convert.ToInt32(strMax);
            if (fileUpload.PostedFile.ContentLength > maxFileSize)
            {
                return "El mp3 es demasiado grande. Máximo permitido: " + (maxFileSize / 1048576) + " MB.";
            }

            // Si ya existe un archivo con ese nombre se agrega un número para no sobrescribirlo
            string carpeta = HttpContext.Current.Server.MapPath(strFolder);
            string baseName = NombreSeguro(Path.GetFileNameWithoutExtension(fileUpload.FileName), "cancion");
            string nombre = baseName + ".mp3";
            for (int i = 2; File.Exists(Path.Combine(carpeta, nombre)); i++)
            {
                nombre = baseName + "-" + i + ".mp3";
            }

            string error = Guardar(fileUpload, strFolder, nombre);
            if (error == string.Empty) savedFileName = nombre;
            return error;
        }

        private static string Guardar(FileUpload fileUpload, string strFolder, string fileName)
        {
            try
            {
                string carpeta = HttpContext.Current.Server.MapPath(strFolder);
                if (!Directory.Exists(carpeta)) Directory.CreateDirectory(carpeta);
                // Path.Combine evita el error de concatenar "carpeta" + "archivo" sin separador
                fileUpload.SaveAs(Path.Combine(carpeta, fileName));
                return string.Empty;
            }
            catch (Exception ex)
            {
                return "No se pudo subir el archivo: " + ex.Message;
            }
        }

        /// <summary>
        /// Deja solo letras, números, guion y guion bajo: un nombre como "..\..\Web.config"
        /// no puede salir de la carpeta destino.
        /// </summary>
        private static string NombreSeguro(string nombre, string porDefecto)
        {
            string limpio = Regex.Replace(nombre ?? string.Empty, "[^A-Za-z0-9_-]+", "-").Trim('-').ToLower();
            if (limpio.Length > 60) limpio = limpio.Substring(0, 60);
            return limpio == string.Empty ? porDefecto : limpio;
        }
    }
}
