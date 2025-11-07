using MyperSoftware.Application.Interfaces;
using MyperSoftware.Domain.Entities;
using MyperSoftware.Infrastructure.Interfaces;
using System;
using System.Threading.Tasks;

namespace MyperSoftware.Application.Services
{
    public class LogService : ILogService
    {
        private readonly ILogRepository _repository;

        public LogService(ILogRepository repository)
        {
            _repository = repository;
        }

        public async Task Info(string mensaje, string? usuario = null, string? origen = null)
        {
            await Registrar("INFO", mensaje, null, usuario, origen);
        }

        public async Task Error(string mensaje, string? detalle = null, string? usuario = null, string? origen = null)
        {
            await Registrar("ERROR", mensaje, detalle, usuario, origen);
        }

        private async Task Registrar(string nivel, string mensaje, string? detalle, string? usuario, string? origen)
        {
            var log = new LogEntry
            {
                Fecha = DateTime.Now,
                Nivel = nivel,
                Mensaje = mensaje,
                Detalle = detalle,
                Usuario = usuario,
                Origen = origen
            };

            await _repository.RegistrarAsync(log);
        }
    }
}
