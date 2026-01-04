using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clairvoyant;
internal class MainModel
{
	public WindowListModel WindowList { get; }

	public MainModel()
	{
		this.WindowList = new WindowListModel();
	}
}
