using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Clairvoyant;

public class AlwaysExecutableCommand : ICommand
{
	public event EventHandler? CanExecuteChanged;
	private readonly Action _action;

	public AlwaysExecutableCommand(Action action)
	{
		this._action = action;
	}

	public bool CanExecute(object? parameter)
	{
		return true;
	}

	public void Execute(object? parameter)
	{
		this._action.Invoke();
	}
}

public class DelegateCommand : ICommand
{
	public event EventHandler? CanExecuteChanged;
	private readonly Func<bool> _canExecute;
	private readonly Action _action;

	public DelegateCommand(Func<bool> canExecute, Action action)
	{
		this._canExecute = canExecute;
		this._action = action;
	}

	public bool CanExecute(object? parameter)
	{
		return this._canExecute.Invoke();
	}

	public void Execute(object? parameter)
	{
		this._action.Invoke();
	}

	public void RaiseCanExecuteChanged()
	{
		this.CanExecuteChanged?.Invoke(this, EventArgs.Empty);
	}
}

public class PropertyCommand : ICommand, IDisposable
{
	public event EventHandler? CanExecuteChanged;

	private readonly Func<bool> _funcCanExecute;
	private readonly Action _actionExecute;
	private readonly INotifyPropertyChanged _notifyPropertyChanged;
	private readonly HashSet<string> _propertyNames;

	private bool _isInitialized = false;
	private bool _canExecute;

	public PropertyCommand(Func<bool> canExecute, Action execute, INotifyPropertyChanged notifyPropertyChanged, params string[] propertyNames)
	{
		this._funcCanExecute = canExecute;
		this._actionExecute = execute;
		this._notifyPropertyChanged = notifyPropertyChanged;
		this._propertyNames = new HashSet<string>(propertyNames);
		this._notifyPropertyChanged.PropertyChanged += this.OnPropertyChanged;
	}

	public bool CanExecute(object? parameter)
	{
		if (!this._isInitialized)
		{
			this._canExecute = this._funcCanExecute.Invoke();
			this._isInitialized = true;
		}
		return this._canExecute;
	}

	public void Execute(object? parameter)
	{
		this._actionExecute.Invoke();
	}

	public void Dispose()
	{
		this._notifyPropertyChanged.PropertyChanged -= this.OnPropertyChanged;
	}

	private void OnPropertyChanged(object? sender, PropertyChangedEventArgs e)
	{
		if (sender == this._notifyPropertyChanged && (string.IsNullOrEmpty(e.PropertyName) || this._propertyNames.Contains(e.PropertyName)))
		{
			bool prev = this._canExecute;
			this._canExecute = this._funcCanExecute.Invoke();
			if (this._canExecute != prev)
				this.CanExecuteChanged?.Invoke(this, EventArgs.Empty);
		}
	}
}
