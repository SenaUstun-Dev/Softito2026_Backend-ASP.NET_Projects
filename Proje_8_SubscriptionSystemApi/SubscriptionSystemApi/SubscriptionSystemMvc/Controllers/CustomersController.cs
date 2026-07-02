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
    public class CustomersController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private const string ApiBase = "http://localhost:5081/api/customers";

        public CustomersController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // GET: /Customers
        public async Task<IActionResult> Index(string? search)
        {
            var client = _httpClientFactory.CreateClient();
            var customers = await client.GetFromJsonAsync<List<Customer>>(ApiBase) ?? new();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.ToLower();
                customers = customers.FindAll(c =>
                    c.FirstName.ToLower().Contains(search) ||
                    c.LastName.ToLower().Contains(search) ||
                    c.Email.ToLower().Contains(search));
            }

            ViewBag.Search = search;
            return View(customers);
        }

        // GET: /Customers/Create
        public IActionResult Create()
        {
            return View(new Customer());
        }

        // POST: /Customers/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Customer customer)
        {
            if (!ModelState.IsValid) return View(customer);

            var client = _httpClientFactory.CreateClient();
            var response = await client.PostAsJsonAsync(ApiBase, customer);

            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index");

            ModelState.AddModelError("", "Müşteri eklenirken bir hata oluştu.");
            return View(customer);
        }

        // GET: /Customers/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var customer = await client.GetFromJsonAsync<Customer>($"{ApiBase}/{id}");
            if (customer == null) return NotFound();
            return View(customer);
        }

        // POST: /Customers/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Customer customer)
        {
            if (!ModelState.IsValid) return View(customer);

            var client = _httpClientFactory.CreateClient();
            var response = await client.PutAsJsonAsync($"{ApiBase}/{id}", customer);

            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index");

            ModelState.AddModelError("", "Müşteri güncellenirken bir hata oluştu.");
            return View(customer);
        }

        // GET: /Customers/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var customer = await client.GetFromJsonAsync<Customer>($"{ApiBase}/{id}");
            if (customer == null) return NotFound();
            return View(customer);
        }

        // POST: /Customers/Delete/5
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
