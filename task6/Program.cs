using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace StructuralPatternsLab
{
    public enum DisplayType { Block, Inline }
    public enum ClosingType { Single, Paired }

    public abstract class LightNode
    {
        public abstract string OuterHTML { get; }
        public abstract string InnerHTML { get; }
    }

    public class LightTextNode : LightNode
    {
        private string _text;

        public LightTextNode(string text) => _text = text;

        public override string OuterHTML => _text;
        public override string InnerHTML => _text;
    }

    public class LightElementFlyweight
    {
        public string TagName { get; }
        public DisplayType DisplayType { get; }
        public ClosingType ClosingType { get; }

        public LightElementFlyweight(string tagName, DisplayType displayType, ClosingType closingType)
        {
            TagName = tagName;
            DisplayType = displayType;
            ClosingType = closingType;
        }
    }

    public class LightElementNodeFactory
    {
        private static Dictionary<string, LightElementFlyweight> _flyweights = new Dictionary<string, LightElementFlyweight>();

        public static LightElementFlyweight GetFlyweight(string tagName, DisplayType displayType, ClosingType closingType)
        {
            string key = $"{tagName}_{displayType}_{closingType}";
            if (!_flyweights.ContainsKey(key))
            {
                _flyweights[key] = new LightElementFlyweight(tagName, displayType, closingType);
            }
            return _flyweights[key];
        }

        public static int FlyweightsCount => _flyweights.Count;
    }

    public class LightElementNode : LightNode
    {
        private LightElementFlyweight _flyweight;
        private List<string> _cssClasses;
        private List<LightNode> _children;

        public LightElementNode(string tagName, DisplayType displayType, ClosingType closingType, List<string> cssClasses)
        {
            _flyweight = LightElementNodeFactory.GetFlyweight(tagName, displayType, closingType);
            _cssClasses = cssClasses ?? new List<string>();
            _children = new List<LightNode>();
        }

        public int ChildrenCount => _children.Count;
        public IReadOnlyList<LightNode> Children => _children;

        public void Add(LightNode node) => _children.Add(node);
        public void Remove(LightNode node) => _children.Remove(node);

        public override string InnerHTML
        {
            get
            {
                StringBuilder sb = new StringBuilder();
                foreach (var child in _children) sb.Append(child.OuterHTML);
                return sb.ToString();
            }
        }

        public override string OuterHTML
        {
            get
            {
                StringBuilder sb = new StringBuilder();
                sb.Append($"<{_flyweight.TagName}");
                if (_cssClasses.Count > 0) sb.Append($" class=\"{string.Join(" ", _cssClasses)}\"");

                if (_flyweight.ClosingType == ClosingType.Single) sb.Append(" />");
                else
                {
                    sb.Append(">");
                    sb.Append(InnerHTML);
                    sb.Append($"</{_flyweight.TagName}>");
                }
                return sb.ToString();
            }
        }
    }

    class Program
    {
        static async Task Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            string bookText = await GetBookTextAsync();
            string[] lines = bookText.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

            GC.Collect();
            long memoryBefore = GC.GetTotalMemory(true);

            LightElementNode root = new LightElementNode("div", DisplayType.Block, ClosingType.Paired, new List<string>());

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];
                LightElementNode node;

                if (i == 0)
                {
                    node = new LightElementNode("h1", DisplayType.Block, ClosingType.Paired, new List<string>());
                }
                else if (line.StartsWith(" ") || line.StartsWith("\t"))
                {
                    node = new LightElementNode("blockquote", DisplayType.Block, ClosingType.Paired, new List<string>());
                }
                else if (line.Length < 20)
                {
                    node = new LightElementNode("h2", DisplayType.Block, ClosingType.Paired, new List<string>());
                }
                else
                {
                    node = new LightElementNode("p", DisplayType.Block, ClosingType.Paired, new List<string>());
                }

                node.Add(new LightTextNode(line));
                root.Add(node);
            }

            GC.Collect();
            long memoryAfter = GC.GetTotalMemory(true);

            Console.WriteLine($"Кількість оброблених рядків: {lines.Length}");
            Console.WriteLine($"Споживання пам'яті деревом верстки: {(memoryAfter - memoryBefore) / 1024.0 / 1024.0:F2} MB");
            Console.WriteLine($"Створено унікальних Flyweight об'єктів: {LightElementNodeFactory.FlyweightsCount}");

            Console.WriteLine("\n-Приклад перших 5 згенерованих елементів");
            for (int i = 0; i < Math.Min(5, root.ChildrenCount); i++)
            {
                Console.WriteLine(root.Children[i].OuterHTML);
            }
        }

        static async Task<string> GetBookTextAsync()
        {
            if (!File.Exists("book.txt"))
            {
                Console.WriteLine("Завантаження текстового файлу книги...");
                using HttpClient client = new HttpClient();
                string text = await client.GetStringAsync("https://www.gutenberg.org/cache/epub/1513/pg1513.txt");
                File.WriteAllText("book.txt", text);
                Console.WriteLine("Завантаження завершено.\n");
            }
            return File.ReadAllText("book.txt");
        }
    }
}