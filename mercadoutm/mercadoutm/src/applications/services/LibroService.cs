using System.Collections.Generic;
using mercadoutm.src.core.entities;
using mercadoutm.src.core.use_case; // New using statement

namespace mercadoutm.src.applications.services
{
    public class LibroService
    {
        private readonly GestionarLibroUseCase _gestionarLibroUseCase; // Dependency on the Use Case

        public LibroService(GestionarLibroUseCase gestionarLibroUseCase) // Constructor accepts Use Case
        {
            _gestionarLibroUseCase = gestionarLibroUseCase;
        }

        // Consultar todos los libros.
        public List<Libro> ConsultarTodosLosLibros()
        {
            return _gestionarLibroUseCase.ConsultarTodosLosLibros();
        }

        // Consultar libros de género 'Ci-fi'.
        public List<Libro> ConsultarLibrosPorGenero(string genero)
        {
            return _gestionarLibroUseCase.ConsultarLibrosPorGenero(genero);
        }

        // Consultar libros cuyo nombre contenga 'álgebra'.
        public List<Libro> ConsultarLibrosPorNombreContiene(string texto)
        {
            return _gestionarLibroUseCase.ConsultarLibrosPorNombreContiene(texto);
        }

        // Consultar libros escritos por autores franceses.
        public List<Libro> ConsultarLibrosPorAutoresFranceses()
        {
            return _gestionarLibroUseCase.ConsultarLibrosPorAutoresFranceses();
        }

        // Consultar autores que hayan escrito libros de 'Romance'.
        public List<Autor> ConsultarAutoresPorLibrosDeGenero(string genero)
        {
            return _gestionarLibroUseCase.ConsultarAutoresPorLibrosDeGenero(genero);
        }
    }
}