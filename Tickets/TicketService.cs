using Microsoft.EntityFrameworkCore;

namespace Helpdesk;

public sealed class TicketService(HelpdeskDb db)
{
    public async Task<TicketDto> CreateAsync(string title, CancellationToken ct)
    {
        var ticket = new Ticket { Title = title.Trim() };
        db.Tickets.Add(ticket);
        await db.SaveChangesAsync(ct);
        return new TicketDto(ticket.Id, ticket.Title, ticket.IsClosed);
    }

    public Task<TicketDto?> FindAsync(int id, CancellationToken ct) =>
        ToDtos(db.Tickets.Where(ticket => ticket.Id == id)).SingleOrDefaultAsync(ct);

    public Task<List<TicketDto>> ListAsync(int take, CancellationToken ct) =>
        ToDtos(db.Tickets.OrderByDescending(ticket => ticket.Id).Take(take)).ToListAsync(ct);

    private static IQueryable<TicketDto> ToDtos(IQueryable<Ticket> query) =>
        query.Select(t => new TicketDto(t.Id, t.Title, t.IsClosed));
}
