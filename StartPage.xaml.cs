namespace CollectionViewHandler2Crash;

public partial class StartPage : ContentPage
{
	public StartPage()
	{
		InitializeComponent();
	}

	TestPage1 page1;

	private void Button_Clicked(object sender, EventArgs e)
	{
		if (page1 == null)
			page1 = new TestPage1();

		Navigation.PushAsync(page1);
	}
}