using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SchoolMvcApp.Models;
using System.Net.Http;
using System.Text;

namespace SchoolMvcApp.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly HttpClient _client;
        private readonly string _apiBaseUrl;

        public DepartmentController(IConfiguration config)
        {
            _client = new HttpClient();
            _apiBaseUrl = config["ApiBaseUrl"];
        }

        // GET: /Department
        public async Task<IActionResult> Index()
        {
            var response = await _client.GetAsync($"{_apiBaseUrl}/departments");
            if (response.IsSuccessStatusCode)
            {
                var jsonString = await response.Content.ReadAsStringAsync();
                var departments = JsonConvert.DeserializeObject<List<Department>>(jsonString);
                return View(departments);
            }
            return View(new List<Department>());
        }

        // GET: /Department/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Department/Create
        [HttpPost]
        public async Task<IActionResult> Create(Department department)
        {
            var json = JsonConvert.SerializeObject(department);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _client.PostAsync($"{_apiBaseUrl}/departments", content);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            return View(department);
        }

        // GET: /Department/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var response = await _client.GetStringAsync($"{_apiBaseUrl}/departments/{id}");
            var department = JsonConvert.DeserializeObject<Department>(response);
            return View(department);
        }

        // POST: /Department/Edit
        [HttpPost]
        public async Task<IActionResult> Edit(Department department)
        {
            var json = JsonConvert.SerializeObject(department);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _client.PutAsync($"{_apiBaseUrl}/departments/{department.Id}", content);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            return View(department);
        }

        // GET: /Department/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _client.GetStringAsync($"{_apiBaseUrl}/departments/{id}");
            var department = JsonConvert.DeserializeObject<Department>(response);
            return View(department);
        }

        // POST: /Department/DeleteConfirmed
        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var response = await _client.DeleteAsync($"{_apiBaseUrl}/departments/{id}");
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            return RedirectToAction("Index");
        }
    }
}
