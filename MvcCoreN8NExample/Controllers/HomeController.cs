using Microsoft.AspNetCore.Mvc;
using MvcCoreN8NExample.Models;
using MvcCoreN8NExample.Services;
using System.Diagnostics;

namespace MvcCoreN8NExample.Controllers
{
    public class HomeController : Controller
    {
        private N8NService service;

        public HomeController(N8NService service)
        {
            this.service = service;
        }

        public async Task<IActionResult> Index()
        {
            List<string> urlList = new List<string>();
            urlList.Add("https://www.worldguessr.com/es");
            urlList.Add("https://github.com/mmtol?tab=repositories");
            urlList.Add("https://chatgpt.com/");
            urlList.Add("https://www.marca.com/");
            ViewData["urls"] = urlList;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(string paginaWeb)
        {
            List<string> urlList = new List<string>();
            urlList.Add("https://www.worldguessr.com/es");
            urlList.Add("https://github.com/mmtol?tab=repositories");
            urlList.Add("https://chatgpt.com/");
            urlList.Add("https://www.marca.com/");
            ViewData["urls"] = urlList;
            Response resp = await service.Execute(paginaWeb);
            return View(resp.Imagenes);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
