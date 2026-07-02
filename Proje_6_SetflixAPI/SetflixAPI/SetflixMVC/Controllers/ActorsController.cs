using Microsoft.AspNetCore.Mvc;
using SetflixMVC.Models;

namespace SetflixMVC.Controllers
{
    public class ActorsController : Controller
    {
        private readonly string _apiUrl = "https://localhost:7138/api/Actors";

        [HttpGet]
        public IActionResult Index()
        {
            HttpClient client = new HttpClient();
            var response = client.GetAsync($"{_apiUrl}/GetActors").Result;
            List<Actor> actors = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Actor>>(response.Content.ReadAsStringAsync().Result);

            return View(actors);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new Actor());
        }

        [HttpPost]
        public IActionResult Create(Actor actor)
        {
            HttpClient client = new HttpClient();
            StringContent content = new StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(actor),
                System.Text.Encoding.UTF8, "application/json");
            var response = client.PostAsync($"{_apiUrl}/AddActors", content).Result;

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            HttpClient client = new HttpClient();
            var response = client.GetAsync($"{_apiUrl}/GetActorsById/{id}").Result;
            var actor = Newtonsoft.Json.JsonConvert.DeserializeObject<Actor>(response.Content.ReadAsStringAsync().Result);

            return View(actor);
        }

        [HttpPost]
        public IActionResult Edit(Actor actor)
        {
            HttpClient client = new HttpClient();
            StringContent content = new StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(actor),
                System.Text.Encoding.UTF8, "application/json");
            var response = client.PutAsync($"{_apiUrl}/UpdateActors/{actor.Id}", content).Result;

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            HttpClient client = new HttpClient();
            var response = client.DeleteAsync($"{_apiUrl}/DeleteActors/{id}").Result;

            return RedirectToAction("Index");
        }
    }
}