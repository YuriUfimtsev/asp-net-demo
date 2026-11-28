namespace Helpdesk;

public static class DeadlineDemo
{
    public static void Run()
    {
        var openedAt = new DateTimeOffset(2026, 11, 1, 12, 0, 0, TimeSpan.Zero);
        var live = new ReplyDeadline(new SystemClock());
        Console.WriteLine($"Часы сервера: {live.HasExpired(openedAt)}");

        foreach (var elapsed in new[] { TimeSpan.FromHours(24) - TimeSpan.FromSeconds(1), TimeSpan.FromHours(24) })
        {
            var policy = new ReplyDeadline(new FixedClock(openedAt + elapsed));
            Console.WriteLine($"{elapsed}: {policy.HasExpired(openedAt)}");
        }
    }
}

public interface IClock
{
    DateTimeOffset Now { get; }
}

public sealed class SystemClock : IClock
{
    public DateTimeOffset Now => DateTimeOffset.UtcNow;
}

public sealed class FixedClock(DateTimeOffset now) : IClock
{
    public DateTimeOffset Now => now;
}

public sealed class ReplyDeadline(IClock clock)
{
    public bool HasExpired(DateTimeOffset openedAt) =>
        clock.Now - openedAt >= TimeSpan.FromHours(24);
}
