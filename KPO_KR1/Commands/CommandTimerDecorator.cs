namespace KPO_KR1.Commands;

public class CommandTimerDecorator : ICommand
{
    private readonly ICommand _command;
        
    public CommandTimerDecorator(ICommand cmd)
    {
        _command = cmd;
    }
        
    public object Execute()
    {
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        var result = _command.Execute();
        stopwatch.Stop();
        Console.WriteLine($"Команда выполнена за {stopwatch.Elapsed.TotalSeconds:F4} секунд.");
        return result;
    }
}