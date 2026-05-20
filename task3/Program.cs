using System;
using System.Text;

namespace StructuralPatternsLab
{
    public interface IRenderer
    {
        void RenderShape(string shapeName);
    }

    public class VectorRenderer : IRenderer
    {
        public void RenderShape(string shapeName)
        {
            Console.WriteLine($"Drawing {shapeName} as lines (Vector).");
        }
    }

    public class RasterRenderer : IRenderer
    {
        public void RenderShape(string shapeName)
        {
            Console.WriteLine($"Drawing {shapeName} as pixels (Raster).");
        }
    }

    public abstract class Shape
    {
        protected IRenderer _renderer;

        protected Shape(IRenderer renderer)
        {
            _renderer = renderer;
        }

        public abstract void Draw();
    }

    public class Circle : Shape
    {
        public Circle(IRenderer renderer) : base(renderer) { }

        public override void Draw()
        {
            _renderer.RenderShape("Circle");
        }
    }

    public class Square : Shape
    {
        public Square(IRenderer renderer) : base(renderer) { }

        public override void Draw()
        {
            _renderer.RenderShape("Square");
        }
    }

    public class Triangle : Shape
    {
        public Triangle(IRenderer renderer) : base(renderer) { }

        public override void Draw()
        {
            _renderer.RenderShape("Triangle");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            IRenderer vectorRenderer = new VectorRenderer();
            IRenderer rasterRenderer = new RasterRenderer();

            Shape vectorCircle = new Circle(vectorRenderer);
            Shape rasterCircle = new Circle(rasterRenderer);

            Shape vectorSquare = new Square(vectorRenderer);
            Shape rasterTriangle = new Triangle(rasterRenderer);

            Console.WriteLine("-Тестування шаблону Міст (Bridge)");
            
            vectorCircle.Draw();
            rasterCircle.Draw();
            
            Console.WriteLine();
            
            vectorSquare.Draw();
            rasterTriangle.Draw();
        }
    }
}