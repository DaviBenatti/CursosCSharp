using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SistemaDeCursos.Models
{
    public abstract class Curso
    {
        public string nome { get; set; } = string.Empty; // ""
        public int horas { get; set; }
        public Curso(string nomeConstrutor, int horasConstrutor)
        {
            nome = nomeConstrutor;
            horas = horasConstrutor;
        }

        public abstract double CalcularPreco();

        public virtual void ExibirResumo()
        {
            Console.WriteLine($"Curso: {nome}");
            Console.WriteLine($"Carga horária: {horas}");
            Console.WriteLine($"Preço final: R${CalcularPreco():f2}\n");
            
        }
    }
}