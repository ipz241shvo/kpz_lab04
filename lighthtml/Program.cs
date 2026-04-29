using System;

// ===== Strategy =====
interface IImageLoadStrategy
{
    void Load(string href);
}

// ===== Local file strategy =====
class FileImageStrategy : IImageLoadStrategy
{
    public void Load(string href)
    {
        Console.WriteLine($"Loading image from file system: {href}");
    }
}

// ===== Web strategy =====
class NetworkImageStrategy : IImageLoadStrategy
{
    public void Load(string href)
    {
        Console.WriteLine($"Loading image from network: {href}");
    }
}

// ===== Base Node =====
abstract class LightNode
{
    public abstract string OuterHTML();
}

// ===== Image Node =====
class LightImageNode : LightNode
{
    private string href;
    private IImageLoadStrategy strategy;

    public LightImageNode(string href)
    {
        this.href = href;

        if (href.StartsWith("http://") || href.StartsWith("https://"))
        {
            strategy = new NetworkImageStrategy();
        }
        else
        {
            strategy = new FileImageStrategy();
        }
    }

    public void LoadImage()
    {
        strategy.Load(href);
    }

    public override string OuterHTML()
    {
        return $"<img src=\"{href}\" />";
    }
}

// ===== Program =====
class Program
{
    static void Main(string[] args)
    {
        LightImageNode image1 =
            new LightImageNode("C:/images/photo.png");

        LightImageNode image2 =
            new LightImageNode("https://site.com/logo.jpg");

        Console.WriteLine(image1.OuterHTML());
        image1.LoadImage();

        Console.WriteLine();

        Console.WriteLine(image2.OuterHTML());
        image2.LoadImage();
    }
}