using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Clairvoyant;
/// <summary>
/// WindowListView.xaml の相互作用ロジック
/// </summary>
public partial class WindowListView : UserControl
{
	public WindowListView()
	{
		InitializeComponent();
	}

	private void OnListViewItemDoubleClicked(object sender, MouseButtonEventArgs e)
	{
		if (sender is ListViewItem lvi)
		{
			if (lvi.DataContext is WindowStyleViewModel wsvm)
			{
				wsvm.ActivateCommand.Execute(null);
			}
		}
	}
}
