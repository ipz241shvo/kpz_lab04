using System;
using System.Collections.Generic;
using System.Text;

// ===== Base Node =====
abstract class LightNode
{
    public abstract string OuterHTML();
    public abstract string InnerHTML();
}

// ===== Text Node =====
class LightTextNode : LightNode
{
    private string text;

    public LightTextNode(string text)
    {
        this.text = text;
    }

    public override string OuterHTML()
    {
        return text;
    }

    public override string InnerHTML()
    {
        return text;
    }
}

// ===== Observer =====
class EventListener
{
    public string Name { get; }

    public EventListener(string name)
    {
        Name = name;
    }

    public void Update(string eventType, string tagName)
    {
        Console.WriteLine($"Listener '{Name}' handled '{eventType}' on <{tagName}>");
    }
}

// ===== Element Node =====
class LightElementNode : LightNode
{
    public string TagName { get; }

    private List<LightNode> children = new List<LightNode>();

    private Dictionary<string, List<EventListener>> listeners =
        new Dictionary<string, List<EventListener>>();

    public LightElementNode(string tagName)
    {
        TagName = tagName;
    }

    public void AddChild(LightNode node)
    {
        children.Add(node);
    }

    public void AddEventListener(string eventType, EventListener listener)
    {
        if (!listeners.ContainsKey(eventType))
        {
            listeners[eventType] = new List<EventListener>();
        }

        listeners[eventType].Add(listener);
    }

    public void TriggerEvent(string eventType)
    {
        Console.WriteLine($"Event '{eventType}' triggered on <{TagName}>");

        if (listeners.ContainsKey(eventType))
        {
            foreach (var listener in listeners[eventType])
            {
                listener.Update(eventType, TagName);
            }
        }
        else
        {
            Console.WriteLine("No listeners.");
        }
    }

    public override string OuterHTML()
    {
        return $"<{TagName}>{InnerHTML()}</{TagName}>";
    }

    public override string InnerHTML()
    {
        StringBuilder sb = new StringBuilder();

        foreach (var child in children)
        {
            sb.Append(child.OuterHTML());
        }

        return sb.ToString();
    }
}

// ===== Program =====
class Program
{
    static void Main(string[] args)
    {
        LightElementNode button = new LightElementNode("button");
        button.AddChild(new LightTextNode("Click me"));

        EventListener listener1 = new EventListener("MainHandler");
        EventListener listener2 = new EventListener("HoverHandler");

        button.AddEventListener("click", listener1);
        button.AddEventListener("mouseover", listener2);

        Console.WriteLine(button.OuterHTML());
        Console.WriteLine();

        button.TriggerEvent("click");
        Console.WriteLine();

        button.TriggerEvent("mouseover");
        Console.WriteLine();

        button.TriggerEvent("dblclick");
    }
}