using KPO_KR1.Domain;

namespace KPO_KR1.Factories
{
    public static class DomainFactory
    {
        public static BankAccount CreateBankAccount(string ownerName, double initialBalance = 0.0)
        {
            return new BankAccount(Guid.NewGuid().ToString(), ownerName, initialBalance);
        }
        
        public static Category CreateCategory(string type, string name)
        {
            var lowerType = type.ToLower();
            if(lowerType != "income" && lowerType != "expense")
                throw new ArgumentException("Тип категории должен быть 'income' или 'expense'");
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Название категории не может быть пустым.");
            return new Category(Guid.NewGuid().ToString(), name, lowerType);
        }
        
        public static Operation CreateOperation(string type, string bankAccountId, double amount, DateTime date, string categoryId, string description = "")
        {
            var lowerType = type.ToLower();
            if(amount < 0)
                throw new ArgumentException("Сумма операции не может быть отрицательной");
            if(lowerType != "income" && lowerType != "expense")
                throw new ArgumentException("Тип операции должен быть 'income' или 'expense'");
            return new Operation(Guid.NewGuid().ToString(), lowerType, bankAccountId, amount, date, categoryId, description);
        }
    }
}