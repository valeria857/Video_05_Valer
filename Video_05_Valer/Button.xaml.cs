namespace Video_05_Valer;

public partial class Button : ContentPage
{
	public Button()
	{
		InitializeComponent();
	}

    private void Button_Clicked(object sender, EventArgs e)
    {
		(sender as Microsoft.Maui.Controls.Button).Text = "Precioname de nuevo";
    }
}