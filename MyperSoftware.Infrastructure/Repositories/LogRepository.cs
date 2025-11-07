using Microsoft.EntityFrameworkCore;
using MyperSoftware.Domain.Entities;
using MyperSoftware.Infrastructure.Context;
using MyperSoftware.Infrastructure.Interfaces;
using System.Threading.Tasks;

namespace MyperSoftware.Infrastructure.Repositories
{
    public class LogRepository : ILogRepository
    {
        private readonly TrabajadoresContext _context;

        public LogRepository(TrabajadoresContext context)
        {
            _context = context;
        }

        public async Task RegistrarAsync(LogEntry log)
        {
            _context.Add(log);
            await _context.SaveChangesAsync();
        }
    }
}
