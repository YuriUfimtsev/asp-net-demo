using Microsoft.Extensions.DependencyInjection;

namespace Helpdesk;

public static class ConstructorDemo
{
    public static void Run()
    {
        DeadlineDemo.Run();

        var constructor = typeof(ReplyDeadline).GetConstructors().Single();
        var parameter = constructor.GetParameters().Single();
        var instances = new Dictionary<Type, object> { [typeof(IClock)] = new SystemClock() };
        var fromConstructor = constructor.Invoke([instances[parameter.ParameterType]]);
        Console.WriteLine($"Параметр конструктора: {parameter.ParameterType.Name}");
        Console.WriteLine($"Через рефлексию: {fromConstructor.GetType().Name}");

        var services = new ServiceCollection();
        services.AddSingleton<IClock, SystemClock>();
        services.AddTransient<ReplyDeadline>();
        using var provider = services.BuildServiceProvider();
        var rule = provider.GetRequiredService<ReplyDeadline>();
        Console.WriteLine($"Через контейнер: {rule.GetType().Name}");
    }
}
