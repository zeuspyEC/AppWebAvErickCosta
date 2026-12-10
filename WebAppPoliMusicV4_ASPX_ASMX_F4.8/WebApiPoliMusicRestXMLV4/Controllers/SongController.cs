using System.Collections.Generic;
using System.Net;
using System.Web.Http;
using System.Web.Http.Description;
using WebApiPoliMusicRestXMLV4.Models;
using WebApiPoliMusicRestXMLV4.Repositories;

namespace WebApiPoliMusicRestXMLV4.Controllers
{
    /// <summary>Operaciones CRUD sobre las canciones de PoliMusic.</summary>
    public class SongController : ApiController
    {
        private readonly SongRepository songRepository = new SongRepository();

        // GET api/Song
        /// <summary>Devuelve todas las canciones del catálogo.</summary>
        public List<Song> Get()
        {
            return songRepository.GetSongs();
        }

        // GET api/Song/{id}
        /// <summary>Devuelve la canción con el identificador indicado; 404 si no existe.</summary>
        /// <param name="id">Identificador de la canción (ID_SONG).</param>
        [ResponseType(typeof(Song))]
        public IHttpActionResult Get(int id)
        {
            Song song = songRepository.GetSongById(id);
            if (song == null)
            {
                return NotFound();
            }

            return Ok(song);
        }

        // POST api/Song
        /// <summary>Crea una canción y devuelve 201 con la ruta del nuevo recurso.</summary>
        /// <param name="song">Canción por crear; el Id lo asigna la base de datos.</param>
        [ResponseType(typeof(Song))]
        public IHttpActionResult Post([FromBody] Song song)
        {
            if (song == null)
            {
                return BadRequest("El cuerpo debe contener una canción válida en XML o JSON.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            song.Id = songRepository.AddSong(song);
            return CreatedAtRoute("DefaultApi", new { id = song.Id }, song);
        }

        // PUT api/Song/{id}
        /// <summary>Actualiza una canción; 204 si se modificó y 404 si no existe.</summary>
        /// <param name="id">Identificador de la canción (ID_SONG).</param>
        /// <param name="song">Datos nuevos; su Id debe coincidir con el de la URL.</param>
        [ResponseType(typeof(void))]
        public IHttpActionResult Put(int id, [FromBody] Song song)
        {
            if (song == null)
            {
                return BadRequest("El cuerpo debe contener una canción válida en XML o JSON.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != song.Id)
            {
                return BadRequest("El id de la URL no coincide con el de la canción.");
            }

            if (songRepository.UpdateSong(song) == 0)
            {
                return NotFound();
            }

            return StatusCode(HttpStatusCode.NoContent);
        }

        // DELETE api/Song/{id}
        /// <summary>Elimina una canción; 200 si se eliminó y 404 si no existe.</summary>
        /// <param name="id">Identificador de la canción (ID_SONG).</param>
        [ResponseType(typeof(void))]
        public IHttpActionResult Delete(int id)
        {
            if (songRepository.DeleteSong(id) == 0)
            {
                return NotFound();
            }

            return Ok();
        }
    }
}
