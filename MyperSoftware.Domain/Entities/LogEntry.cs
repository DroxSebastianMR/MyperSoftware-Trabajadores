using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyperSoftware.Domain.Entities
{
    public class LogEntry
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Now;
        public string Nivel { get; set; } = "INFO";
        public string Mensaje { get; set; } = string.Empty;
        public string? Detalle { get; set; }
        public string? Usuario { get; set; }
        public string? Origen { get; set; }
    }
}
