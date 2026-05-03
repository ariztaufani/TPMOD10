using Microsoft.AspNetCore.Mvc;
using TP_MODUL10_103022400043.Models;

namespace TP_MOD10_103022400143.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FilmController : ControllerBase
    {
        private static List<Film> films = new List<Film>
        {
            new Film
            {
                id    =  1,
                Judul = "Inception",
                Sutradara = "Christopher Nolan",
                Tahun = "2010",
                Genre = "Sci-Fi",
                Rating = "9.0"
            },
            new Film
            {
                id    = 2,
                Judul = "Interstellar",
                Sutradara = "Christopher Nolan",
                Tahun = "2014",
                Genre = "Sci-Fi",
                Rating = "8.7"
            },
            new Film
            {
                id    = 3,
                Judul = "Parasite",
                Sutradara = "Bong Joon-ho",
                Tahun = "2019",
                Genre = "Thriller",
                Rating = "8.6"
            }
        };

        [HttpGet]
        public ActionResult<List<Film>> GetAllFilm()
        {
            return Ok(films);
        }

        [HttpGet("{index}")]
        public ActionResult<Film> GetFilmByIndex(int index)
        {

            if (index < 0 || index >= films.Count)
            {
                return NotFound("Film tidak ditemukan");
            }

            return Ok(films[index - 1]);
        }

        [HttpPost]
        public ActionResult<Film> AddFilm([FromBody] Film film)
        {
            films.Add(film);
            return Ok(film);
        }

        [HttpDelete("{index}")]
        public ActionResult<string> DeleteFilm(int index)
        {
            if (index < 0 || index >= films.Count)
            {
                return NotFound("Film tidak ditemukan");
            }

            films.RemoveAt(index -1);
            return Ok("Film berhasil dihapus");
        }
    }
}