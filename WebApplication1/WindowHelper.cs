using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

public static class WindowHelper
{
    [DllImport("user32.dll")]
    private static extern bool SetForegroundWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

    [DllImport("user32.dll")]
    private static extern long LoadKeyboardLayout(string pwszKLID, uint Flags);

    private const int SW_SHOWMAXIMIZED = 3;
    private const uint KLF_ACTIVATE = 1;

    // --- Kodi ---
    public static void LaunchOrRestartKodi(string kodiPath = @"C:\Program Files\Kodi\Kodi.exe")
    {
        try
        {
            foreach (var p in Process.GetProcessesByName("Kodi"))
            {
                p.Kill();
                p.WaitForExit();
            }

            Process.Start(kodiPath);

            Task.Delay(1500).Wait();
            BringKodiToFront();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error LaunchOrRestartKodi: " + ex.Message);
        }
    }

    public static void BringKodiToFront()
    {
        var processes = Process.GetProcessesByName("Kodi");
        if (processes.Length > 0)
        {
            var kodi = processes[0];
            IntPtr handle = kodi.MainWindowHandle;
            if (handle != IntPtr.Zero)
            {
                ShowWindow(handle, SW_SHOWMAXIMIZED);
                SetForegroundWindow(handle);
            }
        }
    }

    // --- Chrome ---
    public static void BringChromeToFront()
    {
        var processes = Process.GetProcessesByName("chrome");
        if (processes.Length > 0)
        {
            var chrome = processes[0];
            IntPtr handle = chrome.MainWindowHandle;
            if (handle != IntPtr.Zero)
            {
                ShowWindow(handle, SW_SHOWMAXIMIZED);
                SetForegroundWindow(handle);
            }
        }
    }

    // --- Keyboard layout ---
    // Англійська (США) = "00000409"
    public static void SetEnglishLayout()
    {
        LoadKeyboardLayout("00000409", KLF_ACTIVATE);
    }
}
