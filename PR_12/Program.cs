using System;

namespace PR_12
{
    internal class Program
    {
        
        static void HandleError(Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine($"Что-то пошло не так. Ошибка: {ex.Message}");
            Console.ForegroundColor = ConsoleColor.Black;
        }

        
        static string InvertLatinCase(string input)
        {
            char[] chars = input.ToCharArray();

            for (int i = 0; i < chars.Length; i++)
            {
                char c = chars[i];

                
                if (c >= 'A' && c <= 'Z')
                {
                    
                    chars[i] = char.ToLower(c);
                }
                
                else if (c >= 'a' && c <= 'z')
                {
                    
                    chars[i] = char.ToUpper(c);
                }
                
            }

            return new string(chars);
        }

        static void Main(string[] args)
        {
            
            Console.Title = "Практическая работа № 12";
            Console.BackgroundColor = ConsoleColor.Yellow;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Clear();

            string answer;

            
            do
            {
                Console.Clear();
                Console.WriteLine("Здравствуйте!");
                Console.WriteLine("=== Практическая работа № 12 (Вариант 1) ===\n");

                try
                {
                    Console.Write("Введите строку для обработки: ");
                    string text = Console.ReadLine();
                    
                    if (string.IsNullOrEmpty(text))
                    {
                        throw new ArgumentException("Строка пустая, вы ничего не ввели!");
                    }

                    
                    string result = InvertLatinCase(text);

                    Console.WriteLine("\n--- Результат выполнения функции ---");
                    Console.WriteLine($"Исходная строка:     {text}");
                    Console.WriteLine($"Преобразованная:     {result}");
                }
                catch (ArgumentException argEx)
                {
                    
                    HandleError(argEx);
                }
                catch (Exception ex)
                {
                    
                    HandleError(ex);
                }

                
                Console.Write("\nХотите повторить выполнение программы? (y/n): ");
                answer = Console.ReadLine();

            } while (answer == "y" || answer == "да" || answer == "Y" || answer == "ДА");
        }
    }
}