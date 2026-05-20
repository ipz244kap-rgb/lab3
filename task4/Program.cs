using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace StructuralPatternsLab
{
    public interface ITextReader
    {
        char[][] ReadText(string filePath);
    }

    public class SmartTextReader : ITextReader
    {
        public char[][] ReadText(string filePath)
        {
            string[] lines = File.ReadAllLines(filePath);
            char[][] result = new char[lines.Length][];
            for (int i = 0; i < lines.Length; i++)
            {
                result[i] = lines[i].ToCharArray();
            }
            return result;
        }
    }

    public class SmartTextChecker : ITextReader
    {
        private readonly ITextReader _reader;

        public SmartTextChecker(ITextReader reader)
        {
            _reader = reader;
        }

        public char[][] ReadText(string filePath)
        {
            Console.WriteLine($"Відкриття та читання файлу: {filePath}");
            
            char[][] result = _reader.ReadText(filePath);
            
            Console.WriteLine($"Файл успішно прочитано та закрито: {filePath}");

            int lineCount = result.Length;
            int charCount = result.Sum(line => line.Length);

            Console.WriteLine($"Загальна кількість рядків: {lineCount}");
            Console.WriteLine($"Загальна кількість символів: {charCount}");

            return result;
        }
    }

    public class SmartTextReaderLocker : ITextReader
    {
        private readonly ITextReader _reader;
        private readonly Regex _restrictedPattern;

        public SmartTextReaderLocker(ITextReader reader, string pattern)
        {
            _reader = reader;
            _restrictedPattern = new Regex(pattern);
        }

        public char[][] ReadText(string filePath)
        {
            if (_restrictedPattern.IsMatch(filePath))
            {
                Console.WriteLine("Access denied!");
                return new char[0][];
            }
            
            return _reader.ReadText(filePath);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            File.WriteAllText("public_doc.txt", "Перший рядок\nДругий рядок тексту\nТретій рядок");
            File.WriteAllText("secret_passwords.txt", "admin:12345");

            ITextReader realReader = new SmartTextReader();
            ITextReader checkerProxy = new SmartTextChecker(realReader);
            ITextReader lockerProxy = new SmartTextReaderLocker(checkerProxy, @"secret.*");

            Console.WriteLine("-Спроба прочитати дозволений файл");
            lockerProxy.ReadText("public_doc.txt");

            Console.WriteLine("\n-Спроба прочитати заборонений файл");
            lockerProxy.ReadText("secret_passwords.txt");
        }
    }
}