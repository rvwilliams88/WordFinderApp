using Microsoft.AspNetCore.Components;
using WordFinderApp.Models;
using WordFinderApp.Services;
using System.Net.Http.Json;

namespace WordFinderApp.Services
{
    public class DataMuseService(HttpClient _httpClient)
    {
        private readonly HttpClient httpClient = _httpClient;

        public async Task<List<DataMuseResults>> SearchWords(string searchType, string word, int maxResults)
        {
            HttpResponseMessage response;
            List<DataMuseResults>? results;
            if (maxResults > 0)
            {
                response = await httpClient.GetAsync($"https://datamuse-vercel-api.vercel.app/datamuse/{Uri.EscapeDataString(word)}/{searchType}?max={maxResults}");
                response.EnsureSuccessStatusCode();
                results = await response.Content.ReadFromJsonAsync<List<DataMuseResults>>();
                return results ?? [];
            }
            response = await httpClient.GetAsync($"https://datamuse-vercel-api.vercel.app/datamuse/{Uri.EscapeDataString(word)}/{searchType}");
            response.EnsureSuccessStatusCode();
            results = await response.Content.ReadFromJsonAsync<List<DataMuseResults>>();
            return results ?? [];
        }
    }
}
