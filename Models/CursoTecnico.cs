using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SistemaDeCursos.Models
{
    public class CursoTecnico : Curso
    {
        public CursoTecnico(string nomeConstrutor, int horasConstrutor) : base(nomeConstrutor, horasConstrutor)
        {
        }

        // Sobrescrevendo a informação do método abstrato
        public override double CalcularPreco()
        {
            return horas * 20; // Valor por hora
        }
    }
}