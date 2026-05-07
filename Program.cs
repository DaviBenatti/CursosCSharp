namespace SistemaDeCursos.Models;

class Program
{
    static void Main(string[] args)
    {
        List<Curso> cursos = new List<Curso>
        {
            new CursoTecnico("Desenvolvimento de Sistemas", 360),
            new CursoSuperior("Cybersegurança", 500)
        };

        foreach(var curso in cursos)
        {
            curso.ExibirResumo();
        }
    }
}
