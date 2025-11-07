using MyperSoftware.Application.Interfaces;
using MyperSoftware.Data.Models;
using MyperSoftware.Infrastructure.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MyperSoftware.Application.Services
{
    public class TrabajadorService : ITrabajadorService
    {
        private readonly ITrabajadorRepository _repository;

        public TrabajadorService(ITrabajadorRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Trabajadores>> ListarAsync()
            => await _repository.ListarPorProcedimientoAsync();

        public async Task RegistrarAsync(Trabajadores t)
            => await _repository.AddAsync(t);

        public async Task ActualizarAsync(Trabajadores t)
            => await _repository.UpdateAsync(t);

        public async Task EliminarAsync(Trabajadores t)
            => await _repository.DeleteAsync(t);
    }
}
