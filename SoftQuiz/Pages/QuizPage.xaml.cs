#if ANDROID
using Android.Media;
#endif
using SoftQuiz.Data;
using SoftQuiz.Models;

namespace SoftQuiz.Pages;

public partial class QuizPage : ContentPage
{
    private string _playerName;
    private List<Question> _questions;
    private int _index = 0;
    private int _score = 0;

    private List<PlayerAnswer> _respostasDadas = new List<PlayerAnswer>();

#if ANDROID
    private MediaPlayer mediaPlayerFundo;
    private MediaPlayer player;
#endif

    public QuizPage(string playerName)
    {
        InitializeComponent();
        _playerName = playerName;

        LoadQuestions(); // carrega perguntas
        ShowQuestion();  // mostra a primeira

#if ANDROID
        if (mediaPlayerFundo == null)
        {
            mediaPlayerFundo = MediaPlayer.Create(Android.App.Application.Context, Resource.Raw.trilha);
        }

        mediaPlayerFundo.Looping = true;
        mediaPlayerFundo.SetVolume(0.2f, 0.2f); // volume 50%
        mediaPlayerFundo.Start();
#endif
    }

    private void LoadQuestions()
    {
        // Simples mock - troque por dados do banco depois
        _questions = new List<Question>
        {
new Question
{
Text = "Qual é o maior planeta do sistema solar?",
Answers = new List<Answer>
{
new Answer { Text = "Júpiter", IsCorrect = true },
new Answer { Text = "Terra", IsCorrect = false },
new Answer { Text = "Marte", IsCorrect = false },
new Answer { Text = "Vênus", IsCorrect = false },
}
},
new Question
{
Text = "Em que ano o Brasil foi descoberto pelos portugueses?",
Answers = new List<Answer>
{
new Answer { Text = "1500", IsCorrect = true },
new Answer { Text = "1492", IsCorrect = false },
new Answer { Text = "1822", IsCorrect = false },
new Answer { Text = "1600", IsCorrect = false },
}
},
new Question
{
Text = "Quem escreveu 'Dom Casmurro'?",
Answers = new List<Answer>
{
new Answer { Text = "Machado de Assis", IsCorrect = true },
new Answer { Text = "José de Alencar", IsCorrect = false },
new Answer { Text = "Carlos Drummond de Andrade", IsCorrect = false },
new Answer { Text = "Clarice Lispector", IsCorrect = false },
}
},
new Question
{
Text = "Qual é a fórmula da água?",
Answers = new List<Answer>
{
new Answer { Text = "H2O", IsCorrect = true },
new Answer { Text = "CO2", IsCorrect = false },
new Answer { Text = "NaCl", IsCorrect = false },
new Answer { Text = "O2", IsCorrect = false },
}
},
new Question
{
Text = "Qual é o país com a maior população do mundo?",
Answers = new List<Answer>
{
new Answer { Text = "China", IsCorrect = true },
new Answer { Text = "Índia", IsCorrect = false },
new Answer { Text = "Estados Unidos", IsCorrect = false },
new Answer { Text = "Indonésia", IsCorrect = false },
}
},
new Question
{
Text = "Quem pintou a Mona Lisa?",
Answers = new List<Answer>
{
new Answer { Text = "Leonardo da Vinci", IsCorrect = true },
new Answer { Text = "Michelangelo", IsCorrect = false },
new Answer { Text = "Pablo Picasso", IsCorrect = false },
new Answer { Text = "Vincent van Gogh", IsCorrect = false },
}
},
new Question
{
Text = "Qual é o elemento químico representado pelo símbolo 'Fe'?",
Answers = new List<Answer>
{
new Answer { Text = "Ferro", IsCorrect = true },
new Answer { Text = "Fósforo", IsCorrect = false },
new Answer { Text = "Flúor", IsCorrect = false },
new Answer { Text = "Frâncio", IsCorrect = false },
}
},
new Question
{
Text = "Quantos segundos há em uma hora?",
Answers = new List<Answer>
{
new Answer { Text = "3600", IsCorrect = true },
new Answer { Text = "600", IsCorrect = false },
new Answer { Text = "1800", IsCorrect = false },
new Answer { Text = "1200", IsCorrect = false },
}
},
new Question
{
Text = "Qual oceano banha a costa leste do Brasil?",
Answers = new List<Answer>
{
new Answer { Text = "Atlântico", IsCorrect = true },
new Answer { Text = "Pacífico", IsCorrect = false },
new Answer { Text = "Índico", IsCorrect = false },
new Answer { Text = "Ártico", IsCorrect = false },
}
},
new Question
{
Text = "Em que continente fica o Egito?",
Answers = new List<Answer>
{
new Answer { Text = "África", IsCorrect = true },
new Answer { Text = "Ásia", IsCorrect = false },
new Answer { Text = "Europa", IsCorrect = false },
new Answer { Text = "América", IsCorrect = false },
}
}

            // adicione mais perguntas depois
        };
    }

    private void ShowQuestion()
    {
        if (_index >= _questions.Count)
        {
            FinishQuiz();
            return;
        }

        var q = _questions[_index];
        lblPergunta.Text = q.Text;

        // Embaralhar as opções
        var respostas = q.Answers.OrderBy(a => Guid.NewGuid()).ToList();
        btnOpcao1.Text = respostas[0].Text;
        btnOpcao1.CommandParameter = respostas[0];

        btnOpcao2.Text = respostas[1].Text;
        btnOpcao2.CommandParameter = respostas[1];

        btnOpcao3.Text = respostas[2].Text;
        btnOpcao3.CommandParameter = respostas[2];

        btnOpcao4.Text = respostas[3].Text;
        btnOpcao4.CommandParameter = respostas[3];

        lblProgresso.Text = $"Pergunta {_index + 1} de {_questions.Count}";
    }

    //private void OnRespostaClicked(object sender, EventArgs e)
    //{
    //    var btn = (Button)sender;
    //    var resposta = (Answer)btn.CommandParameter;

    //    if (resposta.IsCorrect)
    //        _score++;

    //    _index++;
    //    ShowQuestion();
    //}




    private void OnRespostaClicked(object sender, EventArgs e)
    {
        var btn = (Button)sender;
        var respostaSelecionada = (Answer)btn.CommandParameter;
        var perguntaAtual = _questions[_index];

        bool acertou = respostaSelecionada.IsCorrect;
        if (acertou)
        {
            _score++;
#if ANDROID
            TocarSomResposta(true); // toca som de acerto
#endif
        }
        else
        {
#if ANDROID
            TocarSomResposta(false); // toca som de acerto
#endif
        }

        // Grava a resposta dada
        _respostasDadas.Add(new PlayerAnswer
        {
            QuestionText = perguntaAtual.Text,
            SelectedAnswerText = respostaSelecionada.Text,
            CorrectAnswerText = perguntaAtual.Answers.First(a => a.IsCorrect).Text,
            IsCorrect = acertou
        });

        _index++;
        ShowQuestion();
    }


    //private async void FinishQuiz()
    //{
    //    // salva no banco
    //    var jogador = new Player
    //    {
    //        Name = _playerName,
    //        PlayedOn = DateTime.Now,
    //        Score = _score
    //    };

    //    App.Db.Players.Add(jogador);
    //    App.Db.SaveChanges();

    //    await DisplayAlert("Fim do Quiz", $"Você acertou {_score} de {_questions.Count}!", "OK");

    //    await Navigation.PopToRootAsync(); // volta à tela inicial
    //}

    private async void FinishQuiz()
    {
        // Salva jogador
        var jogador = new Player
        {
            Name = _playerName,
            PlayedOn = DateTime.Now,
            Score = _score
        };

        App.Db.Players.Add(jogador);
        App.Db.SaveChanges();

        // Associa as respostas ao jogador salvo
        foreach (var r in _respostasDadas)
        {
            r.PlayerId = jogador.Id;
        }

        App.Db.PlayerAnswers.AddRange(_respostasDadas);
        App.Db.SaveChanges();

        await DisplayAlert("Fim do Quiz", $"Você acertou {_score} de {_questions.Count}!", "OK");
        await Navigation.PopToRootAsync();
    }

#if ANDROID
    private bool TocarSomResposta(bool correta)
    {
        var idSom = correta ? Resource.Raw.acerto : Resource.Raw.erro;

        // Pausa a música de fundo se estiver tocando
        if (mediaPlayerFundo != null && mediaPlayerFundo.IsPlaying)
        {
            mediaPlayerFundo.Pause();
        }

        //MediaPlayer? player = MediaPlayer.Create(Android.App.Application.Context, idSom);

        player = MediaPlayer.Create(Android.App.Application.Context, idSom);

        player.Start();

        player.Completion += (sender, e) =>
        {
            player.Release();
            player.Dispose();

            //// Retoma a música de fundo
            if (mediaPlayerFundo.IsPlaying == false)
            {
                mediaPlayerFundo.Start();
            }
        };

        while (player.IsPlaying)
        {
            // Aguarda o som terminar
        }

        return true;
    }
#endif

}
