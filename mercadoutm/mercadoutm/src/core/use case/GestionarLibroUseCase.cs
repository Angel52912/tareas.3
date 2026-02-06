using System;
using System.Collections.Generic;
using System.Linq;
using mercadoutm.src.core.entities;

namespace mercadoutm.src.core.use_case
{
    public class GestionarLibroUseCase
    {
        private List<Libro> _libros;

        public GestionarLibroUseCase(List<Libro> libros)
        {
            _libros = libros ?? new List<Libro>();
        }

        // Consultar todos los libros.
        public List<Libro> ConsultarTodosLosLibros()
        {
            return _libros;
        }

        // Consultar libros de género 'Ci-fi'.
        public List<Libro> ConsultarLibrosPorGenero(string genero)
        {
            return _libros.Where(l => l.Genero.Equals(genero, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        // Consultar libros cuyo nombre contenga 'álgebra'.
        public List<Libro> ConsultarLibrosPorNombreContiene(string texto)
        {
            return _libros.Where(l => l.Nombre.Contains(texto, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        // Consultar libros escritos por autores franceses.
        public List<Libro> ConsultarLibrosPorAutoresFranceses()
        {
            return _libros.Where(l => l.Autores != null && l.Autores.Any(a => a.Pais.Equals("Francia", StringComparison.OrdinalIgnoreCase))).ToList();
        }

        // Consultar autores que hayan escrito libros de 'Romance'.
        public List<Autor> ConsultarAutoresPorLibrosDeGenero(string genero)
        {
            return _libros
                .Where(l => l.Genero.Equals(genero, StringComparison.OrdinalIgnoreCase))
                .SelectMany(l => l.Autores)
                .Distinct()
                .ToList();
        }
    }
}