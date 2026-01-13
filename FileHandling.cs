using System;
using System.IO;
/*file handling in C#.NET is the process of creating, reading, writing, and managing files using C# programming language.
 * it provides various classes and methods in the System.IO namespace to work with files and directories.
 * fine handling is essential for data storage, retrieval, and manipulation in applications.
 * we can perform various file operations such as creating files, writing data to files, reading data from files, deleting files, and managing file attributes.
 */
class Program4
{
    static void Main()
    {
        // Creating a file using File.Create() method in the default directory
        string filePath = "demo.txt";

        using (FileStream fs = File.Create(filePath))
        {
            // File is created successfully
        }

        // Check if file exists
        if (File.Exists(filePath))
        {
            Console.WriteLine("File created successfully: " + filePath);
        }

        // Writing to the file using StreamWriter class
        using (StreamWriter sw = new StreamWriter(filePath))
        {
            sw.WriteLine("Hello, this is a demo file created today.");
            sw.WriteLine("This file is created to demonstrate file handling in C#.");
        }

        Console.WriteLine("Data written to file successfully.");

        //now to append data to the existing file
        using (StreamWriter sw = new StreamWriter(filePath, true))
        {
            sw.WriteLine("This line is appended to the existing file.");
        }
        Console.WriteLine("Data appended to file successfully.");
        // Reading from the file using StreamReader class
        using (StreamReader sr = new StreamReader(filePath))
        {
            string content = sr.ReadToEnd();// Read the entire file content
            Console.WriteLine("File Content:");// Display the content
            Console.WriteLine(content);// Print the content to console
        }
        // Deleting the file
        File.Delete(filePath);
        Console.WriteLine("File deleted successfully: " + filePath);

    }
}
