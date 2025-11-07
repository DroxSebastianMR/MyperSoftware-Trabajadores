using MyperSoftware.Data.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MyperSoftware.Application.Interfaces
{
    public interface ITrabajadorService
    {
        Task<IEnumerable<Trabajadores>> ListarAsync();
        Task RegistrarAsync(Trabajadores t);
        Task ActualizarAsync(Trabajadores t);
        Task EliminarAsync(Trabajadores t);
    }
}
