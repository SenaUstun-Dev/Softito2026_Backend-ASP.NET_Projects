using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using SubscriptionSystemMvc.Models;

namespace SubscriptionSystemMvc.Controllers
{
    [Authorize]
    public class SubscriptionsController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private const string ApiBase = "http://localhost:5081/api/subscriptions";
        private const string CustomerApiBase = "http://localhost:5081/api/customers";

        public SubscriptionsController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // GET: /Subscriptions
        public async Task<IActionResult> Index(string? search)
        {
            var client = _httpClientFactory.CreateClient();
            var subscriptions = await client.GetFromJsonAsync<List<Subscription>>(ApiBase) ?? new();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.ToLower();
                subscriptions = subscriptions.FindAll(s =>
                    s.SubscriptionType.ToLower().Contains(search) ||
                    (s.CustomerFirstName ?? "").ToLower().Contains(search) ||
                    (s.CustomerLastName ?? "").ToLower().Contains(search));
            }

            ViewBag.Search = search;
            return View(subscriptions);
        }

        // GET: /Subscriptions/Create
        public async Task<IActionResult> Create()
        {
            var client = _httpClientFactory.CreateClient();
            ViewBag.Customers = await client.GetFromJsonAsync<List<Customer>>(CustomerApiBase) ?? new();
            return View(new Subscription { StartDate = System.DateTime.Today, EndDate = System.DateTime.Today.AddMonths(1) });
        }

        // POST: /Subscriptions/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Subscription subscription)
        {
            if (!ModelState.IsValid)
            {
                var c = _httpClientFactory.CreateClient();
                ViewBag.Customers = await c.GetFromJsonAsync<List<Customer>>(CustomerApiBase) ?? new();
                return View(subscription);
            }

            var client = _httpClientFactory.CreateClient();
            var response = await client.PostAsJsonAsync(ApiBase, subscription);

            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index");

            ModelState.AddModelError("", "Abonelik eklenirken bir hata oluştu.");
            ViewBag.Customers = await client.GetFromJsonAsync<List<Customer>>(CustomerApiBase) ?? new();
            return View(subscription);
        }

        // GET: /Subscriptions/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var subscription = await client.GetFromJsonAsync<Subscription>($"{ApiBase}/{id}");
            if (subscription == null) return NotFound();
            ViewBag.Customers = await client.GetFromJsonAsync<List<Customer>>(CustomerApiBase) ?? new();
            return View(subscription);
        }

        // POST: /Subscriptions/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Subscription subscription)
        {
            if (!ModelState.IsValid)
            {
                var c = _httpClientFactory.CreateClient();
                ViewBag.Customers = await c.GetFromJsonAsync<List<Customer>>(CustomerApiBase) ?? new();
                return View(subscription);
            }

            var client = _httpClientFactory.CreateClient();
            var response = await client.PutAsJsonAsync($"{ApiBase}/{id}", subscription);

            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index");

            ModelState.AddModelError("", "Abonelik güncellenirken bir hata oluştu.");
            ViewBag.Customers = await client.GetFromJsonAsync<List<Customer>>(CustomerApiBase) ?? new();
            return View(subscription);
        }

        // GET: /Subscriptions/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var subscription = await client.GetFromJsonAsync<Subscription>($"{ApiBase}/{id}");
            if (subscription == null) return NotFound();
            return View(subscription);
        }

        // POST: /Subscriptions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var client = _httpClientFactory.CreateClient();
            await client.DeleteAsync($"{ApiBase}/{id}");
            return RedirectToAction("Index");
        }
    }
}
