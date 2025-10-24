Console.WriteLine("StartApp");
var task1 = Task1();
var task2 = Task2();
var task3 = Task3();
var tasks = new[] { task1, task2, task3 };

try
{
    await Task.WhenAll(tasks);
}
catch
{
    var exceptions = tasks
        .Where(t => t is { IsFaulted: true, Exception: not null })
        .Select(t => t.Exception!)
        .ToList();

    foreach (var ex in exceptions)
    {
        Console.WriteLine($"Ошибка: {ex.GetType().Name} - {ex.Message}");
    }

    if (exceptions.Count > 0) throw new AggregateException(exceptions);
}

Console.WriteLine("Finish");
return;

async Task Task1()
{
    Console.WriteLine("Task1 start");
    await Task.Delay(1000);
    throw new InvalidOperationException("Task1 err");
    Console.WriteLine("Task1 end");
}

async Task Task2()
{
    Console.WriteLine("Task2 start");
    await Task.Delay(5000);
    throw new InvalidOperationException("Task2 err");
    Console.WriteLine("Task2 end");
}

async Task Task3()
{
    Console.WriteLine("Task3 start");
    await Task.Delay(500);
    Console.WriteLine("Task3 end");
}