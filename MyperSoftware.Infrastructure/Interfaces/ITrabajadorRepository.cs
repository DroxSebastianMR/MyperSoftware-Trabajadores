using MyperSoftware.Data.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MyperSoftware.Infrastructure.Interfaces
{
    public interface ITrabajadorRepository : IRepositoryBase<Trabajadores>
    {
        Task<IEnumerable<Trabajadores>> ListarPorProcedimientoAsync();
    }
}
