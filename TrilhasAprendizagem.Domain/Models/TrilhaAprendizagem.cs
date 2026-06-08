using System;

namespace TrilhasAprendizagem.Domain.Models
{
    public enum NivelDificuldade
    {
        Facil,
        Medio,
        Dificil
    }

    public abstract class TrilhaAprendizagem
    {
        public string Titulo { get; }
        public string AreaConhecimento { get; }
        public int CargaHoraria { get; }
        public NivelDificuldade NivelDificuldade { get; }
        public string Estudante { get; }

        protected TrilhaAprendizagem(string titulo, string areaConhecimento, int cargaHoraria, NivelDificuldade nivelDificuldade, string estudante)
        {
            if (string.IsNullOrWhiteSpace(titulo)) throw new ArgumentException("Título inválido", nameof(titulo));
            if (string.IsNullOrWhiteSpace(areaConhecimento)) throw new ArgumentException("Área de conhecimento inválida", nameof(areaConhecimento));
            if (cargaHoraria <= 0) throw new ArgumentException("Carga horária deve ser maior que zero", nameof(cargaHoraria));
            if (string.IsNullOrWhiteSpace(estudante)) throw new ArgumentException("Estudante inválido", nameof(estudante));

            Titulo = titulo;
            AreaConhecimento = areaConhecimento;
            CargaHoraria = cargaHoraria;
            NivelDificuldade = nivelDificuldade;
            Estudante = estudante;
        }

        public string GerarDescricao()
        {
            return $"{Titulo} - Área: {AreaConhecimento} | Carga: {CargaHoraria}h | Nível: {NivelDificuldade} | Estudante: {Estudante}";
        }

        public abstract double CalcularProgresso(); // 0..100
        public abstract string GerarOrientacaoEstudo();
        public abstract string DefinirCriterioConclusao();
        public abstract double EstimarEsforcoFinalizacao(); // horas estimadas
    }
}
