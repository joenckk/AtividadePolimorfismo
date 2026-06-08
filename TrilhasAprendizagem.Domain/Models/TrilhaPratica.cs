using System;
using System.Collections.Generic;

namespace TrilhasAprendizagem.Domain.Models
{
    public class TrilhaPratica : TrilhaAprendizagem
    {
        public List<string> ExerciciosObrigatorios { get; }

        public TrilhaPratica(string titulo, string areaConhecimento, int cargaHoraria, NivelDificuldade nivelDificuldade, string estudante, IEnumerable<string> exerciciosObrigatorios)
            : base(titulo, areaConhecimento, cargaHoraria, nivelDificuldade, estudante)
        {
            ExerciciosObrigatorios = new List<string>(exerciciosObrigatorios ?? Array.Empty<string>());
        }

        public override double CalcularProgresso()
        {
            // Assume que cada exercício completado contará como progressão; sem estado de completude, usa quantidade como proxy.
            var progresso = 15 + ExerciciosObrigatorios.Count * 12;
            return Math.Min(100, progresso);
        }

        public override string GerarOrientacaoEstudo()
        {
            return $"Focar na execução dos exercícios: {string.Join(", ", ExerciciosObrigatorios)}. Priorize prática repetida.";
        }

        public override string DefinirCriterioConclusao()
        {
            return "Completar e documentar todos os exercícios obrigatórios com explicações e resultados.";
        }

        public override double EstimarEsforcoFinalizacao()
        {
            return Math.Max(1, ExerciciosObrigatorios.Count * 1.5 + CargaHoraria * 0.15);
        }
    }
}
