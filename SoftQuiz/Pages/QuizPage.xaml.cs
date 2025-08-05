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
                    //new Question
                    //{
                    //    Text = "Em que ano Ayrton Senna conquistou seu primeiro título mundial de Fórmula 1?",
                    //    Answers = new List<Answer>
                    //    {
                    //        new Answer { Text = "1989", IsCorrect = false },
                    //        new Answer { Text = "1988", IsCorrect = true },
                    //        new Answer { Text = "1990", IsCorrect = false },
                    //        new Answer { Text = "1991", IsCorrect = false },
                    //    }
                    //},
                    new Question
                    {
                        Text = "Em que ano o filme Titanic foi lançado nos cinemas?",
                        Answers = new List<Answer>
                        {
                            new Answer { Text = "1997", IsCorrect = true },
                            new Answer { Text = "1996", IsCorrect = false },
                            new Answer { Text = "1998", IsCorrect = false },
                            new Answer { Text = "1999", IsCorrect = false },
                        }
                    },
                    new Question
                    {
                        Text = "Qual é o nome do ator que interpreta Rocky Balboa?",
                        Answers = new List<Answer>
                        {
                            new Answer { Text = "Arnold Schwarzenegger", IsCorrect = false },
                            new Answer { Text = "Bruce Willis", IsCorrect = false },
                            new Answer { Text = "Sylvester Stallone", IsCorrect = true },
                            new Answer { Text = "Chuck Norris", IsCorrect = false },
                        }
                    },
                    new Question
                    {
                        Text = "Qual destes participantes nunca foi campeão do Big Brother Brasil?",
                        Answers = new List<Answer>
                        {
                            new Answer { Text = "Diego Alemão", IsCorrect = false },
                            new Answer { Text = "Cacau", IsCorrect = false },
                            new Answer { Text = "Sabrina Sato", IsCorrect = true },
                            new Answer { Text = "Kléber Bambam", IsCorrect = false },
                        }
                    },
                    new Question
                    {
                        Text = "Qual é considerado o alimento mais completo em nutrientes?",
                        Answers = new List<Answer>
                        {
                            new Answer { Text = "Quinoa", IsCorrect = false },
                            new Answer { Text = "Ovo", IsCorrect = true },
                            new Answer { Text = "Abacate", IsCorrect = false },
                            new Answer { Text = "Salmão", IsCorrect = false },
                        }
                    },
                    new Question
                    {
                        Text = "Qual destes NÃO é um dos 7 anões da Branca de Neve?",
                        Answers = new List<Answer>
                        {
                            new Answer { Text = "Feliz", IsCorrect = false },
                            new Answer { Text = "Zangado", IsCorrect = false },
                            new Answer { Text = "Curioso", IsCorrect = true },
                            new Answer { Text = "Soneca", IsCorrect = false },
                        }
                    },
                    new Question
                    {
                        Text = "Qual é o nome verdadeiro do herói Jaspion?",
                        Answers = new List<Answer>
                        {
                            new Answer { Text = "Jaspion", IsCorrect = false },
                            new Answer { Text = "Júlio César", IsCorrect = true },
                            new Answer { Text = "Kazuo", IsCorrect = false },
                            new Answer { Text = "Takashi", IsCorrect = false },
                        }
                    },
                    new Question
                    {
                        Text = "Qual destas árvores é famosa por perder todas as folhas no outono?",
                        Answers = new List<Answer>
                        {
                            new Answer { Text = "Ácer", IsCorrect = true },
                            new Answer { Text = "Pinheiro", IsCorrect = false },
                            new Answer { Text = "Carvalho", IsCorrect = false },
                            new Answer { Text = "Eucalipto", IsCorrect = false },
                        }
                    },
                    new Question
                    {
                        Text = "Qual destes NÃO é um modelo do Chevrolet Opala?",
                        Answers = new List<Answer>
                        {
                            new Answer { Text = "Diplomata", IsCorrect = false },
                            new Answer { Text = "Comodoro", IsCorrect = false },
                            new Answer { Text = "Caravan", IsCorrect = false },
                            new Answer { Text = "Sierra", IsCorrect = true },
                        }
                    },
                    new Question
                    {
                        Text = "Qual é a menor cidade do Brasil em área territorial?",
                        Answers = new List<Answer>
                        {
                            new Answer { Text = "Santa Cruz de Minas (MG)", IsCorrect = true },
                            new Answer { Text = "São Caetano do Sul (SP)", IsCorrect = false },
                            new Answer { Text = "Fernando de Noronha (PE)", IsCorrect = false },
                            new Answer { Text = "Bacabal (MA)", IsCorrect = false },
                        }
                    },
                    new Question
                    {
                        Text = "Em que década o programa Linha Direta estreou na TV Globo?",
                        Answers = new List<Answer>
                        {
                            new Answer { Text = "1990", IsCorrect = true },
                            new Answer { Text = "1980", IsCorrect = false },
                            new Answer { Text = "2000", IsCorrect = false },
                            new Answer { Text = "2010", IsCorrect = false },
                        }
                    },
                    new Question
                    {
                        Text = "Qual destes jogadores NÃO ganhou 3 Bolas de Ouro da FIFA?",
                        Answers = new List<Answer>
                        {
                            new Answer { Text = "Pelé", IsCorrect = true },
                            new Answer { Text = "Michel Platini", IsCorrect = false },
                            new Answer { Text = "Marco van Basten", IsCorrect = false },
                            new Answer { Text = "Johan Cruyff", IsCorrect = false },
                        }
                    },
                    //new Question
                    //{
                    //    Text = "Qual destas opções NÃO é um personagem da série A Caverna do Dragão?",
                    //    Answers = new List<Answer>
                    //    {
                    //        new Answer { Text = "Presto", IsCorrect = false },
                    //        new Answer { Text = "Hank", IsCorrect = false },
                    //        new Answer { Text = "Diana", IsCorrect = false },
                    //        new Answer { Text = "Gamge", IsCorrect = true },
                    //    }
                    //},
                    new Question
                    {
                        Text = "Na novela Senhora do Destino, o que Nazaré roubou?",
                        Answers = new List<Answer>
                        {
                            new Answer { Text = "Um bebê", IsCorrect = true },
                            new Answer { Text = "Uma joia", IsCorrect = false },
                            new Answer { Text = "Uma carta secreta", IsCorrect = false },
                            new Answer { Text = "Um relógio antigo", IsCorrect = false },
                        }
                    },
                    new Question
                    {
                        Text = "Qual é o nome completo do narrador Galvão Bueno?",
                        Answers = new List<Answer>
                        {
                            new Answer { Text = "Carlos Galvão Bueno", IsCorrect = false },
                            new Answer { Text = "Antonio Galvão Bueno", IsCorrect = false },
                            new Answer { Text = "José Galvão de Bueno Filho", IsCorrect = true },
                            new Answer { Text = "Paulo Galvão Bueno", IsCorrect = false },
                        }
                    },
                    new Question
                    {
                        Text = "De onde tiveram origem as Olimpíadas?",
                        Answers = new List<Answer>
                        {
                            new Answer { Text = "Roma Antiga", IsCorrect = false },
                            new Answer { Text = "Egito Antigo", IsCorrect = false },
                            new Answer { Text = "Grécia Antiga", IsCorrect = true },
                            new Answer { Text = "Mesopotâmia", IsCorrect = false },
                        }
                    },
                    new Question
                    {
                        Text = "Segundo a música, o que o Araketu deixa quando toca?",
                        Answers = new List<Answer>
                        {
                            new Answer { Text = "Todo mundo dançando coladinho", IsCorrect = false },
                            new Answer { Text = "Todo mundo cantando junto", IsCorrect = false },
                            new Answer { Text = "Todo mundo batendo palma", IsCorrect = false },
                            new Answer { Text = "Todo mundo pulando que nem pipoca", IsCorrect = true },
                        }
                    },
                    new Question
                    {
                        Text = "Em que ano morreu Michael Jackson?",
                        Answers = new List<Answer>
                        {
                            new Answer { Text = "Ele não morreu", IsCorrect = false },
                            new Answer { Text = "2008", IsCorrect = false },
                            new Answer { Text = "2009", IsCorrect = true },
                            new Answer { Text = "2011", IsCorrect = false },
                        }
                    },
                    new Question
                    {
                        Text = "Qual foi o primeiro alimento consumido na Lua?",
                        Answers = new List<Answer>
                        {
                            new Answer { Text = "Frango assado", IsCorrect = true },
                            new Answer { Text = "Biscoito", IsCorrect = false },
                            new Answer { Text = "Pão", IsCorrect = false },
                            new Answer { Text = "Maçã", IsCorrect = false },
                        }
                    },
                    new Question
                    {
                        Text = "Qual é o único alimento que pode durar milhares de anos sem estragar?",
                        Answers = new List<Answer>
                        {
                            new Answer { Text = "Sal", IsCorrect = false },
                            new Answer { Text = "Mel", IsCorrect = true },
                            new Answer { Text = "Arroz", IsCorrect = false },
                            new Answer { Text = "Açúcar", IsCorrect = false },
                        }
                    },
                    new Question
                    {
                        Text = "Qual animal pode dormir por até 3 anos seguidos?",
                        Answers = new List<Answer>
                        {
                            new Answer { Text = "Caracol", IsCorrect = true },
                            new Answer { Text = "Urso", IsCorrect = false },
                            new Answer { Text = "Morcego", IsCorrect = false },
                            new Answer { Text = "Canguru", IsCorrect = false },
                        }
                    },
                    new Question
                    {
                        Text = "Qual o correto slogan da marca SoftHair?",
                        Answers = new List<Answer>
                        {
                            new Answer { Text = "Como você quiser", IsCorrect = true },
                            new Answer { Text = "Do seu jeito", IsCorrect = false },
                            new Answer { Text = "Sempre bela", IsCorrect = false },
                            new Answer { Text = "Sua beleza é o nosso negócio", IsCorrect = false },
                        }
                    },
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
