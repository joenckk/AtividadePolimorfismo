using System;
using TrilhasAprendizagem.Domain.Models;
using TrilhasAprendizagem.Domain.Services;
using System.Collections.Generic;

try
{
	var gerenciador = new GerenciadorTrilhas();

	var introdutoria = new TrilhaIntrodutoria(
		titulo: "Fundamentos de Programação",
		areaConhecimento: "Desenvolvimento",
		cargaHoraria: 20,
		nivelDificuldade: NivelDificuldade.Facil,
		estudante: "João Silva",
		conceitosFundamentais: new[] { "Variáveis", "Estruturas de Controle", "Funções" }
	);

	var pratica = new TrilhaPratica(
		titulo: "Laboratório C#",
		areaConhecimento: "Desenvolvimento",
		cargaHoraria: 30,
		nivelDificuldade: NivelDificuldade.Medio,
		estudante: "Maria Oliveira",
		exerciciosObrigatorios: new[] { "Projeto Console", "Testes Unitários", "Deploy" }
	);

	var avaliativa = new TrilhaAvaliativa(
		titulo: "Avaliação de Algoritmos",
		areaConhecimento: "Ciência da Computação",
		cargaHoraria: 15,
		nivelDificuldade: NivelDificuldade.Dificil,
		estudante: "Pedro Costa",
		quantidadeAvaliacoes: 3
	);

	var recuperacao = new TrilhaRecuperacao(
		titulo: "Recuperação: Estruturas de Dados",
		areaConhecimento: "Ciência da Computação",
		cargaHoraria: 25,
		nivelDificuldade: NivelDificuldade.Medio,
		estudante: "Ana Pereira",
		conteudosPendentes: new[] { "Listas", "Filas" }
	);

	gerenciador.AdicionarTrilha(introdutoria);
	gerenciador.AdicionarTrilha(pratica);
	gerenciador.AdicionarTrilha(avaliativa);
	gerenciador.AdicionarTrilha(recuperacao);

	// Exibir painel usando o serviço
	Console.WriteLine("=== Painel de Trilhas ===");
	gerenciador.ExibirPainel();

	// Percorrer a lista polimórfica explicitamente
	Console.WriteLine("=== Percorrendo lista polimórfica ===");
	foreach (var trilha in gerenciador.Trilhas)
	{
		Console.WriteLine(trilha.GerarDescricao());
		Console.WriteLine($"Progresso: {trilha.CalcularProgresso():F1}%");
		Console.WriteLine($"Orientação de estudo: {trilha.GerarOrientacaoEstudo()}");
		Console.WriteLine($"Critério de conclusão: {trilha.DefinirCriterioConclusao()}");
		Console.WriteLine($"Esforço estimado: {trilha.EstimarEsforcoFinalizacao():F1} horas");
		Console.WriteLine();
	}

	// Exibir métricas agregadas
	Console.WriteLine($"Média de progresso: {gerenciador.CalcularMediaProgresso():F1}%");
	Console.WriteLine($"Carga horária total: {gerenciador.CalcularCargaHorariaTotal()} horas");
}
catch (Exception ex)
{
	Console.WriteLine($"Erro: {ex.Message}");
}

