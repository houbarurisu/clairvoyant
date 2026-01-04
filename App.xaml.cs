using System.Configuration;
using System.Data;
using System.Windows;

namespace Clairvoyant
{
	/// <summary>
	/// Interaction logic for App.xaml
	/// </summary>
	public partial class App : Application
	{
		protected override void OnStartup(StartupEventArgs e)
		{
			base.OnStartup(e);

			this.MainWindow = new MainWindow();
			this.MainWindow.DataContext = new MainViewModel(new MainModel());
			this.MainWindow.Show();
		}
	}
}
