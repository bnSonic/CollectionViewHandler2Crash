using System.Collections.ObjectModel;

namespace CollectionViewHandler2Crash;

public partial class TestPage1 : ContentPage
{
	MyData _myData;

	public TestPage1()
	{
		InitializeComponent();

		_myData = new MyData();
		BindingContext = _myData;

		SizeChanged += (s, e) => OnPropertyChanged(nameof(Columns));
	}

	protected override void OnSizeAllocated(double width, double height)
	{
		base.OnSizeAllocated(width, height);
		if (width <= 0 || height <= 0)
			return;
			
		OnPropertyChanged(nameof(Columns));
	}

	public int Columns => Width > 0 ? 1 + (int)(Width / 140) : 1;
}

public class MyData
{
	public ObservableCollection<string> Items { get; set; } = new ObservableCollection<string>();

	public MyData()
	{
		Items.Add("111");
		Items.Add("222");
	}
}

internal class ImagesDataTemplateSelector : DataTemplateSelector
{

	private readonly DataTemplate _imageTemplate;

	public ImagesDataTemplateSelector()
	{
		_imageTemplate = new DataTemplate(typeof(ImageCellView));
	}
	protected override DataTemplate OnSelectTemplate(object item, BindableObject container)
	{
		return _imageTemplate;
	}
}
