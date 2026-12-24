using System;

namespace PR_11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Console.Title = "Практическая работа № 11";
            Console.BackgroundColor = ConsoleColor.Yellow;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Clear();

            string answer;

           
            do
            {
                Console.Clear();
                Console.WriteLine("Здравствуйте!");
                Console.WriteLine("=== Практическая работа № 11 (Вариант 1) ===\n");

                try
                {
                    
                    Console.Write("Введите, пожалуйста, строку: ");
                    string text = Console.ReadLine();

                    
                    if (String.IsNullOrEmpty(text))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Строка пустая, вы ничего не ввели!");
                        Console.ForegroundColor = ConsoleColor.Black;
                    }
                    else
                    {
                        // Преобразование строки в массив символов 
                        char[] s2 = text.ToCharArray();
                        int count = 0; 

                        
                        for (int i = 0; i < s2.Length; i++)
                        {
                            if (s2[i] == '*')
                            {
                                s2[i] = '!';
                                count++;
                            }
                        }

                        
                        string result = new String(s2);

                        
                        Console.WriteLine($"\nРезультирующая строка: {result}");
                        Console.WriteLine($"Количество заменённых символов '*': {count}");
                    }
                }
                catch (Exception ex)
                {
                    
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Что-то пошло не так: {ex.Message}");
                    Console.ForegroundColor = ConsoleColor.Black;
                }

                
                Console.Write("\nХотите повторить выполнение программы? (y/n): ");
                answer = Console.ReadLine();

            } while (answer == "y" || answer == "да" || answer == "Y" || answer == "ДА");
        }
    }
}