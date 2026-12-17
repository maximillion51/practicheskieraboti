//******************************************************************
//* Практическая работа № 16 (Вариант 1 — Упрощенный вариант)      *
//* Задание: Описать класс «Вычислительное устройство».            *
//* Реализовать методы ввода с клавиатуры, вывода на экран и один  *
//* расчетный метод на выбор.                                      *
//******************************************************************
using System;

namespace PR_16
{
    // Класс «Вычислительное устройство»
    class ComputingDevice
    {
        // 1. Закрытые поля класса
        private string model;       // название модели
        private double frequency;   // частота процессора (ГГц)
        private int ram;            // объем оперативной памяти (ГБ)

        // 2. Публичные свойства для доступа к полям
        public string Model
        {
            get { return model; }
            set { model = value; }
        }

        public double Frequency
        {
            get { return frequency; }
            set { frequency = value; }
        }

        public int Ram
        {
            get { return ram; }
            set { ram = value; }
        }

        // 3. Конструктор с параметрами=
        public ComputingDevice(string model, double frequency, int ram)
        {
            this.model = model;
            this.frequency = frequency;
            this.ram = ram;
        }

        // 4. Метод ввода данных с клавиатуры
        public void InputInfo()
        {
            Console.Write("Введите модель устройства: ");
            Model = Console.ReadLine();

            Console.Write("Введите частоту процессора (ГГц): ");
            Frequency = Convert.ToDouble(Console.ReadLine());

            Console.Write("Введите объем памяти ОЗУ (ГБ): ");
            Ram = Convert.ToInt32(Console.ReadLine());
        }

        // 5. Расчетный метод на выбор (считает мощность устройства в баллах)
        public double CalcPower()
        {
            return Frequency * Ram * 10;
        }

        // 6. Метод вывода информации на экран
        public void PrintInfo()
        {
            Console.WriteLine("\n--- Информация об устройстве ---");
            Console.WriteLine($"Модель: {Model}");
            Console.WriteLine($"Частота процессора: {Frequency} ГГц");
            Console.WriteLine($"Оперативная память: {Ram} ГБ");
            Console.WriteLine($"Общая мощность устройства: {CalcPower()} баллов");
        }
    }

    internal class Program
    {
        // Функция обработки ошибок
        static void HandleError(Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\nОшибка ввода: {ex.Message}");
            Console.ForegroundColor = ConsoleColor.Black;
        }

        static void Main(string[] args)
        {
            // Оформление консоли
            Console.Title = "Практическая работа № 16";
            Console.BackgroundColor = ConsoleColor.Yellow;
            Console.ForegroundColor = ConsoleColor.Black;

            string answer;

            // Цикл для многократного выполнения программы
            do
            {
                Console.Clear();
                Console.WriteLine("=== Практическая работа № 16 (Вариант 1) ===\n");

                try
                {
                    // Создаем объект класса через конструктор
                    ComputingDevice pc = new ComputingDevice("ПК", 2.0, 4);

                    // Вводим данные с клавиатуры
                    pc.InputInfo();

                    // Выводим результат на экран
                    pc.PrintInfo();
                }
                catch (FormatException fEx)
                {
                    HandleError(fEx);
                }
                catch (Exception ex)
                {
                    HandleError(ex);
                }

                Console.Write("\nХотите повторить программу? (y/n): ");
                answer = Console.ReadLine();

            } while (answer == "y" || answer == "да");
        }
    }
}