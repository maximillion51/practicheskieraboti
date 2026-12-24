namespace PR_10
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.Title = "Практическая работа № 10";
            Console.BackgroundColor = ConsoleColor.Yellow;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Clear();
            string answer;

            // Внешний цикл для многократного выполнения программы без повторного запуска
            do
            {
                Console.Clear();
                Console.WriteLine("Здравствуйте!");
                Console.WriteLine("=== Практическая работа № 10 (Вариант 1) ===\n");

                try
                {
                    // Объявление размеров массива по заданию (5 строк, 4 столбца)
                    const uint row = 5;
                    const uint col = 4;
                    int[,] array = new int[row, col];
                    bool error = false;

                    // Выбор способа заполнения массива
                    Console.WriteLine("Выберите способ заполнения массива:");
                    Console.WriteLine("1 - Ввод с клавиатуры");
                    Console.WriteLine("2 - Случайными числами (Random)");
                    Console.Write("Ваш выбор: ");
                    int choice = Convert.ToInt32(Console.ReadLine());

                    if (choice == 1)
                    {

                        Console.WriteLine("\nВведите элементы массива:");
                        for (int i = 0; i < array.GetLength(0); i++)
                        {
                            for (int j = 0; j < array.GetLength(1); j++)
                            {
                                error = false;
                                Console.Write($"Введите [{i},{j}] элемент массива: ");
                                string element = Console.ReadLine();
                                error = int.TryParse(element, out array[i, j]);

                                if (!error)
                                {
                                    Console.ForegroundColor = ConsoleColor.Red;
                                    Console.WriteLine("Некорректное значение! Повторите ввод.");
                                    Console.ForegroundColor = ConsoleColor.Black;
                                    j--; // шаг назад для повторного ввода этой же ячейки
                                }
                            }
                        }
                    }
                    else if (choice == 2)
                    {

                        Random rnd = new Random();
                        Console.Write("\nВведите левую границу диапазона, a: ");
                        int left = Int32.Parse(Console.ReadLine());
                        Console.Write("Введите правую границу диапазона, b: ");
                        int right = Int32.Parse(Console.ReadLine());

                        for (int i = 0; i < array.GetLength(0); i++)
                        {
                            for (int j = 0; j < array.GetLength(1); j++)
                            {
                                array[i, j] = rnd.Next(left, right + 1);
                            }
                        }
                    }
                    else
                    {
                        throw new Exception("Выбран неверный пункт меню!");
                    }

                    // Поиск наибольшего элемента и номера строки
                    int max = array[0, 0];
                    int maxRow = 0;

                    for (int i = 0; i < array.GetLength(0); i++)
                    {
                        for (int j = 0; j < array.GetLength(1); j++)
                        {
                            if (array[i, j] > max)
                            {
                                max = array[i, j];
                                maxRow = i;
                            }
                        }
                    }

                    // Вывод результирующего массива на экран с выделением максимума цветом
                    Console.WriteLine("\nРезультирующий массив (5x4):");
                    for (int i = 0; i < array.GetLength(0); i++)
                    {
                        for (int j = 0; j < array.GetLength(1); j++)
                        {
                            if (array[i, j] == max)
                            {
                                // Выделяем найденный наибольший элемент красным цветом
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.Write(array[i, j] + "\t");
                                Console.ForegroundColor = ConsoleColor.Black;
                            }
                            else
                            {
                                Console.Write(array[i, j] + "\t");
                            }
                        }
                        Console.WriteLine();
                    }

                    // Вывод итогового ответа
                    Console.WriteLine($"\nНаибольший элемент: {max}");
                    Console.WriteLine($"Номер строки с наибольшим элементом: {maxRow} (строка № {maxRow + 1})");
                }
                catch (IndexOutOfRangeException iOOREx)
                {
                    // Обработка производного исключения
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Что-то пошло не так. ({iOOREx.Message})");
                    Console.ForegroundColor = ConsoleColor.Black;
                }
                catch (Exception ex)
                {
                    
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Что-то пошло не так. ({ex.Message})");
                    Console.ForegroundColor = ConsoleColor.Black;
                }

                d
                Console.Write("\nХотите повторить выполнение программы? (y/n): ");
                answer = Console.ReadLine();

            } while (answer == "y" || answer == "да" || answer == "Y" || answer == "ДА");
        }
    }
}