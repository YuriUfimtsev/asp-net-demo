using Microsoft.EntityFrameworkCore;

namespace Helpdesk;

public sealed class HelpdeskDb(DbContextOptions<HelpdeskDb> options) : DbContext(options)
{
    public DbSet<Ticket> Tickets => Set<Ticket>();
}

public sealed class Ticket
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public bool IsClosed { get; set; }
}
