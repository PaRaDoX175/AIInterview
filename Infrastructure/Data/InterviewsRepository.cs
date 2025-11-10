
using System.Text.Json;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

public class InterviewsRepository : IInterviewsRepository
{
    private readonly AppDbContext _context;

    public InterviewsRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PassedInterview> GetById(Guid id)
    {
        var entity = await _context.PassedInterviews.FindAsync(id) ?? throw new KeyNotFoundException();
        return entity;
    }

    public async Task<List<PassedInterview>> GetListForUser(string userId)
    {
        return await _context.PassedInterviews.Where(x => x.UserId == userId).ToListAsync();
    }

    public async Task<List<PassedInterview>> GetWholeList()
    {
        return await _context.PassedInterviews.ToListAsync();
    }

    public async Task Add(PassedInterview interview)
    {
        await _context.PassedInterviews.AddAsync(interview);
        await _context.SaveChangesAsync();
    }

    public async Task Update(PassedInterview interview)
    {
        _context.Attach(interview);
        _context.Entry(interview).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }


}