using CsvHelper;
using CsvHelper.TypeConversion;
using CsvApp.Models;
using System.Globalization;
namespace CsvApp.Services
{
    public class CsvService //this class has one job, Read a CSV file and return date
    {
        public IEnumerable<User> ReadCsvFile(Stream fileStream)// this method means,"give me a csv file stream, ill give you users

        {
            try
            {
                using (var reader = new StreamReader(fileStream))//StreamReader reads the raw file line-by-line
                using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))//CsvReader Parses CSV structure(columns,rows,commas)
                //The reason we use "Using" is because it Closes the file when done
                {
                    var records = csv.GetRecords<User>();//This line means Each Csv row is 1 user, Column names must match user properties
                    return records.ToList();//ToList forces immediate reading and prevents runtime error
                }
            }
            catch (HeaderValidationException ex)//this triggers when the CSV header dont match User properties
            {
                // The error Exception when the csv header is invalid
                throw new ApplicationException("CSV file header is invalid.", ex);

            }
            catch (TypeConverterException ex)//this triggers when the wrong data type exists in the csv
            {
                // The error Exception when the csv data is the incorrect data type
                throw new ApplicationException("CSV file contains invalid data format.", ex);
            }
            catch (Exception ex)
            {
                // The error Exception if there are any other errors
                throw new ApplicationException("Error reading CSV file", ex);
            }
        }
    }
}
