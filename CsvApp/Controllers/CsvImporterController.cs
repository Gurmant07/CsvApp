using CsvApp.Models;//so you can use User model within this controller
using CsvApp.Services;//so the controller can talk to CsvService
using Microsoft.AspNetCore.Mvc;

namespace CsvApp.Controllers
{
    [Route("[controller]")]
    public class CsvImporterController : Controller // This class handles HTTP requests it can return veiws,redirects,errors,ect.
    {
        private readonly CsvService _csvService;//a private field that holds your CSV-reading logic
        public CsvImporterController(CsvService csvService)
        {
            _csvService = csvService;
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}
