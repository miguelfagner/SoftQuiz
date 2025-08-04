using SoftQuiz.Pages;

#if ANDROID
using Android.Media;
using Android.Content.Res;
#endif


namespace SoftQuiz.Pages;

public partial class StartPage : ContentPage
{
    public StartPage()
    {
        InitializeComponent();
        NavigationPage.SetHasNavigationBar(this, false); // Esconde a barra de navegação

    }

    private async void OnStartClicked(object sender, EventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(entryName.Text))
        {
            string playerName = entryName.Text.Trim();
            await Navigation.PushAsync(new QuizPage(playerName));
        }
        else
        {
            await DisplayAlert("Aviso", "Digite seu nome!", "OK");
        }
    }

#if ANDROID
    MediaPlayer? mediaPlayer;
#endif

    protected override void OnAppearing()
    {
        base.OnAppearing();

#if ANDROID
        if (mediaPlayer == null)
        {
            mediaPlayer = MediaPlayer.Create(Android.App.Application.Context, Resource.Raw.trilha);
            mediaPlayer.Looping = true; // Música em loop
            mediaPlayer.SetVolume(0.2f, 0.2f); // volume 50%
            mediaPlayer.Start();
        }
#endif
    }


    protected override void OnDisappearing()
    {
        base.OnDisappearing();
#if ANDROID
        mediaPlayer.Stop();
#endif
    }

    private async void OnRankingClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new RankingPage());
    }

}
