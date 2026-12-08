namespace Weterynarz;

public partial class MainPage : ContentPage
{
    public int MaksymalnyWiek { get; set; } = 10;
    public MainPage()
    {
        InitializeComponent();
    }

    private void GatunekChanged(
        object sender, EventArgs e)
    {
        switch (GatunekPicker.SelectedIndex)
        {
            case 0:
                WiekSlider.Maximum = 18;
                MaksymalnyWiek = 18;
                break;

            case 1:
                WiekSlider.Maximum = 20;
                MaksymalnyWiek = 20;
                break;

            case 2:
                WiekSlider.Maximum = 9;
                MaksymalnyWiek = 8;
                break;
        }

        WiekLabel.Text = ((int)WiekSlider.Value).ToString();
    }

    // Zmiana wieku podczas przesuwania suwaka
    private void WiekSlider_ValueChanged(
        object sender, ValueChangedEventArgs e)
    {
        WiekLabel.Text = ((int)e.NewValue).ToString();
    }

    // Wyświetlenie danych po kliknięciu przycisku
    private async void OKButton_Clicked(
        object sender, EventArgs e)
    {
        string wlasciciel = WlascicielEntry.Text;
        string gatunek = GatunekPicker.SelectedItem?.ToString();
        string wiek = WiekLabel.Text;
        string celWizyty = CelWizytyEntry.Text;
        string godzina = $"16:00";
        godzina = GodzinaPicker.Time.ToString();

        string wynik = $"{wlasciciel}, {gatunek}, {wiek}, " +
                       $"{celWizyty}, {godzina}";

        await DisplayAlertAsync("Dane wizyty", wynik, "OK");
    }
}
