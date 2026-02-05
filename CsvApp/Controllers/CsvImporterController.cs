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
            _csvService = csvService;       //This is a dependency injection constructor. When the app starts, it will create an instance of CsvService and pass it to this controller, allowing you to use its methods to read CSV files.
        }
        [HttpGet("")]//This attribute means that when someone goes to /CsvImporter, this method will be called.
        [HttpGet("Index")]//This attribute means that when someone goes to /CsvImporter or /CsvImporter/Index, this method will be called.
        public IActionResult Index()
        {
            return View(new List<User>());//When someone goes to /CsvImporter, it will return the Index view and pass it an empty list of User objects. This is just to initialize the view with something to work with.
        }
        [HttpPost("")]//This attribute means that when someone submits a form to /CsvImporter, this method will be called.
        [HttpPost("Index")]//This attribute means that when someone submits a form to /CsvImporter or /CsvImporter/Index, this method will be called.
        public IActionResult Index(IFormFile csvFile)//This method takes an IFormFile parameter, which represents the uploaded CSV file from the form. When the form is submitted, the file will be passed to this method for processing.
        {
            if (csvFile != null && csvFile.Length > 0)//This checks if a file was uploaded and if it has content. If the file is null or empty, it will skip the processing and return the view with an empty list of users.
            {
                using (var stream = csvFile.OpenReadStream())//This opens a stream to read the contents of the uploaded file. The using statement ensures that the stream is properly disposed of after it's done being used.
                {
                    try
                    {
                        var users = _csvService.ReadCsvFile(stream).ToList();//This line Reads the Csv assigns the result to a variable called users. The ReadCsvFile method is called on the _csvService instance, passing in the stream of the uploaded file. The result is then converted to a list using ToList().
                    }
                    catch (ApplicationException ex)//This catch block is designed to handle any ApplicationException that might be thrown during the CSV reading process. If an exception occurs, it will be caught here, and you can handle it as needed (e.g., log the error, display a message to the user, etc.).
                    {
                        ModelState.AddModelError(string.Empty, ex.Message);//This line adds an error message to the model state, which can be displayed in the view. The first parameter is the key for the error (in this case, an empty string means it's a general error not associated with a specific field), and the second parameter is the error message from the exception.
                    }
                    catch (Exception ex)//This catch block is a general catch for any other exceptions that might occur during the CSV reading process. It will catch any exception that is not an ApplicationException and handle it similarly by adding an error message to the model state.
                    {
                        ModelState.AddModelError(string.Empty, $"An unexpected error occurred: {ex.Message}");//This line adds a more general error message to the model state, indicating that an unexpected error occurred, along with the specific message from the exception.
                    }
                }

            }
            else
            {
                ModelState.AddModelError(string.Empty, "Please select a valid CSV file.");//If no file was uploaded or if the file is empty, this line adds an error message to the model state, prompting the user to select a valid CSV file.
            }
        }
    }   

}
