using System;
using System.Collections.Generic;

namespace TrilhasAprendizagem.Domain.Models
{
    public class TrilhaRecuperacao : TrilhaAprendizagem
    {
        public List<string> ConteudosPendentes { get; }

        public TrilhaRecuperacao(string titulo, string areaConhecimento, int cargaHoraria, NivelDificuldade nivelDificuldade, string estudante, IEnumerable<string> conteudosPendentes)
            : base(titulo, areaConhecimento, cargaHoraria, nivelDificuldade, estudante)
        {
            ConteudosPendentes = new List<string>(conteudosPendentes ?? Array.Empty<string>());
        }

        public override double CalcularProgresso()
        {
            // Para recuperação, o progresso inicial é menor por foco em recuperação.
            var progresso = 5 + (ConteudosPendentes.Count == 0 ? 60 : (ConteudosPendentes.Count * 10));
            return Math.Min(100, progresso);
        }

        public override string GerarOrientacaoEstudo()
        {
            return $"Priorizar conteúdos pendentes: {string.Join(", ", ConteudosPendentes)}. Fazer revisões espaçadas e exercícios de reforço.";
        }

        public override string DefinirCriterioConclusao()
        {
            return "Demonstrar domínio dos conteúdos pendentes por meio de exercícios e avaliações de verificação.";
        }

        public override double EstimarEsforcoFinalizacao()
        {
            return Math.Max(1, ConteudosPendentes.Count * 1.2 + CargaHoraria * 0.08);
        }
    }
}
