using System;
using System.Collections.Generic;
using System.Text;

namespace StructuralPatternsLab
{
    public enum DisplayType
    {
        Block,
        Inline
    }

    public enum ClosingType
    {
        Single,
        Paired
    }

    public abstract class LightNode
    {
        public abstract string OuterHTML { get; }
        public abstract string InnerHTML { get; }
    }

    public class LightTextNode : LightNode
    {
        private string _text;

        public LightTextNode(string text)
        {
            _text = text;
        }

        public override string OuterHTML => _text;
        public override string InnerHTML => _text;
    }

    public class LightElementNode : LightNode
    {
        private string _tagName;
        private DisplayType _displayType;
        private ClosingType _closingType;
        private List<string> _cssClasses;
        private List<LightNode> _children;

        public LightElementNode(string tagName, DisplayType displayType, ClosingType closingType, List<string> cssClasses)
        {
            _tagName = tagName;
            _displayType = displayType;
            _closingType = closingType;
            _cssClasses = cssClasses ?? new List<string>();
            _children = new List<LightNode>();
        }

        public int ChildrenCount => _children.Count;

        public void Add(LightNode node)
        {
            _children.Add(node);
        }

        public void Remove(LightNode node)
        {
            _children.Remove(node);
        }

        public override string InnerHTML
        {
            get
            {
                StringBuilder sb = new StringBuilder();
                foreach (var child in _children)
                {
                    sb.Append(child.OuterHTML);
                }
                return sb.ToString();
            }
        }

        public override string OuterHTML
        {
            get
            {
                StringBuilder sb = new StringBuilder();
                sb.Append($"<{_tagName}");
                
                if (_cssClasses.Count > 0)
                {
                    sb.Append($" class=\"{string.Join(" ", _cssClasses)}\"");
                }

                if (_closingType == ClosingType.Single)
                {
                    sb.Append(" />");
                }
                else
                {
                    sb.Append(">");
                    sb.Append(InnerHTML);
                    sb.Append($"</{_tagName}>");
                }

                return sb.ToString();
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            LightElementNode ul = new LightElementNode("ul", DisplayType.Block, ClosingType.Paired, new List<string> { "list-group" });

            LightElementNode li1 = new LightElementNode("li", DisplayType.Block, ClosingType.Paired, new List<string> { "list-group-item" });
            li1.Add(new LightTextNode("Перший елемент списку"));

            LightElementNode li2 = new LightElementNode("li", DisplayType.Block, ClosingType.Paired, new List<string> { "list-group-item" });
            li2.Add(new LightTextNode("Другий елемент списку"));

            LightElementNode img = new LightElementNode("img", DisplayType.Inline, ClosingType.Single, new List<string> { "list-icon" });
            li2.Add(img);

            ul.Add(li1);
            ul.Add(li2);

            Console.WriteLine("OuterHTML:");
            Console.WriteLine(ul.OuterHTML);
            
            Console.WriteLine("\nInnerHTML:");
            Console.WriteLine(ul.InnerHTML);

            Console.WriteLine($"\nКількість дочірніх елементів у <ul>: {ul.ChildrenCount}");
            Console.WriteLine($"Кількість дочірніх елементів у другому <li>: {li2.ChildrenCount}");
        }
    }
}