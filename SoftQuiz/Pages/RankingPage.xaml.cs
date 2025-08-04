using Microsoft.EntityFrameworkCore;
using SoftQuiz.Data;
using SoftQuiz.Models;

namespace SoftQuiz.Pages;

public partial class RankingPage : ContentPage
{
    public RankingPage()
    {
        InitializeComponent();
        LoadRankingDetalhado();
    }

    private void LoadRankingDetalhado()
    {
        var jogadores = App.Db.Players
            .OrderByDescending(p => p.Score)
            .ThenByDescending(p => p.PlayedOn)
            .ToList();

        var respostas = App.Db.PlayerAnswers.ToList();

        rankingStack.Children.Clear();

        foreach (var jogador in jogadores)
        {
            var respostasDoJogador = respostas
                .Where(r => r.PlayerId == jogador.Id)
                .ToList();

            // Título com nome, score e data
            var titulo = new Label
            {
                Text = $"{jogador.Name} — {jogador.Score} acertos — {jogador.PlayedOn:dd/MM/yyyy HH:mm}",
                FontSize = 16,
                FontAttributes = FontAttributes.Bold,
                Margin = new Thickness(0, 10, 0, 5)
            };

            rankingStack.Children.Add(titulo);

            // Lista das perguntas e respostas
            foreach (var r in respostasDoJogador)
            {
                var perguntaLabel = new Label
                {
                    Text = $"Pergunta: {r.QuestionText}",
                    FontSize = 14,
                    FontAttributes = FontAttributes.Bold
                };

                var respostaLabel = new Label
                {
                    Text = $"Escolheu: {r.SelectedAnswerText} — Correta: {r.CorrectAnswerText} — " +
                           (r.IsCorrect ? "Acertou" : "Errou"),
                    FontSize = 13,
                    Margin = new Thickness(0, 0, 0, 10),
                    TextColor = r.IsCorrect ? Colors.Green : Colors.Red
                };

                rankingStack.Children.Add(perguntaLabel);
                rankingStack.Children.Add(respostaLabel);
            }

            // Separador
            rankingStack.Children.Add(new BoxView
            {
                HeightRequest = 1,
                BackgroundColor = Colors.Gray,
                Margin = new Thickness(0, 10)
            });
        }
    }
}
