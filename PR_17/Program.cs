//******************************************************************
//* Практическая работа № 17 (Вариант 1 — Наследование классов)    *
//* Задание: Доработать класс «Вычислительное устройство» из ПР 16 *
//* в иерархию классов: базовый абстрактный класс и наследник      *
//* (Ноутбук) с использованием base, abstract/override,            *
//* конструкторов и деструкторов.                                  *
//******************************************************************
using System;

namespace PR_17
{
    // 1. Базовый абстрактный класс «Вычислительное устройство» (по Листингу 1)
    abstract class ComputingDevice
    {
        // Поля protected — доступны внутри этого класса и в классах-наследниках
        protected string model;
        protected double frequency;
        protected int ram;

        // Конструктор базового класса
        public ComputingDevice(string model, double frequency, int ram)
        {
            this.model = model;
            this.frequency = frequency;
            this.ram = ram;
            Console.WriteLine("--- Сработал конструктор базового класса (Вычислительное устройство) ---");
        }

        // Деструктор базового класса
        ~ComputingDevice()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("--- Сработал деструктор базового класса (Вычислительное устройство) ---");
            Console.ForegroundColor = ConsoleColor.Black;
        }

        // Абстрактный расчетный метод (реализуется в наследнике)
        protected abstract double CalcPower();

        // Общий метод вывода информации на экран (как в Листинге 1)
        public virtual void PrintInfo(string title)
        {
            Console.WriteLine($"\nТип устройства: {title}");
            Console.WriteLine($"Модель: {model}");
            Console.WriteLine($"Частота процессора: {frequency} ГГц");
            Console.WriteLine($"Оперативная память: {ram} ГБ");
            Console.WriteLine($"Общая мощность: {CalcPower()} баллов");
        }
    }

    // 2. Класс-наследник «Ноутбук» (по Листингу 2)
    class Laptop : ComputingDevice
    {
        private int batteryHours; // индивидуальное поле наследника (время работы от батареи)

        // Конструктор наследника вызывает конструктор родителя через : base(...)
        public Laptop(string model, double frequency, int ram, int batteryHours)
            : base(model, frequency, ram)
        {
            this.batteryHours = batteryHours;
        }

        // Деструктор наследника
        ~Laptop()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("--- Сработал деструктор наследника (Ноутбук) ---");
            Console.ForegroundColor = ConsoleColor.Black;
        }

        // Переопределение абстрактного расчетного метода родителя
        protected override double CalcPower()
        {
            // Учитываем частоту, память и автономность ноутбука
            return (frequency * ram * 10) + (batteryHours * 5);
        }

        // Индивидуальный метод наследника для изменения параметров (как Update в Листинге 2)
        public void Update(double newFrequency, int newRam, int newBattery)
        {
            frequency = newFrequency;
            ram = newRam;
            batteryHours = newBattery;
            Console.WriteLine("\n--- Параметры ноутбука обновлены ---");
        }

        // Дополняем вывод информации временем работы батареи
        public override void PrintInfo(string title)
        {
            base.PrintInfo(title); // вызываем вывод из родительского класса
            Console.WriteLine($"Время работы от батареи: {batteryHours} ч.");
        }
    }

    internal class Program
    {
        // Отдельная функция обработки ошибок (требование методички)
        static void HandleError(Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\nОшибка: {ex.Message}");
            Console.ForegroundColor = ConsoleColor.Black;
        }

        static void Main(string[] args)
        {


            // Настройка консоли
            Console.Title = "Практическая работа № 17";
            Console.BackgroundColor = ConsoleColor.Yellow;
            Console.ForegroundColor = ConsoleColor.Black;

            string answer;

            // Цикл многократного выполнения программы
            do
            {
                Console.Clear();
                Console.WriteLine("=== Практическая работа № 17 (Вариант 1) ===\n");

                try
                {
                    // Ввод данных с клавиатуры
                    Console.Write("Введите модель ноутбука: ");
                    string model = Console.ReadLine();

                    Console.Write("Введите частоту процессора (ГГц): ");
                    double freq = Convert.ToDouble(Console.ReadLine());

                    Console.Write("Введите объем памяти ОЗУ (ГБ): ");
                    int ram = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Введите время работы от батареи (часов): ");
                    int battery = Convert.ToInt32(Console.ReadLine());

                    // Создание экземпляра класса-наследника
                    Laptop myLaptop = new Laptop(model, freq, ram, battery);
                    myLaptop.PrintInfo("Ноутбук");

                    // Демонстрация индивидуального метода Update (как в Листинге 4)
                    myLaptop.Update(3.5, 16, 10);
                    myLaptop.PrintInfo("Ноутбук (после апгрейда)");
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
