using Microsoft.AspNetCore.Mvc;
using ProductsApi.Models;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using System;   // for Console.WriteLine

namespace ProductsApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly HttpClient _httpClient;

        public ProductsController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("Supabase");
        }

        // GET /Products/raw
        [HttpGet("raw")]
        public async Task<IActionResult> GetProductsRaw()
        {
            var response = await _httpClient.GetAsync("rest/v1/products");
            var body = await response.Content.ReadAsStringAsync();

            Console.WriteLine("Supabase raw response:");
            Console.WriteLine(body);

            return Content(body, "application/json");
        }

        // GET /Products
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
        {
            var products = await _httpClient.GetFromJsonAsync<Product[]>("rest/v1/products");

            if (products != null)
            {
                Console.WriteLine("Deserialized products:");
                foreach (var p in products)
                {
                    Console.WriteLine($"Id={p.Id}, Name={p.Name}, Description={p.Description}, Price={p.Price}, CreatedAt={p.CreatedAt}");
                }
            }
            else
            {
                Console.WriteLine("No products deserialized (null).");
            }

            return Ok(products);
        }

        // POST /Products
        [HttpPost]
        public async Task<ActionResult<Product>> CreateProduct([FromBody] Product newProduct)
        {
            var response = await _httpClient.PostAsJsonAsync("rest/v1/products", newProduct);

            if (!response.IsSuccessStatusCode)
            {
                return StatusCode((int)response.StatusCode, await response.Content.ReadAsStringAsync());
            }

            var created = await response.Content.ReadFromJsonAsync<Product>();
            return CreatedAtAction(nameof(GetProducts), new { id = created?.Id }, created);
        }

        // PATCH /Products/{id}
        [HttpPatch("{id}")]
        public async Task<ActionResult<Product>> UpdateProduct(int id, [FromBody] Product updatedProduct)
        {
            var response = await _httpClient.PatchAsJsonAsync($"rest/v1/products?id=eq.{id}", updatedProduct);

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                return NotFound();

            response.EnsureSuccessStatusCode();
            var product = await response.Content.ReadFromJsonAsync<Product>();
            return Ok(product);
        }

        // DELETE /Products/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var response = await _httpClient.DeleteAsync($"rest/v1/products?id=eq.{id}");

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                return NotFound();

            response.EnsureSuccessStatusCode();
            return NoContent(); // 204
        }
    }
}
