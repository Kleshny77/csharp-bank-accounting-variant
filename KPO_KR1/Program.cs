using KPO_KR1.Commands;
using KPO_KR1.DI;

namespace KPO_KR1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var container = new DIContainer();
            while (true)
            {
                Console.WriteLine("\nМеню:");
                Console.WriteLine("1. Создать счёт");
                Console.WriteLine("2. Создать категорию (Введите тип категории (income/expense) и название)");
                Console.WriteLine("3. Выполнить перевод");
                Console.WriteLine("4. Показать аналитику");
                Console.WriteLine("5. Вывести все счета");
                Console.WriteLine("6. Вывести все категории");
                Console.WriteLine("7. Вывести все операции");
                Console.WriteLine("8. Выход");
                Console.Write("Выберите опцию: ");
                
                var choice = Console.ReadLine();
                if (choice == "1")
                {
                    Console.Write("Введите имя владельца счета: ");
                    var ownerName = Console.ReadLine();
                    Console.Write("Введите начальный баланс: ");
                    if (!double.TryParse(Console.ReadLine(), out var balance))
                    {
                        Console.WriteLine("Неверный баланс, устанавливаем 0.0");
                        balance = 0.0;
                    }
                    ICommand cmd = new CreateAccountCommand(container.BankAccountFacade, ownerName, balance);
                    ICommand timedCmd = new CommandTimerDecorator(cmd);
                    timedCmd.Execute();
                }
                else if (choice == "2")
                {
                    Console.Write("Введите тип категории (income/expense): ");
                    var catType = Console.ReadLine();
                    Console.Write("Введите название категории: ");
                    var catName = Console.ReadLine();
                    try
                    {
                        var category = container.CategoryFacade.CreateCategory(catType, catName);
                        Console.WriteLine("Категория создана: " + category);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Ошибка: " + ex.Message);
                    }
                }
                else if (choice == "3")
                {
                    Console.Write("Введите имя отправителя: ");
                    var senderName = Console.ReadLine();
                    Console.Write("Введите имя получателя: ");
                    var receiverName = Console.ReadLine();
                    Console.Write("Введите сумму перевода: ");
                    if (!double.TryParse(Console.ReadLine(), out var transferAmount))
                    {
                        Console.WriteLine("Неверная сумма перевода.");
                        continue;
                    }
                    try
                    {
                        container.OperationFacade.CreateTransfer(senderName, receiverName, transferAmount);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Ошибка при выполнении перевода: " + ex.Message);
                    }
                }
                else if (choice == "4")
                {
                    Console.Write("Введите начальную дату (YYYY-MM-DD): ");
                    if (!DateTime.TryParse(Console.ReadLine(), out var startDate))
                    {
                        Console.WriteLine("Неверный формат даты.");
                        continue;
                    }
                    Console.Write("Введите конечную дату (YYYY-MM-DD): ");
                    if (!DateTime.TryParse(Console.ReadLine(), out var endDate))
                    {
                        Console.WriteLine("Неверный формат даты.");
                        continue;
                    }
                    var diff = container.AnalyticsFacade.CalculateIncomeExpenseDifference(startDate, endDate);
                    Console.WriteLine($"Разница доходов и расходов за период: {diff}");
                    var groups = container.AnalyticsFacade.GroupOperationsByCategory();
                    Console.WriteLine("Операции сгруппированы по категориям:");
                    foreach (var kvp in groups)
                    {
                        Console.WriteLine($"Категория: {kvp.Key}");
                        foreach (var op in kvp.Value)
                        {
                            Console.WriteLine("  " + op);
                        }
                    }
                }
                else if (choice == "5")
                {
                    var accounts = container.BankAccountFacade.ListAccounts();
                    Console.WriteLine("Счета:");
                    foreach (var acc in accounts)
                    {
                        Console.WriteLine(acc);
                    }
                }
                else if (choice == "6")
                {
                    var categories = container.CategoryFacade.ListCategories();
                    Console.WriteLine("Категории:");
                    foreach (var cat in categories)
                    {
                        Console.WriteLine(cat);
                    }
                }
                else if (choice == "7")
                {
                    var operations = container.OperationFacade.ListOperations();
                    Console.WriteLine("Операции:");
                    foreach (var op in operations)
                    {
                        Console.WriteLine(op);
                    }
                }
                else if (choice == "8")
                {
                    Console.WriteLine("Выход из программы.");
                    break;
                }
                else
                {
                    Console.WriteLine("Неверный выбор. Попробуйте снова.");
                }
            }
        }
    }
}