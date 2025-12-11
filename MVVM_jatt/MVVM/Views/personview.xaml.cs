using MVVM_JATT.MVVM.Views_Models;

namespace MVVM_JATT.MVVM.Views;

public partial class personview : ContentPage
{
	public personview()
	{
		InitializeComponent();

		BindingContext = new PersonViewModel();
	}
}