using Microsoft.AspNetCore.Mvc;
using SetflixMVC.Models;

namespace SetflixMVC.Controllers
{
    public class FAQsController : Controller
    {
        private readonly string _apiUrl = "https://localhost:7138/api/FAQs";

        [HttpGet]
        public IActionResult Index()
        {
            HttpClient client = new HttpClient();
            var response = client.GetAsync($"{_apiUrl}/GetFAQs").Result;
            List<FAQ> faqs = Newtonsoft.Json.JsonConvert.DeserializeObject<List<FAQ>>(response.Content.ReadAsStringAsync().Result);

            return View(faqs);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new FAQ());
        }

        [HttpPost]
        public IActionResult Create(FAQ faq)
        {
            HttpClient client = new HttpClient();
            StringContent content = new StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(faq),
                System.Text.Encoding.UTF8, "application/json");
            var response = client.PostAsync($"{_apiUrl}/AddFAQs", content).Result;

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            HttpClient client = new HttpClient();
            var response = client.GetAsync($"{_apiUrl}/GetFAQsById/{id}").Result;
            var faq = Newtonsoft.Json.JsonConvert.DeserializeObject<FAQ>(response.Content.ReadAsStringAsync().Result);

            return View(faq);
        }

        [HttpPost]
        public IActionResult Edit(FAQ faq)
        {
            HttpClient client = new HttpClient();
            StringContent content = new StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(faq),
                System.Text.Encoding.UTF8, "application/json");
            var response = client.PutAsync($"{_apiUrl}/UpdateFAQs/{faq.Id}", content).Result;

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            HttpClient client = new HttpClient();
            var response = client.DeleteAsync($"{_apiUrl}/DeleteFAQs/{id}").Result;

            return RedirectToAction("Index");
        }
    }
}