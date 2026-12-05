namespace KPO_KR1.Domain;

public class Operation
{
    public string Id { get; }
    public string Type { get; }
    private string BankAccountId { get; }
    public double Amount { get; }
    public DateTime Date { get; }
    private string Description { get; }
    public string CategoryId { get; }
        
    public Operation(string id, string type, string bankAccountId, double amount, DateTime date, string categoryId, string description = "")
    {
        Id = id;
        Type = type;
        BankAccountId = bankAccountId;
        Amount = amount;
        Date = date;
        CategoryId = categoryId;
        Description = description;
    }
        
    public override string ToString()
    {
        return $"[Operation] Id: {Id}, Type: {Type}, AccountId: {BankAccountId}, Amount: {Amount}, Date: {Date.ToShortDateString()}, CategoryId: {CategoryId}, Description: {Description}";
    }
}