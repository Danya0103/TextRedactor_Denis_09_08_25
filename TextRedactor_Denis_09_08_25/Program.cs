using System;
using System.Collections.Generic;
using System.IO;

// - створювали нові документи
// - завантажувати документ з файлу
// - редагувати текст (додавати, видаляти, змінювати рядки)
// - зберігати у файл
// - історія змін (undo/rendo)

/*
string text = "Hello";
File.WriteAllText("file.txt", text);

string filePath = "file.txt";

if (File.Exists(filePath))
{

}
*/

//File.ReadAllLines()

class Document {

    List<string> lines = new List<string>();

    private Stack<List<string>> undoStack = new Stack<List<string>>();
    private Stack<List<string>> redoStack = new Stack<List<string>>();

    string documentName;

    public void Undo() {

        if (undoStack.Count > 0) {

            redoStack.Push(new List<string>(lines));
            lines = undoStack.Pop();
            System.Console.WriteLine("Undo completed");
        }

        else {

            System.Console.WriteLine("No actions");

        }
    }

    public void Redo() {

        if (redoStack.Count > 0) {

            undoStack.Push(new List<string>(lines));
            lines = redoStack.Pop();
            Console.WriteLine("Redo completed");

        }

        else {

            Console.WriteLine("No actions");

        }
    }

    public void AutoSaveState() {

        undoStack.Push(new List<string>(lines));
        redoStack.Clear();   

    }

    public void AddLine(string lineText) {

        AutoSaveState();
        lines.Add(lineText);

    }

    public void DeleteLine(int lineDelete) {

        AutoSaveState();
        lines.RemoveAt(lineDelete - 1);

    }

    public void Print()  {

        int num = 1;

        foreach (var line in lines) {

            Console.WriteLine($"{num}. {line}");
            num++;

        }
    }

    public void SaveToFile(string fileName) {

        File.WriteAllLines(fileName + ".txt", lines);
        Console.WriteLine("Документ збережено");

    }

    public void LoadFromFile(string fileName) {

        AutoSaveState();

        if (File.Exists(fileName + ".txt")) {

            lines = new List<string>(File.ReadAllLines(fileName + ".txt"));
            Console.WriteLine("Документ завантажено");

        }

        else {

            Console.WriteLine("!Помилка! - Такий файл не знайдено");

        }
    }
}

class Program {

    static void Main() {

        Document document = new Document();

        document.AddLine("Lalalala");
        document.AddLine("Okeokeokeoke");
        document.Print();
        document.SaveToFile("Danylo");

        while (true) {

            Menu();
            string choice = Console.ReadLine();

            switch (choice) {

                case "1":
                         document = new Document();
                         Console.WriteLine("!Новий документ створено!");
                         break;

                case "2":
                         Console.Write("Назва файлу: ");
                         document.LoadFromFile(Console.ReadLine());
                         break;

                case "3":
                         document.Print();
                         break;

                case "4":
                         Console.Write("Текст рядка: ");
                         document.AddLine(Console.ReadLine());
                         break;

                case "5":
                         Console.Write("Номер рядка: ");
                         document.DeleteLine(int.Parse(Console.ReadLine()));
                         break;

                case "6":
                         Console.Write("Назва файлу: ");
                         document.SaveToFile(Console.ReadLine());
                         break;

                case "7":
                         document.Undo();
                         break;

                case "8":
                         document.Redo();
                         break;

                case "0":
                         return;

            }

            Console.WriteLine();

        }
    }

    static void Menu() {

        Console.WriteLine("\n--- ТЕКСТОВИЙ РЕДАКТОР ---");
        Console.WriteLine("1. Новий документ");
        Console.WriteLine("2. Завантажити документ");
        Console.WriteLine("3. Показати текст");
        Console.WriteLine("4. Додати рядок");
        Console.WriteLine("5. Видалити рядок");
        Console.WriteLine("6. Зберегти документ");
        Console.WriteLine("7. Undo");
        Console.WriteLine("8. Redo");
        Console.WriteLine("0. Вихід");
        Console.WriteLine("-------------------------");
        Console.Write("\nВаш вибір: ");

    }
}
