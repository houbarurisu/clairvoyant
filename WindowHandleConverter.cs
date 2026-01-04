using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace Clairvoyant;
internal class WindowHandleConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is nint hWnd)
		{
			if (IntPtr.Size == 4)
			{
				return hWnd.ToString("X04");
			}
			else
			{
				return hWnd.ToString("X08");
			}
		}
		return string.Empty;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
}
