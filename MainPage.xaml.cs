using Microsoft.Maui.Storage;   // Preferences
using Microsoft.Maui.Controls;  // Controles
using Microsoft.Maui.Media;     // TextToSpeech
using System;

namespace Parcial_2;

public partial class MainPage : ContentPage
{
    // Límites para el tamaño de letra global
    const double MinFont = 16;
    const double MaxFont = 32;

    public MainPage()
    {
        InitializeComponent();

        // 1) Cargar tamaño guardado (si existe) o usar 20
        double savedFont = Preferences.Get("AppFontSize", 20.0);
        Application.Current.Resources["AppFontSize"] = savedFont;

        // 2) Cargar nombre guardado (si existe)
        string savedName = Preferences.Get("UserName", string.Empty);
        if (!string.IsNullOrWhiteSpace(savedName))
        {
            NameEntry.Text = savedName;
            GreetingLabel.Text = $"Hola, {savedName}!";
        }
        else
        {
            GreetingLabel.Text = "Hola";
        }

        // 3) Si el usuario ya hizo el tutorial, ocultar el botón (opcional)
        bool tutorialHecho = Preferences.Get("TutorialCompleted", false);
        if (tutorialHecho && TutorialButton is not null)
            TutorialButton.IsVisible = true; // ponelo en false si querés ocultarlo
    }

    // Botón A−
    void OnFontMinusClicked(object sender, EventArgs e)
    {
        ChangeFont(-2);
    }

    // Botón A+
    void OnFontPlusClicked(object sender, EventArgs e)
    {
        ChangeFont(+2);
    }

    // Cambia el tamaño global y lo guarda
    void ChangeFont(double delta)
    {
        double current = (double)Application.Current.Resources["AppFontSize"];
        double next = Math.Clamp(current + delta, MinFont, MaxFont);
        Application.Current.Resources["AppFontSize"] = next;
        Preferences.Set("AppFontSize", next);
    }

    // Guardar nombre y mostrar saludo
    async void OnSaveClicked(object sender, EventArgs e)
    {
        string name = NameEntry.Text?.Trim() ?? string.Empty;
        Preferences.Set("UserName", name);

        GreetingLabel.Text = string.IsNullOrEmpty(name) ? "Hola" : $"Hola, {name}!";

        Preferences.Set("OnboardingCompleted", true);

        await DisplayAlert("Listo", "Guardé tu nombre y el tamaño de letra. ✔️", "OK");

        Application.Current.MainPage = new NavigationPage(new HomePage());
    }

    // Reproducir tutorial por voz y marcar como completado
    async void OnTutorialClicked(object sender, EventArgs e)
    {
        // Texto simple y claro
        string texto =
            "Hola. Soy tu asistente. " +
            "Primero, escribí tu nombre. " +
            "Luego, con los botones A menos y A más, podés agrandar o achicar las letras. " +
            "Cuando termines, tocá Guardar. " +
            "Listo. Ya configuraste tu aplicación.";

        // Hablar
        await TextToSpeech.SpeakAsync(texto);

        // Guardar que ya se escuchó el tutorial
        Preferences.Set("TutorialCompleted", true);

        // (Opcional) Ocultar botón si no lo querés más
        // TutorialButton.IsVisible = false;


    }
}
