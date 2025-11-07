using Microsoft.EntityFrameworkCore;
using MyperSoftware.Data.Models;
using MyperSoftware.Infrastructure.Interfaces;
using MyperSoftware.Infrastructure.Context;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MyperSoftware.Infrastructure.Repositories
{
    public class TrabajadorRepository : RepositoryBase<Trabajadores>, ITrabajadorRepository
    {
        public TrabajadorRepository(TrabajadoresContext context) : base(context) { }

        public async Task<IEnumerable<Trabajadores>> ListarPorProcedimientoAsync()
        {
            return await _context.Trabajadores
                .FromSqlRaw("EXEC sp_ListarTrabajadores")
                .ToListAsync();
        }
    }
}
