using System;
using System.Collections.Generic;
using System.Linq;
using TrilhasAprendizagem.Domain.Models;

namespace TrilhasAprendizagem.Domain.Services
{
    public class GerenciadorTrilhas
    {
        private readonly List<TrilhaAprendizagem> _trilhas = new();

        public IReadOnlyList<TrilhaAprendizagem> Trilhas => _trilhas.AsReadOnly();

        public void AdicionarTrilha(TrilhaAprendizagem trilha)
        {
            if (trilha == null) throw new ArgumentNullException(nameof(trilha));
            _trilhas.Add(trilha);
        }

        public void ExibirPainel()
        {
            foreach (var t in _trilhas)
            {
                Console.WriteLine(t.GerarDescricao());
                Console.WriteLine($"Progresso: {t.CalcularProgresso():F1}%");
                Console.WriteLine($"Orientação: {t.GerarOrientacaoEstudo()}");
                Console.WriteLine($"Critério de conclusão: {t.DefinirCriterioConclusao()}");
                Console.WriteLine($"Esforço estimado para finalizar: {t.EstimarEsforcoFinalizacao():F1} horas");
                Console.WriteLine(new string('-', 60));
            }
        }

        public double CalcularMediaProgresso()
        {
            return _trilhas.Count == 0 ? 0 : _trilhas.Average(t => t.CalcularProgresso());
        }

        public int CalcularCargaHorariaTotal()
        {
            return _trilhas.Sum(t => t.CargaHoraria);
        }
    }
}
