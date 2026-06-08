using System;

namespace TrilhasAprendizagem.Domain.Models
{
    public class TrilhaAvaliativa : TrilhaAprendizagem
    {
        public int QuantidadeAvaliacoes { get; }

        public TrilhaAvaliativa(string titulo, string areaConhecimento, int cargaHoraria, NivelDificuldade nivelDificuldade, string estudante, int quantidadeAvaliacoes)
            : base(titulo, areaConhecimento, cargaHoraria, nivelDificuldade, estudante)
        {
            if (quantidadeAvaliacoes < 0) throw new ArgumentException("Quantidade de avaliações inválida", nameof(quantidadeAvaliacoes));
            QuantidadeAvaliacoes = quantidadeAvaliacoes;
        }

        public override double CalcularProgresso()
        {
            var progresso = 20 + QuantidadeAvaliacoes * 10;
            return Math.Min(100, progresso);
        }

        public override string GerarOrientacaoEstudo()
        {
            return $"Preparar-se para {QuantidadeAvaliacoes} avaliações: revisar provas anteriores e praticar questões por tópicos.";
        }

        public override string DefinirCriterioConclusao()
        {
            return "Aprovação nas avaliações com desempenho consistente nas rubricas definidas.";
        }

        public override double EstimarEsforcoFinalizacao()
        {
            return Math.Max(1, QuantidadeAvaliacoes * 2 + CargaHoraria * 0.1);
        }
    }
}
