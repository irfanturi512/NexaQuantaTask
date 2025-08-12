using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ReactCrudDemo.Models;
using ReactCrudDemo.Services;

namespace ReactCrudDemo.Controllers
{
    public class HomeController : Controller
    {

        private ICSVParserService _userService;

        public HomeController(ICSVParserService userService)
        {
            _userService = userService;
        }

        public IActionResult Index()
        {
            try { 
            return View();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpPost]
        [Route("api/Home/uploadcsv")]
        public async Task<IActionResult> UploadCsv(IFormFile csvFile)
        {
            if (csvFile == null || csvFile.Length == 0)
                return BadRequest("No file uploaded.");

            var tempPath = Path.GetTempFileName();
            using (var stream = new FileStream(tempPath, FileMode.Create))
            {
                await csvFile.CopyToAsync(stream);
            }

            List<TblProductCSV> products;
            try
            {
                products = _userService.ParseCsv<TblProductCSV>(tempPath);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error parsing CSV: {ex.Message}");
            }

            System.IO.File.Delete(tempPath);

            return Ok(products); // Or redirect, or return message
        }


        public IActionResult Error()
        {
            ViewData["RequestId"] = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
            return View();
        }
    }
}
