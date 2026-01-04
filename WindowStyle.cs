using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Clairvoyant;
internal class WindowStyle : NotifyPropertyChangedBase
{
	public nint WindowHandle { get; }

	private int _processId;
	public int ProcessId
	{
		get { return this._processId; }
	}

	private string _processName = string.Empty;
	public string ProcessName
	{
		get { return this._processName; }
	}

	private bool _hasError = false;
	public bool HasError
	{
		get { return this._hasError; }
		private set { this.SetProperty(ref this._hasError, value); }
	}

	private string _title = string.Empty;
	public string Title
	{
		get { return this._title; }
	}

	private byte _opacity = byte.MaxValue;
	public byte Opacity
	{
		get { return this._opacity; }
		set
		{
			if (this._opacity != value)
			{
				bool isSuccessful = UpdateWindowExStyle(this.WindowHandle, WS_EX_LAYERED, true);
				if (!isSuccessful)
				{
					this.HasError = true;
					return;
				}
				isSuccessful = SetLayeredWindowAttributes(this.WindowHandle, 0, value, LWA_ALPHA);
				if (isSuccessful)
				{
					this.SetProperty(ref this._opacity, value);
				}
				this.HasError = !isSuccessful;
			}
		}
	}

	private bool _isTransparent = false;
	public bool IsTransparent
	{
		get { return this._isTransparent; }
		set
		{
			if (this._isTransparent != value)
			{
				bool isSuccessful = UpdateWindowExStyle(this.WindowHandle, WS_EX_TRANSPARENT, value);
				if (isSuccessful)
				{
					this.SetProperty(ref this._isTransparent, value);
				}
				this.HasError = !isSuccessful;
			}
		}
	}

	private bool _isTopMost = false;
	public bool IsTopMost
	{
		get { return this._isTopMost; }
		set
		{
			if (this._isTopMost != value)
			{
				bool isSuccessful = SetWindowPos(this.WindowHandle, value ? HWND_TOPMOST : HWND_NOTOPMOST, 0, 0, 0, 0, SWP_NOACTIVATE | SWP_NOMOVE | SWP_NOSIZE);
				if (isSuccessful)
				{
					this.SetProperty(ref this._isTopMost, value);
				}
				this.HasError = !isSuccessful;
			}
		}
	}

	public WindowStyle(nint windowHandle, int processId, bool hasError, string title, bool isTransparent, bool isTopMost, byte opacity)
	{
		this.WindowHandle = windowHandle;
		this._processId = processId;
		this._hasError = hasError;
		this._title = title;
		this._isTransparent = isTransparent;
		this._isTopMost = isTopMost;
		this._opacity = opacity;
		this._processName = Process.GetProcessById(processId).ProcessName;
	}


	private static readonly int WINDOW_TEXT_MAX_COUNT = 2048;

	private const int ERROR_SUCCESS = 0;

	private const int GWL_EXSTYLE = -20;

	private const IntPtr WS_EX_LAYERED     = 0x00080000;
	private const IntPtr WS_EX_TOPMOST     = 0x00000008;
	private const IntPtr WS_EX_TRANSPARENT = 0x00000020;

	private const int LWA_ALPHA    = 0x00000002;

	private const IntPtr HWND_NOTOPMOST = -2;
	private const IntPtr HWND_TOP = 0;
	private const IntPtr HWND_TOPMOST = -1;

	private const uint SWP_NOACTIVATE = 0x0010;
	private const uint SWP_NOMOVE     = 0x0002;
	private const uint SWP_NOSIZE     = 0x0001;

	[DllImport("user32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool IsWindow(IntPtr hWnd);
	[DllImport("user32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool IsWindowVisible(IntPtr hWnd);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern int GetWindowThreadProcessId(IntPtr hWnd, out int dwProcessId);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

	[DllImport("user32.dll",  SetLastError = true)]
	private static extern IntPtr GetWindowLongPtr(IntPtr hWnd, int nIndex);
	[DllImport("user32.dll", SetLastError = true)]
	private static extern IntPtr SetWindowLongPtr(IntPtr hWnd, int nIndex, IntPtr dwNewLong);

	[DllImport("user32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool GetLayeredWindowAttributes(IntPtr hWnd, out int crKey, out byte bAlpha, out int dwFlags);
	[DllImport("user32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool SetLayeredWindowAttributes(IntPtr hWnd, int crKey, byte bAlpha, int dwFlags);

	[DllImport("user32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

	[DllImport("user32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool SetForegroundWindow(IntPtr hWnd);

	private static bool CheckedGetWindowLongPtr(IntPtr hWnd, int nIndex, out IntPtr dwLong)
	{
		dwLong = GetWindowLongPtr(hWnd, nIndex);
		if (dwLong != IntPtr.Zero || Marshal.GetLastWin32Error() == ERROR_SUCCESS)
		{
			return true;
		}
		return false;
	}

	private static bool CheckedSetWindowLongPtr(IntPtr hWnd, int nIndex, IntPtr dwNewLong)
	{
		IntPtr dwRetLong;
		dwRetLong = SetWindowLongPtr(hWnd, nIndex, dwNewLong);
		if (dwRetLong == dwNewLong)
		{
			return true;
		}
		return false;
	}

	private static bool UpdateWindowExStyle(IntPtr hWnd, IntPtr dwUpdate, bool sets)
	{
		bool isSuccessful;
		isSuccessful = CheckedGetWindowLongPtr(hWnd, GWL_EXSTYLE, out IntPtr dwCurLong);
		if (!isSuccessful)
		{
			return false;
		}
		isSuccessful = CheckedSetWindowLongPtr(hWnd, GWL_EXSTYLE, sets ? (dwCurLong | dwUpdate) : (dwCurLong & ~dwUpdate));
		return isSuccessful;
	}


	public static bool CollectWindowStyleData(nint windowHandle, FaultCase faultCases, out int processId, out bool hasError, out string title, out bool isTransparent, out bool isTopMost, out byte opacity)
	{
		bool isSuccessful;
		processId = 0;
		title = string.Empty;
		isTransparent = false;
		isTopMost = false;
		opacity = byte.MaxValue;
		hasError = false;

		if (!IsWindowVisible(windowHandle) && (faultCases & FaultCase.Hidden) == FaultCase.Hidden)
		{
			return false;
		}

		GetWindowThreadProcessId(windowHandle, out processId);
		if (processId == 0)
		{
			return false;
		}

		StringBuilder sb = new StringBuilder(WINDOW_TEXT_MAX_COUNT);
		isSuccessful = GetWindowText(windowHandle, sb, sb.Capacity) != 0;
		if (!isSuccessful)
		{
			if ((faultCases & FaultCase.EmptyTitle) == FaultCase.EmptyTitle)
			{
				return false;
			}
			if (Marshal.GetLastWin32Error() != ERROR_SUCCESS)
			{
				hasError = true;
			}
		}
		title = sb.ToString();

		isSuccessful = CheckedGetWindowLongPtr(windowHandle, GWL_EXSTYLE, out nint dwLong);
		if (!isSuccessful)
		{
			hasError = true;
			if ((faultCases & FaultCase.ExStyleUnavailable) == FaultCase.ExStyleUnavailable)
			{
				return false;
			}
		}
		else
		{
			isTransparent = (dwLong & WS_EX_TRANSPARENT) != 0;
			isTopMost = (dwLong & WS_EX_TOPMOST) != 0;
		}

		isSuccessful = UpdateWindowExStyle(windowHandle, WS_EX_LAYERED, true);
		if (!isSuccessful)
		{
			hasError = true;
			if ((faultCases & FaultCase.LayeredWindowUnavailable) == FaultCase.LayeredWindowUnavailable)
			{
				return false;
			}
		}
		if (isSuccessful)
		{
			isSuccessful = GetLayeredWindowAttributes(windowHandle, out _, out byte bAlpha, out int dwFlags);
			if (isSuccessful && (dwFlags & LWA_ALPHA) != 0)
			{
				opacity = bAlpha;
			}
			else
			{
				opacity = byte.MaxValue;
			}
		}

		return true;
	}

	public bool Update()
	{
		bool isSuccessful;
		isSuccessful = CollectWindowStyleData(this.WindowHandle, FaultCase.None, out int processId, out bool hasError, out string title, out bool isTransparent, out bool isTopMost, out byte opacity);
		if (isSuccessful)
		{
			if (this._processId != processId)
			{
				this._processName = Process.GetProcessById(processId).ProcessName;
			}
			this._processId = processId;
			this._title = title;
			this._isTransparent = isTransparent;
			this._isTopMost = isTopMost;
			this._opacity = opacity;
			this.RaisePropertyChanged(null);
		}
		else
		{
			this._hasError = true;
		}
		return isSuccessful;
	}

	public bool Activate()
	{
		bool isSuccessful;
		// isSuccessful = SetWindowPos(this.WindowHandle, HWND_TOP, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE);
		isSuccessful = SetForegroundWindow(this.WindowHandle);
		this._hasError = !isSuccessful;
		return isSuccessful;
	}

	public enum FaultCase : int
	{
		None = 0x00,
		Hidden = 0x01,
		EmptyTitle = 0x02,
		ExStyleUnavailable = 0x04,
		LayeredWindowUnavailable = 0x08,
	}
}
