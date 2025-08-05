using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SchoolMvcApp.Models;
using System.Net.Http;
using System.Text;

namespace SchoolMvcApp.Controllers
{

    [Authorize(Roles = "Admin")]
    public class StudentsController : Controller
    {
        private readonly HttpClient _client;
        private readonly string _apiBaseUrl;

        public StudentsController(IConfiguration config)
        {
            _client = new HttpClient();
            _apiBaseUrl = config["ApiBaseUrl"];
        }
        public async Task<IActionResult> Index()
        {
            var response = await _client.GetStringAsync($"{_apiBaseUrl}/students");
            var students = JsonConvert.DeserializeObject<List<Student>>(response);
            return View(students);
        }
        public async Task<IActionResult> Create()
        {
            var departments = await GetDepartments();
            ViewBag.Departments = departments;
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Student student)
        {
            var json = JsonConvert.SerializeObject(student);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _client.PostAsync($"{_apiBaseUrl}/students", content);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");

            }
            var departments = await GetDepartments();
            ViewBag.Departments = departments;
            return View(student);
        }
        private async Task<List<Department>> GetDepartments()
        {
            var response = await _client.GetStringAsync($"{_apiBaseUrl}/departments");
            return JsonConvert.DeserializeObject<List<Department>>(response);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var response = await _client.GetStringAsync($"{_apiBaseUrl}/students/{id}");

            var student = JsonConvert.DeserializeObject<Student>(response);
            var departments = await GetDepartments();
            ViewBag.Departments = departments;
            return View(student);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(Student student)
        {
            var Json = JsonConvert.SerializeObject(student);
            var content = new StringContent(Json, Encoding.UTF8, "application/json");
            var response = await _client.PutAsync($"{_apiBaseUrl}/students/{student.Id}", content);


            if (response.IsSuccessStatusCode)
            { 
                return RedirectToAction("Index");
            }
            var departments = await GetDepartments();
            ViewBag.Departents = departments;
            return View(student);

        }


        public async Task<IActionResult> Delete (int id)
        {
            var response = await _client.GetStringAsync($"{_apiBaseUrl}/students/{id}");
            var students = JsonConvert.DeserializeObject<Student>(response);
            return View (students);
        }
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var response = await _client.DeleteAsync($"{_apiBaseUrl}/students/{id}");
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return RedirectToAction("Index");
        }

    } 
}
