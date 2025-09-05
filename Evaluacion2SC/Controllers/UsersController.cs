using Microsoft.AspNetCore.Mvc;
using Evaluacion2SC.Models;
using System.Text.Json;

namespace Evaluacion2SC.Controllers
{
    public class UsersController : Controller
    {
        private readonly HttpClient _httpClient;

        public UsersController()
        {
            _httpClient = new HttpClient();
        }

        // Acción principal que muestra lista de usuarios con paginación
        public async Task<IActionResult> Index(int page = 1)
        {
            try
            {
                // URL de la API con seed fijo para que no varíen los resultados
                string url = $"https://randomuser.me/api/?page={page}&results=10&seed=abc";

                var response = await _httpClient.GetStringAsync(url);

                var users = JsonSerializer.Deserialize<RandomUserResponse>(response, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (users == null || users.Results == null)
                {
                    return View(new List<User>()); // Si no hay datos, devolver lista vacía
                }

                ViewBag.Page = page;
                return View(users.Results);
            }
            catch (Exception ex)
            {
                // En caso de error mostramos la vista vacía con un mensaje
                ViewBag.Error = "Error al obtener los usuarios: " + ex.Message;
                return View(new List<User>());
            }
        }

   
        public async Task<IActionResult> Detail(int id, int page = 1)
        {
            try
            {
            
                string url = $"https://randomuser.me/api/?page={page}&results=10&seed=abc";

                var response = await _httpClient.GetStringAsync(url);

                var users = JsonSerializer.Deserialize<RandomUserResponse>(response, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (users == null || users.Results == null || id < 0 || id >= users.Results.Count)
                {
                    return RedirectToAction("Index");
                }

                var user = users.Results[id];
                ViewBag.Page = page;
                return View(user);
            }
            catch (Exception)
            {
                return RedirectToAction("Index");
            }
        }
    }
}
