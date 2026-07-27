using Microsoft.AspNetCore.Mvc;
using MvcApp.Models;

namespace MvcApp.Controllers;

public class HomeController : Controller
{
    // GET: /Home/Index
    public IActionResult Index()
    {
        return View();
    }

    // GET: /Home/About
    public IActionResult About()
    {
        // Создаем модель с данными о пользователе
        var model = new AboutMe
        {
            FullName = "Иванов Иван Иванович",
            Age = 25,
            City = "Москва",
            Profession = "Разработчик .NET",
            Email = "ivan.ivanov@example.com",
            AboutText = "Я занимаюсь разработкой веб-приложений на C# и ASP.NET Core. Люблю изучать новые технологии и делиться опытом."
        };

        // Передаем модель во внешнее представление
        return View(model);
    }
}
