using CommunityToolkit.Maui.Core;
using static Microsoft.Maui.ApplicationModel.Permissions;

namespace TestCameraView
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnMediaCaptured(object? sender, MediaCapturedEventArgs e)
        {

        }



        private async void CmdCamaraClicked(object sender, EventArgs e)
        {
            try
            {
                await Camera.CaptureImage(CancellationToken.None);
            }
            catch (Exception ex)
            {
            }
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            //await Navigation.PopAsync();
        }


    }
}
