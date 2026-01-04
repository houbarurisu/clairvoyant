using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Clairvoyant;
internal class WindowListModel : NotifyPropertyChangedBase
{
	private readonly Dictionary<nint, WindowStyle> _windowStyles = new Dictionary<nint, WindowStyle>();
	public IEnumerable<WindowStyle> WindowStyles
	{
		get { return this._windowStyles.Values; }
	}
	private readonly HashSet<nint> _detectedWindows = new HashSet<nint>();

	private static readonly TimeSpan MIN_PERIOD = TimeSpan.FromMilliseconds(200);
	private readonly Timer _timer;
	private TimeSpan _period;
	public TimeSpan Period
	{
		get { return this._period; }
		set
		{
			if (this.SetProperty(ref this._period, value))
			{
				this._timer.Change(value, value);
			}
		}
	}

	private readonly object _updateLock = new object();
	private bool _isUpdating = false;

	private bool _isClearRequested = false;
	public bool IsClearRequested
	{
		get { return this._isClearRequested; }
		private set { this.SetProperty(ref this._isClearRequested, value); }
	}

	public event EventHandler<WindowStyle>? WindowStyleAdded;
	public event EventHandler<WindowStyle>? WindowStyleRemoved;
	public event EventHandler? WindowStyleCleared;

	private delegate bool WNDENUMPROC(IntPtr hWnd, IntPtr lParam);
	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool EnumWindows(WNDENUMPROC lpEnumFunc, IntPtr lParam);

	public WindowListModel() : this(MIN_PERIOD) { }
	public WindowListModel(TimeSpan period)
	{
		this._period = period;
		this._timer = new Timer(this.Update, null, period, period);
	}

	private bool EnumWindowsCallback(nint hWnd, nint lParam)
	{
		if (this._windowStyles.TryGetValue(hWnd, out WindowStyle? value))
		{
			value.Update();
			this._detectedWindows.Add(hWnd);
		}
		else
		{
			if (WindowStyle.CollectWindowStyleData(hWnd, (WindowStyle.FaultCase) lParam.ToInt32(), out int processId, out bool hasError, out string title, out bool isTransparent, out bool isTopMost, out byte opacity))
			{
				this._windowStyles[hWnd] = new WindowStyle(hWnd, processId, hasError, title, isTransparent, isTopMost, opacity);
				this.WindowStyleAdded?.Invoke(this, this._windowStyles[hWnd]);
				this._detectedWindows.Add(hWnd);
			}
		}
		return true;
	}

	public void RequestClear()
	{
		this.IsClearRequested = true;
	}

	private void Update(object? state)
	{
		if (this._isUpdating)
		{
			return;
		}
		lock (this._updateLock)
		{
			if (this._isUpdating)
			{
				return;
			}
			this._isUpdating = true;
		}
		if (this.IsClearRequested)
		{
			this._windowStyles.Clear();
			this.WindowStyleCleared?.Invoke(this, EventArgs.Empty);
			this.IsClearRequested = false;
		}
		this._detectedWindows.Clear();

		EnumWindows(this.EnumWindowsCallback, (nint) (WindowStyle.FaultCase.Hidden | WindowStyle.FaultCase.EmptyTitle | WindowStyle.FaultCase.ExStyleUnavailable));

		foreach (nint hWnd in this._windowStyles.Keys)
		{
			if (!this._detectedWindows.Contains(hWnd))
			{
				this.WindowStyleRemoved?.Invoke(this, this._windowStyles[hWnd]);
				this._windowStyles.Remove(hWnd);
			}
		}

		lock (this._updateLock)
		{
			this._isUpdating = false;
		}
	}
}
