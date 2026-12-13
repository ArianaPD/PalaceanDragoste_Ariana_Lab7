using Microsoft.Extensions.DependencyInjection;

namespace PalaceanDragoste_Ariana_Lab7;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		return new Window(new AppShell());
	}
}