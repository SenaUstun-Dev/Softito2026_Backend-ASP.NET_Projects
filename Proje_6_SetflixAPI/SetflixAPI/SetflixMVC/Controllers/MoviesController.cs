using Microsoft.AspNetCore.Mvc;
using SetflixMVC.Models;
using Newtonsoft.Json;

namespace SetflixMVC.Controllers
{
    public class MoviesController : Controller
    {
        private readonly string _apiUrl = "https://localhost:7138/api/Movies";

        [HttpGet]
        public IActionResult Index()
        {
  
            HttpClient client = new HttpClient();
            var response = client.GetAsync($"{_apiUrl}/GetMovies").Result;
            List<Movie> movies = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Movie>>(response.Content.ReadAsStringAsync().Result);

            return View(movies);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new Movie());
        }

        [HttpPost]
        public IActionResult Create(Movie movie) 
        {
            HttpClient client = new HttpClient();
            StringContent content = new StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(movie),
                System.Text.Encoding.UTF8, "application/json");
            var response = client.PostAsync($"{_apiUrl}/AddMovies", content).Result;

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            HttpClient client = new HttpClient();
            var response = client.GetAsync($"{_apiUrl}/GetMoviesById/{id}").Result;

            var movie = Newtonsoft.Json.JsonConvert.DeserializeObject<Movie>(response.Content.ReadAsStringAsync().Result);

            return View(movie);
        }

        [HttpPost]
        public IActionResult Edit(Movie movie)
        {
            HttpClient client = new HttpClient();
            StringContent content = new StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(movie),
                System.Text.Encoding.UTF8, "application/json");
            var response = client.PutAsync($"{_apiUrl}/UpdateMovies/{movie.Id}", content).Result;

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            HttpClient client = new HttpClient();
            var response = client.DeleteAsync($"{_apiUrl}/DeleteMovies/{id}").Result;

            return RedirectToAction("Index");
        }

        private class JsonConvert
        {
        }
    }
}