using Microsoft.AspNetCore.Mvc;
using aspClientApp.Models;
using System.Text.Json;

namespace aspClientApp.Controllers;

public class HomeController : Controller
{
    public async Task<IActionResult> Index()
    {
        var products=new List<ProductDTO>();
        using(var httpClient=new HttpClient())
        {
            using(var response=await httpClient.GetAsync("http://localhost:5285/api/Products"))
            {
                string apiResponse=await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };
                products = JsonSerializer.Deserialize<List<ProductDTO>>(apiResponse, options) ?? new List<ProductDTO>();
               
            }
        }
         return View(products);
        
    }

    
    
}
