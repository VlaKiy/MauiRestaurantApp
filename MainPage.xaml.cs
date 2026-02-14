namespace MauiApp4
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnNext(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(NewPage1));
        }

        private async void OnContacts(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(NewPage2));
        }
    }
}