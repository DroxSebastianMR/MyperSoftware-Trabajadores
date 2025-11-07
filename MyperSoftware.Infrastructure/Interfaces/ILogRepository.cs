using MyperSoftware.Domain.Entities;
using System.Threading.Tasks;

namespace MyperSoftware.Infrastructure.Interfaces
{
    public interface ILogRepository
    {
        Task RegistrarAsync(LogEntry log);
    }
}
