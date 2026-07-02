using Microsoft.AspNetCore.Mvc;
using SetflixMVC.Models;

namespace SetflixMVC.Controllers
{
    public class TVShowsController : Controller
    {
        private readonly string _apiUrl = "https://localhost:7138/api/TVShows";

        [HttpGet]
        public IActionResult Index()
        {
            HttpClient client = new HttpClient();
            var response = client.GetAsync($"{_apiUrl}/GetTVShows").Result;
            List<TVShow> tvShows = Newtonsoft.Json.JsonConvert.DeserializeObject<List<TVShow>>(response.Content.ReadAsStringAsync().Result);

            return View(tvShows);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new TVShow());
        }

        [HttpPost]
        public IActionResult Create(TVShow tvShow)
        {
            HttpClient client = new HttpClient();
            StringContent content = new StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(tvShow),
                System.Text.Encoding.UTF8, "application/json");
            var response = client.PostAsync($"{_apiUrl}/AddTVShows", content).Result;

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            HttpClient client = new HttpClient();
            var response = client.GetAsync($"{_apiUrl}/GetTVShowsById/{id}").Result;
            var tvShow = Newtonsoft.Json.JsonConvert.DeserializeObject<TVShow>(response.Content.ReadAsStringAsync().Result);

            return View(tvShow);
        }

        [HttpPost]
        public IActionResult Edit(TVShow tvShow)
        {
            HttpClient client = new HttpClient();
            StringContent content = new StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(tvShow),
                System.Text.Encoding.UTF8, "application/json");
            var response = client.PutAsync($"{_apiUrl}/UpdateTVShows/{tvShow.Id}", content).Result;

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            HttpClient client = new HttpClient();
            var response = client.DeleteAsync($"{_apiUrl}/DeleteTVShows/{id}").Result;

            return RedirectToAction("Index");
        }
    }
}