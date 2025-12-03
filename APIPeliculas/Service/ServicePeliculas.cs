using APIPeliculas.Models;
using System.Net.Http.Json;

namespace APIPeliculas.Service
{
    public class ServicePeliculas
    {
        private readonly HttpClient _httpClient;

        public ServicePeliculas(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri("https://ghibliapi.vercel.app/");
        }

        public async Task<List<PeliculasModels>> GetAllAsync()
        {
            try
            {
                var peliculas = await _httpClient.GetFromJsonAsync<List<PeliculasModels>>("films");
                return peliculas ?? new List<PeliculasModels>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching films: {ex.Message}");
                return new List<PeliculasModels>();
            }
        }

        public async Task<PeliculasModels?> GetByIdAsync(string id)
        {
            try
            {
                var pelicula = await _httpClient.GetFromJsonAsync<PeliculasModels>($"films/{id}");
                return pelicula;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching film by ID: {ex.Message}");
                return null;
            }
        }
    }
}
