//******************************************************************
//* Практическая работа № 14                                       *
//* Задание: Описать структуру «Банковские операции» (счет         *
//* плательщика, счет получателя, сумма в рублях, процент).        *
//* Ввести массив из n структур. Вывести сумму, снятую со счета    *
//* плательщика с учетом процента (или сообщить, что счет не найден).*
//******************************************************************
using System;

namespace PR_14
{
    // Описание структуры «Банковские операции»
    struct BankOperation
    {
        private string payerAccount;      // расчетный счет плательщика
        private string recipientAccount;  // расчетный счет получателя
        private double amount;            // перечисляемая сумма в рублях
        private double percent;           // процент за операцию перевода

        // Конструктор для заполнения полей структуры
        public BankOperation(string payer, string recipient, double sum, double proc)
        {
            payerAccount = payer;
            recipientAccount = recipient;
            amount = sum;
            percent = proc;
        }

        // Свойство, чтобы узнать счет плательщика при поиске
        public string PayerAccount
        {
            get { return payerAccount; }
        }

        // Метод вывода информации и расчета снятой суммы с учетом процента
        public void ShowWithdrawnSum()
        {
            // Считаем комиссию и итоговую снятую сумму
            double commission = amount * (percent / 100.0);
            double total = amount + commission;

            Console.WriteLine($"\nПолучатель: {recipientAccount}");
            Console.WriteLine($"Сумма перевода: {amount} руб. | Комиссия ({percent}%): {commission:F2} руб.");
            Console.WriteLine($"ИТОГО снято со счета плательщика: {total:F2} руб.");
        }
    }

    internal class Program
    {
        // Простая функция вывода ошибок по требованию методички
        static void HandleError(Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\nОшибка ввода: {ex.Message}");
            Console.ForegroundColor = ConsoleColor.Black;
        }

        static void Main(string[] args)
        {
           
            Console.Title = "Практическая работа № 14";
            Console.BackgroundColor = ConsoleColor.Yellow;
            Console.ForegroundColor = ConsoleColor.Black;

            string answer;

            // Цикл для повторного запуска программы
            do
            {
                Console.Clear();
                Console.WriteLine("=== Практическая работа № 14 (Вариант 1) ===\n");

                try
                {
                    // 1. Ввод количества операций n
                    Console.Write("Введите количество банковских операций (n): ");
                    int n = Convert.ToInt32(Console.ReadLine());

                    // Создаем массив из n структур
                    BankOperation[] operations = new BankOperation[n];

                    // 2. Заполнение массива с клавиатуры
                    for (int i = 0; i < n; i++)
                    {
                        Console.WriteLine($"\nОперация № {i + 1}:");

                        Console.Write("Счет плательщика: ");
                        string payer = Console.ReadLine();

                        Console.Write("Счет получателя: ");
                        string recipient = Console.ReadLine();

                        Console.Write("Перечисляемая сумма (руб.): ");
                        double sum = Convert.ToDouble(Console.ReadLine());

                        Console.Write("Процент за перевод (%): ");
                        double proc = Convert.ToDouble(Console.ReadLine());

                        // Сохраняем данные в ячейку массива
                        operations[i] = new BankOperation(payer, recipient, sum, proc);
                    }

                    // 3. Поиск по счету плательщика


                    Console.Write("\nВведите счет плательщика для поиска: ");
                    string searchAccount = Console.ReadLine();

                    bool found = false; // флаг: нашли счет или нет

                    for (int i = 0; i < n; i++)
                    {
                        if (operations[i].PayerAccount == searchAccount)
                        {
                            operations[i].ShowWithdrawnSum();
                            found = true;
                        }
                    }

                    // Если такой счет не найден
                    if (!found)
                    {
                        Console.ForegroundColor = ConsoleColor.Magenta;
                        Console.WriteLine("\nТакой расчетный счет плательщика не найден!");
                        Console.ForegroundColor = ConsoleColor.Black;
                    }
                }
                catch (Exception ex)
                {
                    HandleError(ex);
                }

                Console.Write("\nПовторить программу? (y/n): ");
                answer = Console.ReadLine();

            } while (answer == "y" || answer == "да");
        }
    }
}