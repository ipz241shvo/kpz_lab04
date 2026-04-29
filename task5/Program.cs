using System;
using System.Collections.Generic;

// ===== TextDocument =====
class TextDocument
{
    private string content;

    public TextDocument(string content = "")
    {
        this.content = content;
    }

    public string GetContent()
    {
        return content;
    }

    public void SetContent(string content)
    {
        this.content = content;
    }
}

// ===== Memento =====
class TextDocumentMemento
{
    private readonly string savedContent;

    public TextDocumentMemento(string content)
    {
        savedContent = content;
    }

    public string GetSavedContent()
    {
        return savedContent;
    }
}

// ===== TextEditor =====
class TextEditor
{
    private TextDocument document;
    private Stack<TextDocumentMemento> history;

    public TextEditor()
    {
        document = new TextDocument();
        history = new Stack<TextDocumentMemento>();
    }

    public void Write(string text)
    {
        Save();
        document.SetContent(document.GetContent() + text);
    }

    public void Save()
    {
        history.Push(new TextDocumentMemento(document.GetContent()));
    }

    public void Undo()
    {
        if (history.Count == 0)
        {
            Console.WriteLine("Немає збережених станів для відміни.");
            return;
        }

        TextDocumentMemento memento = history.Pop();
        document.SetContent(memento.GetSavedContent());
    }

    public void Show()
    {
        Console.WriteLine("Current document:");
        Console.WriteLine(document.GetContent());
        Console.WriteLine();
    }
}

// ===== Program =====
class Program
{
    static void Main(string[] args)
    {
        TextEditor editor = new TextEditor();

        editor.Write("Hello ");
        editor.Show();

        editor.Write("world!");
        editor.Show();

        editor.Write("\nThis is Memento pattern.");
        editor.Show();

        Console.WriteLine("Undo last change...");
        editor.Undo();
        editor.Show();

        Console.WriteLine("Undo one more change...");
        editor.Undo();
        editor.Show();
    }
}