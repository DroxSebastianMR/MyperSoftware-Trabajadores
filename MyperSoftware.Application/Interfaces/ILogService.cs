using MyperSoftware.Domain.Entities;
using System.Threading.Tasks;

namespace MyperSoftware.Application.Interfaces
{
    public interface ILogService
    {
        Task Info(string mensaje, string? usuario = null, string? origen = null);
        Task Error(string mensaje, string? detalle = null, string? usuario = null, string? origen = null);
    }
}
