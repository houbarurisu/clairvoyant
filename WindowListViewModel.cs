using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace Clairvoyant;
internal class WindowListViewModel : ViewModelBase
{
	private readonly WindowListModel _model;
	private readonly Dictionary<nint, WindowStyleViewModel> _windowDictionary;
	private readonly ObservableCollection<WindowStyleViewModel> _windowList;
	public ReadOnlyObservableCollection<WindowStyleViewModel> WindowList { get; }

	public bool IsClearRequested
	{
		get { return this._model.IsClearRequested; }
	}
	public ICommand ReloadCommand { get; }

	public WindowListViewModel(WindowListModel model)
	{
		this._model = model;
		this._windowDictionary = new Dictionary<nint, WindowStyleViewModel>(model.WindowStyles.Select(ws => new KeyValuePair<nint, WindowStyleViewModel>(ws.WindowHandle, new WindowStyleViewModel(ws))));
		this._windowList = new ObservableCollection<WindowStyleViewModel>(this._windowDictionary.Values);
		this.WindowList = new ReadOnlyObservableCollection<WindowStyleViewModel>(this._windowList);
		model.WindowStyleAdded += this.OnWindowStyleAdded;
		model.WindowStyleRemoved += this.OnWindowStyleRemoved;
		model.WindowStyleCleared += this.OnWindowStyleCleared;
		this.ReloadCommand = new PropertyCommand(() => !this.IsClearRequested, () => Task.Run(this._model.RequestClear), this, nameof(this.IsClearRequested));
	}

	private void OnWindowStyleAdded(object? sender, WindowStyle windowStyle)
	{
		WindowStyleViewModel wsvm = new WindowStyleViewModel(windowStyle);
		this._windowDictionary[windowStyle.WindowHandle] = wsvm;
		Application.Current.Dispatcher?.Invoke(() =>
		{
			this._windowList.Add(wsvm);
		});
	}

	private void OnWindowStyleRemoved(object? sender, WindowStyle windowStyle)
	{
		if (this._windowDictionary.TryGetValue(windowStyle.WindowHandle, out WindowStyleViewModel? wsvm))
		{
			this._windowDictionary.Remove(windowStyle.WindowHandle);
			Application.Current?.Dispatcher.Invoke(() =>
			{
				this._windowList.Remove(wsvm);
			});
		}
	}

	private void OnWindowStyleCleared(object? sender, EventArgs e)
	{
		this._windowDictionary.Clear();
		Application.Current?.Dispatcher.Invoke(() =>
		{
			this._windowList.Clear();
		});
	}
}
