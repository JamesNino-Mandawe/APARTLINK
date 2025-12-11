using Microsoft.VisualBasic.FileIO;
using System;
using System.IO;

namespace ConsoleApp1
{
    internal class Program
    {

        static string filePath = @"C:\Users\sgenr\OneDrive\Documents\OOP 1st Semester\Theo.txt";

        static void Write()
        {
            try
            {
                using (StreamWriter writer = File.CreateText(filePath))
                {
                    writer.WriteLine("Hello! This is the first line.");
                }
                Console.WriteLine("File created successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed to create the file: " + ex.Message);
            }
        }

        static void Read()
        {
            try
            {
                using (StreamReader reader = File.OpenText(filePath))

                {
                    string line;

                    while ((line = reader.ReadLine()) != null)
                    {
                        Console.WriteLine(line);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed to read the file" + ex.Message);
            }

        }

        static void Append()
        {
            try
            {
                using (StreamWriter writer = File.AppendText(filePath))
                {
                    writer.WriteLine("Theo visited a while ago.");

                }
                Console.WriteLine("The file is updated successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed to read the file" + ex.Message);

            }
           
        }

        static void Delete()
        {

            try
            {
                File.Delete(filePath);
                Console.WriteLine("File is deleted successfully");

            } catch (Exception ex)
            {
                Console.WriteLine("Failed to read the file" + ex.Message);

            }

        }

        static void Main(string[] args)
        {
            Console.WriteLine("This is a test!");
            Write();
            Read();
            Append();
            Append();
            Read();
            Append();
            Delete();
        }
    }
}
