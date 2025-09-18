using BlazorBiblioteca2.Shared;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace BlazorBiblioteca2.Server.Context
{
    public class LibroDBContext : DbContext
    {
        public LibroDBContext(DbContextOptions<LibroDBContext> options) : base(options) { }
        public DbSet<Libro> Libros => Set<Libro>();
    }
}
