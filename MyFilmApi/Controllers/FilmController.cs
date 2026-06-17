using Microsoft.AspNetCore.Mvc;
using MyFilmApi.Models;

namespace MyFilmApi.Controllers
{
    [ApiController]
    [Route("films")]

    //FilmController.cs
    //При написании: ["Route[controller]"]
    //
    //https://localhost:7162/films/1
    //
    public class FilmController : ControllerBase
    {
        List<Film> FilmList = new List<Film>
        {
            new Film
            {
                Id = 1, Title = "Коммерсант",
                Description = "Коммерсант описание",
                Year = 2026,
                Avatar = "images/FilmKommersantAvatar.png"
            },
            new Film {
                Id = 2, Title = "Человек Паук",
                Description = "Человек Паук описание",
                Year = 2025,
                Avatar = "images/SpiderManAvatar.png"
            }
        };
        
        //
        //ТУТ БУДЕТ ТЕЛО API метода.
        //
        [HttpGet]
        public IActionResult GetAllFilms()
        {
            return Ok(FilmList); //За счёт IActionResult интерфейса , данные которые вернутся
            //от запроса , будут автоматически переведены в JSON формат.
        }
        //
        //GET Запрос , принимающий в обработку ID.
        //
        [HttpGet("{id}")]
        public IActionResult GetFilmById(int id)
        {
        var film = FilmList.FirstOrDefault(x => x.Id == id);
        if (film == null)
        {
            return NotFound(); //Error 404; Ошибка поиска \ Получения данных
        }
        return Ok(film);
        }

        //
        //POST Запрос (Добавление нового фильма в список)
        // (На данный момент не будет работать)
        //[HttpPost]
        //public IActionResult AddFilm(Film film)
        //{
        //    FilmList.Add(film);
        //    return CreatedAtAction(nameof(GetFilmById), new { id = film.Id }, film);
        //}
    }
}


