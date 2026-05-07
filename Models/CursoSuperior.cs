using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SistemaDeCursos.Models
{
    public class CursoSuperior : Curso
    {
        public CursoSuperior(string nomeConstrutor, int horasConstrutor) : base(nomeConstrutor, horasConstrutor)
        {
        }

        public override double CalcularPreco()
        {
            return horas * 40;
        }
    }
}