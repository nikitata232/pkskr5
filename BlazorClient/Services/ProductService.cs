using BlazorClient.Models;
using System.Net.Http.Json;

namespace BlazorClient.Services;

public class ProductService(HttpClient http)
{
    private const string Endpoint = "api/products";

    public Task<List<Product>?> GetAllAsync() =>
        http.GetFromJsonAsync<List<Product>>(Endpoint);

    public Task<HttpResponseMessage> CreateAsync(Product product) =>
        http.PostAsJsonAsync(Endpoint, product);

    public Task<HttpResponseMessage> UpdateAsync(Product product) =>
        http.PutAsJsonAsync($"{Endpoint}/{product.Id}", product);

    public Task<HttpResponseMessage> DeleteAsync(int id) =>
        http.DeleteAsync($"{Endpoint}/{id}");
}
