using System;
using System.Collections.Generic;
using System.IO;

class ToDoApp
{
    static List<string> tasks = new List<string>();

    static void Main()
    {
        LoadTasks(); // Optional: load saved tasks
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== SIMPLE TO-DO LIST ===\n");
            ShowTasks();
            Console.WriteLine("\nMenu:");
            Console.WriteLine("1. Add Task");
            Console.WriteLine("2. Delete Task");
            Console.WriteLine("3. Mark Task Completed");
            Console.WriteLine("4. Export to HTML");
            Console.WriteLine("5. Exit");
            Console.Write("Choose an option: ");

            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1": AddTask(); break;
                case "2": DeleteTask(); break;
                case "3": CompleteTask(); break;
                case "4": ExportToHTML(); break;
                case "5": SaveTasks(); return; // Exit
                default: Console.WriteLine("Invalid choice!"); break;
            }
            Console.WriteLine("\nPress Enter to continue...");
            Console.ReadLine();
        }
    }

    static void ShowTasks()
    {
        if (tasks.Count == 0)
        {
            Console.WriteLine("No tasks yet!");
            return;
        }
        for (int i = 0; i < tasks.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {tasks[i]}");
        }
    }

    static void AddTask()
    {
        Console.Write("Enter new task: ");
        string task = Console.ReadLine();
        tasks.Add(task);
        Console.WriteLine("Task added!");
    }

    static void DeleteTask()
    {
        Console.Write("Enter task number to delete: ");
        if (int.TryParse(Console.ReadLine(), out int num) && num >= 1 && num <= tasks.Count)
        {
            tasks.RemoveAt(num - 1);
            Console.WriteLine("Task deleted!");
        }
        else
        {
            Console.WriteLine("Invalid number!");
        }
    }

    static void CompleteTask()
    {
        Console.Write("Enter task number to mark as completed: ");
        if (int.TryParse(Console.ReadLine(), out int num) && num >= 1 && num <= tasks.Count)
        {
            tasks[num - 1] = "[Done] " + tasks[num - 1];
            Console.WriteLine("Task marked as completed!");
        }
        else
        {
            Console.WriteLine("Invalid number!");
        }
    }

    static void ExportToHTML()
    {
        string html = "<html><body><h1>My To-Do List</h1><ul>";
        foreach (var task in tasks)
        {
            html += $"<li>{task}</li>";
        }
        html += "</ul></body></html>";
        File.WriteAllText("ToDoList.html", html);
        Console.WriteLine("Tasks exported to ToDoList.html!");
    }

    static void SaveTasks()
    {
        File.WriteAllLines("tasks.txt", tasks);
    }

    static void LoadTasks()
    {
        if (File.Exists("tasks.txt"))
        {
            tasks = new List<string>(File.ReadAllLines("tasks.txt"));
        }
    }
}