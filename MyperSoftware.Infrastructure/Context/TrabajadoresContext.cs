using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using MyperSoftware.Data.Models;
using MyperSoftware.Domain.Entities;

namespace MyperSoftware.Infrastructure.Context;

public partial class TrabajadoresContext : DbContext
{
    public TrabajadoresContext()
    {

    }

    public TrabajadoresContext(DbContextOptions<TrabajadoresContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Trabajadores> Trabajadores { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-MQUCFV3;Database=TrabajadoresPrueba;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Trabajadores>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Trabajad__3214EC0710FA6A3C");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
