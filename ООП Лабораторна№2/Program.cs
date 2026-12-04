using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Lab02_HighLevel
{
    // =========================================================================
    // 1. КЛАС ДЛЯ АНАЛІЗУ ТЕКСТУ (Середній + Достатній рівень)
    // =========================================================================
    public class TextProcessor
    {
        // Властивість для збереження введеного тексту
        public string InputText { get; set; }

        // Конструктор класу
        public TextProcessor(string inputText)
        {
            InputText = inputText ?? string.Empty;
        }

        // Підрахунок загальної кількості символів (Середній рівень)
        public int CalculateLength()
        {
            return InputText.Length;
        }

        // Перетворення тексту у верхній регістр (Середній рівень)
        public string ConvertToUpperCase()
        {
            return InputText.ToUpper();
        }

        // Підрахунок кількості слів у тексті (Достатній рівень)
        public int CountWords()
        {
            if (string.IsNullOrWhiteSpace(InputText))
                return 0;

            // Розбиваємо рядок за пробілами та розділовими знаками, ігноруючи порожні елементи
            char[] separators = { ' ', '\t', '\n', '\r', ',', '.', '!', '?', ';', ':', '-', '(', ')', '"' };
            string[] words = InputText.Split(separators, StringSplitOptions.RemoveEmptyEntries);
            return words.Length;
        }

        // Підрахунок кількості речень (Достатній рівень)
        public int CountSentences()
        {
            if (string.IsNullOrWhiteSpace(InputText))
                return 0;

            char[] sentenceEndings = { '.', '!', '?' };
            string[] sentences = InputText.Split(sentenceEndings, StringSplitOptions.RemoveEmptyEntries);

            // Рахуємо лише ті фрагменти, які містять не лише пробіли
            return sentences.Count(s => !string.IsNullOrWhiteSpace(s));
        }

        // Виведення тексту у зворотному порядку (Достатній рівень)
        public string ReverseText()
        {
            char[] charArray = InputText.ToCharArray();
            Array.Reverse(charArray);
            return new string(charArray);
        }

        // Підрахунок голосних і приголосних літер для української та англійської абеток (Достатній рівень)
        public (int Vowels, int Consonants) CountVowelsAndConsonants()
        {
            string vowelsList = "аеєиіїоуюяaeiouy";
            int vowels = 0;
            int consonants = 0;

            foreach (char c in InputText.ToLower())
            {
                // Перевіряємо, чи є символ літерою (ігноруємо цифри, пробіли та знаки пунктуації)
                if (char.IsLetter(c))
                {
                    if (vowelsList.Contains(c))
                        vowels++;
                    else
                        consonants++;
                }
            }

            return (vowels, consonants);
        }
    }

    // =========================================================================
    // 2. КЛАСИ ДЛЯ КОНВЕРТАЦІЇ ОДИНИЦЬ (Середній + Достатній рівень)
    // =========================================================================
    public class TemperatureConverter
    {
        public double CelsiusToFahrenheit(double celsius) => celsius * 9.0 / 5.0 + 32;
        public double FahrenheitToCelsius(double fahrenheit) => (fahrenheit - 32) * 5.0 / 9.0;
        public double CelsiusToKelvin(double celsius) => celsius + 273.15;
        public double KelvinToCelsius(double kelvin) => kelvin - 273.15;

        // Додаткові методи (Достатній рівень)
        public double FahrenheitToKelvin(double fahrenheit) => CelsiusToKelvin(FahrenheitToCelsius(fahrenheit));
        public double KelvinToFahrenheit(double kelvin) => CelsiusToFahrenheit(KelvinToCelsius(kelvin));
    }

    public class LengthConverter
    {
        public double MetersToFeet(double meters) => meters * 3.28084;
        public double FeetToMeters(double feet) => feet / 3.28084;
        public double KilometersToMiles(double kilometers) => kilometers * 0.621371;
        public double MilesToKilometers(double miles) => miles / 0.621371;

        // Додаткові методи (Достатній рівень)
        public double CentimetersToInches(double cm) => cm / 2.54;
        public double InchesToCentimeters(double inches) => inches * 2.54;
    }

    // Додатковий клас конвертації маси (Достатній рівень)
    public class WeightConverter
    {
        public double KilogramsToPounds(double kg) => kg * 2.20462;
        public double PoundsToKilograms(double pounds) => pounds / 2.20462;
    }

    // =========================================================================
    // 3. КЛАС КАЛЬКУЛЯТОРА (Середній + Достатній рівень)
    // =========================================================================
    public class Calculator
    {
        public double Add(double a, double b) => a + b;
        public double Subtract(double a, double b) => a - b;
        public double Multiply(double a, double b) => a * b;

        public double Divide(double a, double b)
        {
            if (b == 0)
                throw new DivideByZeroException("Ділення на нуль неможливе.");
            return a / b;
        }

        public double Modulus(double a, double b)
        {
            if (b == 0)
                throw new DivideByZeroException("Ділення на нуль неможливе.");
            return a % b;
        }

        public double Power(double a, double b) => Math.Pow(a, b);

        // Додаткові математичні функції (Достатній рівень)
        public double SquareRoot(double a)
        {
            if (a < 0)
                throw new ArgumentException("Неможливо добути квадратний корінь з від'ємного числа.");
            return Math.Sqrt(a);
        }

        // Обчислення відсотка: b% від числа a
        public double Percentage(double a, double b) => (a * b) / 100.0;
    }

    // =========================================================================
    // 4. КЛАС ДЛЯ ЗБЕРЕЖЕННЯ ІСТОРІЇ РЕЗУЛЬТАТІВ (Високий рівень)
    // =========================================================================
    public class HistoryManager
    {
        // Список для зберігання результатів у пам'яті під час роботи програми
        private readonly List<string> _records = new List<string>();

        // Додавання нового запису з часовою міткою
        public void AddRecord(string moduleName, string details)
        {
            string entry = $"[{DateTime.Now:HH:mm:ss}] ({moduleName}) {details}";
            _records.Add(entry);
        }

        // Виведення всієї історії на екран
        public void ShowHistory()
        {
            UserInterface.PrintHeader("ІСТОРІЯ ОПЕРАЦІЙ");
            if (_records.Count == 0)
            {
                Console.WriteLine("Історія поки порожня.");
                return;
            }

            for (int i = 0; i < _records.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {_records[i]}");
            }
        }

        // Експорт історії у текстовий файл
        public void SaveToFile(string fileName = "lab02_history.txt")
        {
            if (_records.Count == 0)
            {
                Console.WriteLine("Немає даних для збереження.");
                return;
            }

            try
            {
                File.WriteAllLines(fileName, _records, Encoding.UTF8);
                Console.WriteLine($"Історію успішно збережено у файл: {Path.GetFullPath(fileName)}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка під час збереження файлу: {ex.Message}");
            }
        }
    }

    // =========================================================================
    // 5. КЛАС ІНТЕРФЕЙСУ КОРИСТУВАЧА (Середній + Високий рівень)
    // =========================================================================
    public static class UserInterface
    {
        // Форматований заголовок розділу
        public static void PrintHeader(string title)
        {
            Console.WriteLine("\n" + new string('=', 50));
            Console.WriteLine($"  {title}");
            Console.WriteLine(new string('=', 50));
        }

        // Безпечне зчитування цілого числа в заданому діапазоні
        public static int GetMenuChoice(int min, int max)
        {
            while (true)
            {
                Console.Write($"\nВаш вибір ({min}-{max}): ");
                if (int.TryParse(Console.ReadLine(), out int choice) && choice >= min && choice <= max)
                {
                    return choice;
                }
                Console.WriteLine($"Помилка! Введіть ціле число від {min} до {max}.");
            }
        }

        // Безпечне зчитування числа з плаваючою комою (операнда)
        public static double GetOperand(string prompt)
        {
            while (true)
            {
                Console.Write($"Введіть {prompt}: ");
                string input = Console.ReadLine()?.Replace('.', ','); // Підтримка крапки і коми
                if (double.TryParse(input, out double value))
                {
                    return value;
                }
                Console.WriteLine("Помилка! Введіть коректне число.");
            }
        }

        // Виведення результату обчислень із форматуванням
        public static void ShowResult(string description, double result)
        {
            Console.WriteLine($"\n>>> Результат ({description}): {result:F2}");
        }

        // Пауза перед поверненням до меню
        public static void WaitForKey()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу, щоб продовжити...");
            Console.ReadKey();
        }
    }

    // =========================================================================
    // 6. ГОЛОВНИЙ КЛАС ПРОГРАМИ З ЄДИНИМ МЕНЮ (Високий рівень)
    // =========================================================================
    class Program
    {
        // Спільний менеджер історії для всіх модулів
        static readonly HistoryManager History = new HistoryManager();

        static void Main(string[] args)
        {
            // Налаштування кодування UTF-8 для коректного відображення українських літер
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            bool isRunning = true;

            // Головний цикл програми — дозволяє виконувати багато операцій підряд
            while (isRunning)
            {
                Console.Clear();
                UserInterface.PrintHeader("ГОЛОВНЕ МЕНЮ — ЛАБОРАТОРНА РОБОТА №2");
                Console.WriteLine("1. Аналізатор тексту");
                Console.WriteLine("2. Конвертер одиниць вимірювання");
                Console.WriteLine("3. Калькулятор");
                Console.WriteLine("4. Переглянути історію результатів");
                Console.WriteLine("5. Зберегти історію у файл (.txt)");
                Console.WriteLine("0. Вихід з програми");

                int choice = UserInterface.GetMenuChoice(0, 5);

                switch (choice)
                {
                    case 1:
                        RunTextAnalyzer();
                        break;
                    case 2:
                        RunUnitConverter();
                        break;
                    case 3:
                        RunCalculator();
                        break;
                    case 4:
                        History.ShowHistory();
                        UserInterface.WaitForKey();
                        break;
                    case 5:
                        History.SaveToFile();
                        UserInterface.WaitForKey();
                        break;
                    case 0:
                        isRunning = false;
                        Console.WriteLine("Завершення роботи програми...");
                        break;
                }
            }
        }

        // Модуль 1: Робота з аналізатором тексту
        static void RunTextAnalyzer()
        {
            UserInterface.PrintHeader("АНАЛІЗАТОР ТЕКСТУ");
            Console.Write("Введіть текст для аналізу: ");
            string text = Console.ReadLine();

            TextProcessor processor = new TextProcessor(text);

            int length = processor.CalculateLength();
            string upper = processor.ConvertToUpperCase();
            int words = processor.CountWords();
            int sentences = processor.CountSentences();
            string reversed = processor.ReverseText();
            var (vowels, consonants) = processor.CountVowelsAndConsonants();

            Console.WriteLine("\n--- Результати аналізу ---");
            Console.WriteLine($"Загальна кількість символів : {length}");
            Console.WriteLine($"Кількість слів              : {words}");
            Console.WriteLine($"Кількість речень            : {sentences}");
            Console.WriteLine($"Голосних літер              : {vowels}");
            Console.WriteLine($"Приголосних літер           : {consonants}");
            Console.WriteLine($"Верхній регістр             : {upper}");
            Console.WriteLine($"У зворотному порядку        : {reversed}");

            // Збереження результату в історію
            History.AddRecord("Текст", $"\"{text}\" -> Символів: {length}, Слів: {words}, Речень: {sentences}, Голосних: {vowels}, Приголосних: {consonants}");
            UserInterface.WaitForKey();
        }

        // Модуль 2: Робота з конвертером одиниць
        static void RunUnitConverter()
        {
            TemperatureConverter tempConverter = new TemperatureConverter();
            LengthConverter lengthConverter = new LengthConverter();
            WeightConverter weightConverter = new WeightConverter();

            bool inConverter = true;
            while (inConverter)
            {
                UserInterface.PrintHeader("КОНВЕРТЕР ОДИНИЦЬ ВИМІРЮВАННЯ");
                Console.WriteLine("1. Температура (Цельсій -> Фаренгейт, Кельвін)");
                Console.WriteLine("2. Температура (Фаренгейт -> Цельсій, Кельвін)");
                Console.WriteLine("3. Температура (Кельвін -> Цельсій, Фаренгейт)");
                Console.WriteLine("4. Довжина (Метри -> Фути, Кілометри, Милі)");
                Console.WriteLine("5. Довжина (Сантиметри <-> Дюйми)");
                Console.WriteLine("6. Маса (Кілограми <-> Фунти)");
                Console.WriteLine("0. Повернутися до головного меню");

                int choice = UserInterface.GetMenuChoice(0, 6);
                string logEntry = string.Empty;

                switch (choice)
                {
                    case 1:
                        double c = UserInterface.GetOperand("температуру в °C");
                        double f = tempConverter.CelsiusToFahrenheit(c);
                        double k = tempConverter.CelsiusToKelvin(c);
                        logEntry = $"{c:F2}°C = {f:F2}°F = {k:F2}K";
                        Console.WriteLine($"\n>>> {logEntry}");
                        break;

                    case 2:
                        double fIn = UserInterface.GetOperand("температуру в °F");
                        double cOut = tempConverter.FahrenheitToCelsius(fIn);
                        double kOut = tempConverter.FahrenheitToKelvin(fIn);
                        logEntry = $"{fIn:F2}°F = {cOut:F2}°C = {kOut:F2}K";
                        Console.WriteLine($"\n>>> {logEntry}");
                        break;

                    case 3:
                        double kIn = UserInterface.GetOperand("температуру в K");
                        double cFromK = tempConverter.KelvinToCelsius(kIn);
                        double fFromK = tempConverter.KelvinToFahrenheit(kIn);
                        logEntry = $"{kIn:F2}K = {cFromK:F2}°C = {fFromK:F2}°F";
                        Console.WriteLine($"\n>>> {logEntry}");
                        break;

                    case 4:
                        double m = UserInterface.GetOperand("довжину в метрах");
                        double ft = lengthConverter.MetersToFeet(m);
                        double km = m / 1000.0;
                        double mi = lengthConverter.KilometersToMiles(km);
                        logEntry = $"{m:F2} м = {ft:F2} футів | {km:F4} км = {mi:F4} миль";
                        Console.WriteLine($"\n>>> {logEntry}");
                        break;

                    case 5:
                        double cm = UserInterface.GetOperand("довжину в сантиметрах");
                        double inches = lengthConverter.CentimetersToInches(cm);
                        logEntry = $"{cm:F2} см = {inches:F2} дюймів";
                        Console.WriteLine($"\n>>> {logEntry}");
                        break;

                    case 6:
                        double kg = UserInterface.GetOperand("масу в кілограмах");
                        double lbs = weightConverter.KilogramsToPounds(kg);
                        logEntry = $"{kg:F2} кг = {lbs:F2} фунтів";
                        Console.WriteLine($"\n>>> {logEntry}");
                        break;

                    case 0:
                        inConverter = false;
                        continue;
                }

                History.AddRecord("Конвертер", logEntry);
                UserInterface.WaitForKey();
            }
        }

        // Модуль 3: Робота з калькулятором
        static void RunCalculator()
        {
            Calculator calc = new Calculator();
            bool inCalculator = true;

            while (inCalculator)
            {
                UserInterface.PrintHeader("КАЛЬКУЛЯТОР");
                Console.WriteLine("1. Додавання (+)");
                Console.WriteLine("2. Віднімання (-)");
                Console.WriteLine("3. Множення (*)");
                Console.WriteLine("4. Ділення (/)");
                Console.WriteLine("5. Остача від ділення (%)");
                Console.WriteLine("6. Піднесення до степеня (^)");
                Console.WriteLine("7. Квадратний корінь (√)");
                Console.WriteLine("8. Відсоток від числа");
                Console.WriteLine("0. Повернутися до головного меню");

                int choice = UserInterface.GetMenuChoice(0, 8);
                if (choice == 0)
                {
                    inCalculator = false;
                    continue;
                }

                try
                {
                    double a = UserInterface.GetOperand("перше число");
                    double result = 0;
                    string expression = string.Empty;

                    // Для квадратного кореня потрібен лише один операнд
                    if (choice == 7)
                    {
                        result = calc.SquareRoot(a);
                        expression = $"√{a} = {result:F2}";
                        UserInterface.ShowResult("√", result);
                    }
                    else
                    {
                        double b = UserInterface.GetOperand(choice == 8 ? "відсоток (%)" : "друге число");

                        switch (choice)
                        {
                            case 1:
                                result = calc.Add(a, b);
                                expression = $"{a} + {b} = {result:F2}";
                                break;
                            case 2:
                                result = calc.Subtract(a, b);
                                expression = $"{a} - {b} = {result:F2}";
                                break;
                            case 3:
                                result = calc.Multiply(a, b);
                                expression = $"{a} * {b} = {result:F2}";
                                break;
                            case 4:
                                result = calc.Divide(a, b);
                                expression = $"{a} / {b} = {result:F2}";
                                break;
                            case 5:
                                result = calc.Modulus(a, b);
                                expression = $"{a} % {b} = {result:F2}";
                                break;
                            case 6:
                                result = calc.Power(a, b);
                                expression = $"{a} ^ {b} = {result:F2}";
                                break;
                            case 8:
                                result = calc.Percentage(a, b);
                                expression = $"{b}% від {a} = {result:F2}";
                                break;
                        }
                        UserInterface.ShowResult(expression, result);
                    }

                    History.AddRecord("Калькулятор", expression);
                }
                catch (Exception ex)
                {
                    // Перехоплення помилок ділення на нуль або кореня з від'ємного числа
                    Console.WriteLine($"\nПомилка обчислення: {ex.Message}");
                }

                UserInterface.WaitForKey();
            }
        }
    }
}