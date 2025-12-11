using MVVM_JATT.MVVM.Views_Models;

namespace MVVM_JATT.MVVM.Views;

public partial class GenteView : ContentPage
{
	public GenteView()
	{
		InitializeComponent();

		BindingContext = new GenteViewModel();
	}
}