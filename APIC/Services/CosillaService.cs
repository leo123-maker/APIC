using APIC.Models;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
namespace APIC.Services
{
    public class CosillaService
    {
        private readonly HttpClient client = new HttpClient();
        private const string url = "https://697e266a97386252a26a01ea.mockapi.io/cosilla";

        public async Task<List<Cosilla>> GetTodos()
        {
            var json = await client.GetStringAsync(url);

            var opciones = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var lista = JsonSerializer.Deserialize<List<Cosilla>>(json, opciones);

            return lista ?? new List<Cosilla>();

        }

        public async Task<Cosilla> Insertar(Cosilla item)
        {
            var resp = await client.PostAsJsonAsync(url, item);
            return await resp.Content.ReadFromJsonAsync<Cosilla>();
        }

        public async Task<bool> Actualizar(Cosilla item)
        {
            var resp = await client.PutAsJsonAsync($"{url}/{item.id}", item);
            return resp.IsSuccessStatusCode;
        }

        public async Task<bool> Borrar(string id)
        {
            var resp = await client.DeleteAsync($"{url}/{id}");
            return resp.IsSuccessStatusCode;
        }



    }
}
