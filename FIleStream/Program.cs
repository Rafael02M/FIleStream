using System;
using System.Text;
using System.IO;

namespace std;

class Program
{
    static void WriteLog(string filePath, string message, FileMode mode)
    {
        byte[] bytes = Encoding.UTF8.GetBytes(message + Environment.NewLine);

        using (var fs = new FileStream(filePath, mode))
        {
            fs.Write(bytes, 0, bytes.Length);
        }

    }
    static void Main(string[] args)
    {
        string path = @"C:\Logs";
        string filePath = Path.Combine(path, "app.log");

        try
        {
            Directory.CreateDirectory(path);
            Console.WriteLine("Directory is created!");

            WriteLog(filePath, $"Today is {DateTime.UtcNow}", FileMode.Create);
            WriteLog(filePath, "The email was successfully written to the file.", FileMode.Append);

        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("Access denied.");
        }
        catch (IOException)
        {
            Console.WriteLine("File system error (file is busy / disk issue / etc.).");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
        finally
        {
            Console.WriteLine("Finished.");
        }
    }
}
