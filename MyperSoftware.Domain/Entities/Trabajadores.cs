using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyperSoftware.Data.Models;

public partial class Trabajadores
{
    [Key]
    public int Id { get; set; }

    [StringLength(100)]
    public string Nombres { get; set; } = null!;

    [StringLength(100)]
    public string Apellidos { get; set; } = null!;

    [StringLength(50)]
    public string TipoDocumento { get; set; } = null!;

    [StringLength(20)]
    public string NumeroDocumento { get; set; } = null!;

    [StringLength(10)]
    public string Sexo { get; set; } = null!;

    public DateOnly FechaNacimiento { get; set; }

    public string? Foto { get; set; }

    [StringLength(200)]
    public string Direccion { get; set; } = null!;
}
