using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Clairvoyant;
internal class ViewModelBase : INotifyPropertyChanged
{
	public event PropertyChangedEventHandler? PropertyChanged;

	protected void SetProperty<T>(ref T storage, T value, [CallerMemberName] string? propertyName = null)
	{
		if (object.Equals(storage, value))
		{
			return;
		}
		storage = value;
		this.RaisePropertyChanged(propertyName);
	}

	protected void RaisePropertyChanged([CallerMemberName] string? propertyName = null)
	{
		Application.Current?.Dispatcher.Invoke(() =>
		{
			this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		});
	}

	protected void OnModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
	{
		this.RaisePropertyChanged(e.PropertyName);
	}
}
