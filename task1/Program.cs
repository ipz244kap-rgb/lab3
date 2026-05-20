using System;
using System.IO;
using System.Text;

namespace StructuralPatternsLab
{
    public class Logger
    {
        public virtual void Log(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"[LOG]: {message}");
            Console.ResetColor();
        }

        public virtual void Error(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[ERROR]: {message}");
            Console.ResetColor();
        }

        public virtual void Warn(string message)
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine($"[WARN]: {message}");
            Console.ResetColor();
        }
    }

    public class FileWriter
    {
        private readonly string _filePath;

        public FileWriter(string filePath)
        {
            _filePath = filePath;
        }

        public void Write(string text)
        {
            File.AppendAllText(_filePath, text);
        }

        public void WriteLine(string text)
        {
            File.AppendAllText(_filePath, text + Environment.NewLine);
        }
    }

    public class FileLoggerAdapter : Logger
    {
        private readonly FileWriter _fileWriter;

        public FileLoggerAdapter(FileWriter fileWriter)
        {
            _fileWriter = fileWriter;
        }

        public override void Log(string message)
        {
            _fileWriter.WriteLine($"[LOG]: {message}");
        }

        public override void Error(string message)
        {
            _fileWriter.WriteLine($"[ERROR]: {message}");
        }

        public override void Warn(string message)
        {
            _fileWriter.WriteLine($"[WARN]: {message}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("-Оригінальний Logger (Консоль)");
            Logger consoleLogger = new Logger();
            consoleLogger.Log("Систему запущено успішно.");
            consoleLogger.Warn("Споживання пам'яті наближається до ліміту.");
            consoleLogger.Error("Критична помилка підключення до бази даних.");

            Console.WriteLine();

            Console.WriteLine("-Адаптер FileLoggerAdapter (Файл log.txt)");
            FileWriter fileWriter = new FileWriter("log.txt");
            Logger fileLogger = new FileLoggerAdapter(fileWriter);

            fileLogger.Log("Цей лог записано у файл через адаптер.");
            fileLogger.Warn("Це попередження записано у файл.");
            fileLogger.Error("Ця помилка також у файлі.");

            Console.WriteLine("Запис завершено. Перевірте файл log.txt у папці з програмою.");
        }
    }
}