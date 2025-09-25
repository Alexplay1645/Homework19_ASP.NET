using Homework19_ASP.NET.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;

namespace Homework19_ASP.NET.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WeatherController : ControllerBase
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey = "YOUR_API_KEY"; // вставити свій ключ з openweathermap.org

        public WeatherController()
        {
            _httpClient = new HttpClient();
        }

        [HttpGet("{city}")]
        public async Task<IActionResult> GetWeather(string city)
        {
            try
            {
                var url = $"https://api.openweathermap.org/data/2.5/weather?q={city}&appid={_apiKey}&units=metric&lang=uk";
                var response = await _httpClient.GetFromJsonAsync<dynamic>(url);

                if (response == null) return NotFound("Дані не знайдено");

                var result = new WeatherResponse
                {
                    City = response.name,
                    Description = response.weather[0].description,
                    Temperature = response.main.temp
                };

                return Ok(result);
            }
            catch
            {
                return BadRequest("Помилка отримання даних. Перевірте назву міста.");
            }
        }
    }
}
