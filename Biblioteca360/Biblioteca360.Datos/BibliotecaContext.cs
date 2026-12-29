using Biblioteca360.Core;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca360.Datos
{
    public class BibliotecaContext : DbContext
    {
        public DbSet<Libro> Libros => Set<Libro>();
        public DbSet<Socio> Socios => Set<Socio>();
        public DbSet<Prestamo> Prestamos => Set<Prestamo>();

        //public static string RutaBaseDatos => Path.Combine(
        //    Environment.GetFolderPath(
        //        Environment.SpecialFolder.LocalApplicationData),
        //    "Biblioteca360", "biblioteca.db");

        public BibliotecaContext()
        {
        }

        public BibliotecaContext(
            DbContextOptions<BibliotecaContext> options)
            : base(options)
        {
        }

        public static string RutaBaseDatos
        {
            get
            {
                var ruta = Environment.GetEnvironmentVariable(
                    "Biblioteca__RutaDatos");

                if (!string.IsNullOrWhiteSpace(ruta))
                {
                    return Path.GetFullPath(ruta);
                }

                return Path.Combine(
                    Environment.GetFolderPath(
                        Environment.SpecialFolder.LocalApplicationData),
                    "Biblioteca360",
                    "biblioteca.db");
            }
        }

        //protected override void OnConfiguring(
        //    DbContextOptionsBuilder options)
        //{
        //    Directory.CreateDirectory(
        //        Path.GetDirectoryName(RutaBaseDatos)!);

        //    options.UseSqlite(
        //        $"Data Source={RutaBaseDatos};Foreign Keys=True");
        //}

        protected override void OnConfiguring(
    DbContextOptionsBuilder options)
        {
            if (options.IsConfigured)
            {
                return;
            }

            Directory.CreateDirectory(
                Path.GetDirectoryName(RutaBaseDatos)!);

            options.UseSqlite(
                $"Data Source={RutaBaseDatos};Foreign Keys=True");
        }

        protected override void OnModelCreating(ModelBuilder m)
        {
            m.Entity<Prestamo>().HasOne(p => p.Libro)
                .WithMany().HasForeignKey(p => p.LibroId)
                .OnDelete(DeleteBehavior.Restrict);

            m.Entity<Prestamo>().HasOne(p => p.Socio)
                .WithMany().HasForeignKey(p => p.SocioId)
                .OnDelete(DeleteBehavior.Restrict);

            //m.Entity<Prestamo>().HasIndex(p => p.LibroId)
            //    .IsUnique()
            //    .HasFilter("\"FechaDevolucion\" IS NULL");

            m.Entity<Prestamo>().HasIndex(p => p.LibroId)
                .IsUnique()
                .HasFilter(
                    Database.IsSqlServer()
                        ? "[FechaDevolucion] IS NULL"
                        : "\"FechaDevolucion\" IS NULL");
        }

    }

}
