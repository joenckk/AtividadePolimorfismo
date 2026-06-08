using System;
using System.Collections.Generic;

namespace TrilhasAprendizagem.Domain.Models
{
    public class TrilhaIntrodutoria : TrilhaAprendizagem
    {
        public List<string> ConceitosFundamentais { get; }

        public TrilhaIntrodutoria(string titulo, string areaConhecimento, int cargaHoraria, NivelDificuldade nivelDificuldade, string estudante, IEnumerable<string> conceitosFundamentais)
            : base(titulo, areaConhecimento, cargaHoraria, nivelDificuldade, estudante)
        {
            ConceitosFundamentais = new List<string>(conceitosFundamentais ?? Array.Empty<string>());
        }

        public override double CalcularProgresso()
        {
            // Simula progresso com base na quantidade de conceitos:
            var progresso = 10 + ConceitosFundamentais.Count * 8; // base + por conceito
            return Math.Min(100, progresso);
        }

        public override string GerarOrientacaoEstudo()
        {
            return $"Revisar os conceitos fundamentais: {string.Join(", ", ConceitosFundamentais)} e completar leituras introdutórias.";
        }

        public override string DefinirCriterioConclusao()
        {
            return "Concluir leituras introdutórias e demonstrar entendimento básico dos conceitos listados.";
        }

        public override double EstimarEsforcoFinalizacao()
        {
            return Math.Max(1, ConceitosFundamentais.Count * 0.5 + CargaHoraria * 0.1);
        }
    }
}
