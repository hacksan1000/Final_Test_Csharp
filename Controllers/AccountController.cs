using Microsoft.AspNetCore.Mvc;
using System.Net;
using FinalTest.Mvc.Models;
using System.Text;
using System.Text.Json;

namespace FinalTest.Mvc.Controllers;

public class AccountController : Controller
{
    private readonly HttpClient _http;
    
    public AccountController(HttpClient http)
    {
        _http = http;
        _http.BaseAddress=new Uri("http://localhost:5244/");
    }

    public IActionResult Login()
    {
        return View();
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }
    
    [HttpPost]
    public async Task<IActionResult> Register(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var json = JsonSerializer.Serialize(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _http.PostAsync("api/Auth/register", content);

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Registration successful! Please log in.";
                return RedirectToAction("Login");
            }

            if (response.StatusCode == HttpStatusCode.Conflict)
            {
                ViewBag.Error = "A user with this email already exists.";
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                ViewBag.Error = $"Registration failed: {errorContent}";
            }
        }
        catch (Exception ex)
        {
            ViewBag.Error = "An error occurred while processing your request. Please try again later.";
            Console.WriteLine($"Error: {ex}");
        }
        return View(model);
    }
    
    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        var json = JsonSerializer.Serialize(model);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _http.PostAsync("api/Auth/login", content);

        if (!response.IsSuccessStatusCode)
        {
            ViewBag.Error = "Incorrect Credentials";
            return View();
            
        }
        
        var result = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(result);
        var token = doc.RootElement.GetProperty("token").GetString();
        
        //save the token in the session
        HttpContext.Session.SetString("token", token);
        
        return RedirectToAction("Dashboard");
        
    }
    
    public IActionResult Dashboard()
    {
        return View();
    }
}