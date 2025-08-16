using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;




public class Student
{
    public int Id { get; }
    public string FullName { get; }
    public int Score { get; }

    public Student(int id, string fullName, int score)
    {
        Id = id;
        FullName = fullName;
        Score = score;
    }

    public string GetGrade()
    {
        return Score switch
        {
            >= 80 => "A",
            >= 70 => "B",
            >= 60 => "C",
            >= 50 => "D",
            _ => "F"
        };
    }
}

// Custom exceptions for grading system
public class InvalidScoreFormatException : Exception
{
    public InvalidScoreFormatException(string message) : base(message) { }
}

public class MissingFieldException : Exception
{
    public MissingFieldException(string message) : base(message) { }
}

public class StudentResultProcessor
{
    public List<Student> ReadStudentsFromFile(string inputFilePath)
    {
        var students = new List<Student>();
        
        using (var reader = new StreamReader(inputFilePath))
        {
            string line;
            int lineNumber = 0;
            while ((line = reader.ReadLine()) != null)
            {
                lineNumber++;
                var fields = line.Split(',');
                
                if (fields.Length != 3)
                {
                    throw new MissingFieldException($"Line {lineNumber}: Expected 3 fields but found {fields.Length}");
                }

                if (!int.TryParse(fields[0].Trim(), out int id))
                {
                    throw new InvalidScoreFormatException($"Line {lineNumber}: Invalid ID format");
                }

                string fullName = fields[1].Trim();

                if (!int.TryParse(fields[2].Trim(), out int score))
                {
                    throw new InvalidScoreFormatException($"Line {lineNumber}: Invalid score format");
                }

                students.Add(new Student(id, fullName, score));
            }
        }
        
        return students;
    }

    public void WriteReportToFile(List<Student> students, string outputFilePath)
    {
        using (var writer = new StreamWriter(outputFilePath))
        {
            writer.WriteLine("STUDENT GRADE REPORT");
            writer.WriteLine("===================");
            foreach (var student in students)
            {
                writer.WriteLine($"{student.FullName} (ID: {student.Id}): Score = {student.Score}, Grade = {student.GetGrade()}");
            }
        }
    }

    public void CreateSampleInputFile(string filePath)
    {
        using (var writer = new StreamWriter(filePath))
        {
            writer.WriteLine("101,Alice Smith,84");
            writer.WriteLine("102,Bob Johnson,76");
            writer.WriteLine("103,Carol Davis,92");
            writer.WriteLine("104,David Wilson,58");
            writer.WriteLine("105,Eve Brown,43");
        }
    }
}

// ================================
// QUESTION 5: Inventory Records System
// ================================

// Immutable inventory record
public record InventoryItem(int Id, string Name, int Quantity, DateTime DateAdded) : IInventoryEntity;

// Marker interface
public interface IInventoryEntity
{
    int Id { get; }
}

// Generic inventory logger
public class InventoryLogger<T> where T : IInventoryEntity
{
    private List<T> _log = new List<T>();
    private string _filePath;

    public InventoryLogger(string filePath)
    {
        _filePath = filePath;
    }

    public void Add(T item)
    {
        _log.Add(item);
    }

    public List<T> GetAll()
    {
        return _log.ToList();
    }

    public void SaveToFile()
    {
        try
        {
            var json = JsonSerializer.Serialize(_log, new JsonSerializerOptions { WriteIndented = true });
            using (var writer = new StreamWriter(_filePath))
            {
                writer.Write(json);
            }
            Console.WriteLine($"Data saved to {_filePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving to file: {ex.Message}");
        }
    }

    public void LoadFromFile()
    {
        try
        {
            if (File.Exists(_filePath))
            {
                using (var reader = new StreamReader(_filePath))
                {
                    var json = reader.ReadToEnd();
                    var items = JsonSerializer.Deserialize<List<T>>(json);
                    _log = items ?? new List<T>();
                }
                Console.WriteLine($"Data loaded from {_filePath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading from file: {ex.Message}");
            _log = new List<T>();
        }
    }
}

// Inventory Application
public class InventoryApp
{
    private InventoryLogger<InventoryItem> _logger;

    public InventoryApp()
    {
        _logger = new InventoryLogger<InventoryItem>("inventory.json");
    }

    public void SeedSampleData()
    {
        _logger.Add(new InventoryItem(1, "Widget A", 100, DateTime.Now));
        _logger.Add(new InventoryItem(2, "Widget B", 50, DateTime.Now.AddDays(-1)));
        _logger.Add(new InventoryItem(3, "Widget C", 75, DateTime.Now.AddDays(-2)));
        _logger.Add(new InventoryItem(4, "Widget D", 200, DateTime.Now.AddDays(-3)));
        _logger.Add(new InventoryItem(5, "Widget E", 25, DateTime.Now.AddDays(-4)));
    }

    public void SaveData()
    {
        _logger.SaveToFile();
    }

    public void LoadData()
    {
        _logger.LoadFromFile();
    }

    public void PrintAllItems()
    {
        Console.WriteLine("\n=== INVENTORY ITEMS ===");
        var items = _logger.GetAll();
        foreach (var item in items)
        {
            Console.WriteLine($"ID: {item.Id}, Name: {item.Name}, Quantity: {item.Quantity}, Date Added: {item.DateAdded:yyyy-MM-dd}");
        }
    }
}

// ================================
// MAIN APPLICATION
// ================================

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Question 1: Finance Management System
            Console.WriteLine("RUNNING QUESTION 1: FINANCE MANAGEMENT SYSTEM");
            var financeApp = new FinanceApp();
            financeApp.Run();

            // Question 2: Healthcare System
            Console.WriteLine("\nRUNNING QUESTION 2: HEALTHCARE SYSTEM");
            var healthApp = new HealthSystemApp();
            healthApp.SeedData();
            healthApp.BuildPrescriptionMap();
            healthApp.PrintAllPatients();
            healthApp.PrintPrescriptionsForPatient(1);

            // Question 3: Warehouse Management
            var warehouseManager = new WareHouseManager();
            warehouseManager.RunWarehouseDemo();

            // Question 4: Student Grading System
            Console.WriteLine("\nRUNNING QUESTION 4: STUDENT GRADING SYSTEM");
            var processor = new StudentResultProcessor();
            
            // Create sample input file
            processor.CreateSampleInputFile("students.txt");
            
            var students = processor.ReadStudentsFromFile("students.txt");
            processor.WriteReportToFile(students, "grade_report.txt");
            Console.WriteLine("Student grades processed successfully!");
            Console.WriteLine("Check 'grade_report.txt' for the report.");

            // Question 5: Inventory Records System
            Console.WriteLine("\nRUNNING QUESTION 5: INVENTORY RECORDS SYSTEM");
            var inventoryApp = new InventoryApp();
            inventoryApp.SeedSampleData();
            inventoryApp.SaveData();
            
            // Simulate new session
            var newInventoryApp = new InventoryApp();
            newInventoryApp.LoadData();
            newInventoryApp.PrintAllItems();

        }
        catch (FileNotFoundException ex)
        {
            Console.WriteLine($"File not found: {ex.Message}");
        }
        catch (InvalidScoreFormatException ex)
        {
            Console.WriteLine($"Invalid score format: {ex.Message}");
        }
        catch (MissingFieldException ex)
        {
            Console.WriteLine($"Missing field: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}