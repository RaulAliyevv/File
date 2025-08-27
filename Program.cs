
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

class Program
{
    static string filePath = "names.json";

    static void Main()
    {
        Add("Valeh");
        Add("Polad");
        Add("Aysun");

        Console.WriteLine(Search("Mehdi")); 
        Console.WriteLine(Search("Tunar")); 

        Delete("Ali");

        Console.WriteLine(Search("Ali")); 
    }

    static void Add(string name)
    {
        List<string> names = new List<string>();

        if (File.Exists(filePath))
        {
            using (StreamReader reader = new StreamReader(filePath))
            {
                string json = reader.ReadToEnd();
                if (!string.IsNullOrWhiteSpace(json))
                {
                    names = JsonSerializer.Deserialize<List<string>>(json);
                }
            }
        }
        else
        {
            string directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
        }

        names.Add(name);

        string newJson = JsonSerializer.Serialize(names, new JsonSerializerOptions { WriteIndented = true });
        using (StreamWriter writer = new StreamWriter(filePath, false))
        {
            writer.Write(newJson);
        }
    }

    static bool Search(string name)
    {
        if (!File.Exists(filePath)) return false;

        using (StreamReader reader = new StreamReader(filePath))
        {
            string json = reader.ReadToEnd();
            if (string.IsNullOrWhiteSpace(json)) return false;

            List<string> names = JsonSerializer.Deserialize<List<string>>(json);
            return names.Contains(name);
        }
    }

    static void Delete(string name)
    {
        if (!File.Exists(filePath)) return;

        List<string> names = new List<string>();

        using (StreamReader reader = new StreamReader(filePath))
        {
            string json = reader.ReadToEnd();
            if (!string.IsNullOrWhiteSpace(json))
            {
                names = JsonSerializer.Deserialize<List<string>>(json);
            }
        }

        if (names.Contains(name))
        {
            names.Remove(name);

            string newJson = JsonSerializer.Serialize(names, new JsonSerializerOptions { WriteIndented = true });
            using (StreamWriter writer = new StreamWriter(filePath, false))
            {
                writer.Write(newJson);
            }
        }
    }
}
