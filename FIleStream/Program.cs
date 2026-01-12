using System;
using System.Text;
using System.IO;

namespace std;

class Program
{
    static void Main(string[] args)
    {
        string path = @"C:\Logs";
        Directory.CreateDirectory(path);
        Console.WriteLine("Directory is created!");

        using (var fs = new FileStream("C:\\Logs\\app.log", FileMode.Create)) 
        {
            string text = ($"Today is {DateTime.UtcNow}");
            byte[] bytes = Encoding.UTF8.GetBytes(text);
            fs.Write(bytes, 0, bytes.Length);
        }

        using (var fsa = new FileStream("C:\\Logs\\app.log", FileMode.Append))
        {
            string message = "The email was successfully written to the file.";
            var bytes2 = Encoding.UTF8.GetBytes(message);
            fsa.Write(bytes2, 0, bytes2.Length);
        }
    }
}
