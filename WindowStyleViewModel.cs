using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Clairvoyant;
internal class WindowStyleViewModel : ViewModelBase
{
	private readonly WindowStyle _model;

	public nint WindowHandle
	{
		get { return this._model.WindowHandle; }
	}

	public int ProcessId
	{
		get { return this._model.ProcessId; }
	}

	public string ProcessName
	{
		get { return this._model.ProcessName; }
	}

	public bool HasError
	{
		get { return this._model.HasError; }
	}

	public string Title
	{
		get { return this._model.Title; }
	}

	public byte Opacity
	{
		get { return this._model.Opacity; }
		set { Task.Run(() => this._model.Opacity = value); }
	}

	public bool IsTransparent
	{
		get { return this._model.IsTransparent; }
		set { Task.Run(() => this._model.IsTransparent = value); }
	}

	public bool IsTopMost
	{
		get { return this._model.IsTopMost; }
		set { Task.Run(() => this._model.IsTopMost = value); }
	}

	public ICommand ActivateCommand { get; }

	public WindowStyleViewModel(WindowStyle model)
	{
		this._model = model;
		model.PropertyChanged += this.OnModelPropertyChanged;
		this.ActivateCommand = new AlwaysExecutableCommand(this.Activate);
	}

	private void Activate()
	{
		Task.Run(this._model.Activate);
	}
}
