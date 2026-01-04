using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clairvoyant;
internal class MainViewModel
{
	public WindowListViewModel WindowList { get; }

	public MainViewModel(MainModel model)
	{
		this.WindowList = new WindowListViewModel(model.WindowList);
	}
}
