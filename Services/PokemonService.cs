using System.Net.Http.Json;
using BlazorPokeApi.Models;

namespace BlazorPokeApi.Services
{
    public class PokemonService
    {
        private readonly HttpClient _http;

        public PokemonService(HttpClient http)
        {
            _http = http;
        }

        public async Task<Pokemon> GetPokemonAsync(string name)
        {
            return await _http.GetFromJsonAsync<Pokemon>($"https://pokeapi.co/api/v2/pokemon/{name.ToLower()}");
        }
    }
}
