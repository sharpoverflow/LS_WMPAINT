using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using System.Linq;

public class WindowFinder
{
    // WinAPI

    [DllImport("user32.dll", SetLastError = true)]
    public static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

    [DllImport("user32.dll", SetLastError = true)]
    public static extern int GetWindowThreadProcessId(IntPtr hWnd, out int lpdwProcessId);

    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    public static extern int GetWindowText(IntPtr hWnd, System.Text.StringBuilder lpString, int nMaxCount);

    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    public static extern int GetClassName(IntPtr hWnd, System.Text.StringBuilder lpClassName, int nMaxCount);

    public static List<WindowInfo> GetWindowParamsByPid(int pid)
    {
        var result = new List<WindowInfo>();
        var process = Process.GetProcessById(pid);

        foreach (ProcessThread thread in process.Threads)
        {
            EnumThreadWindows(thread.Id, (hWnd, lParam) =>
            {
                int windowPid;
                GetWindowThreadProcessId(hWnd, out windowPid);

                if (windowPid == pid)
                {
                    var className = new System.Text.StringBuilder(256);
                    GetClassName(hWnd, className, className.Capacity);

                    var windowText = new System.Text.StringBuilder(256);
                    GetWindowText(hWnd, windowText, windowText.Capacity);

                    result.Add(new WindowInfo
                    {
                        Handle = hWnd,
                        ClassName = className.ToString(),
                        WindowName = windowText.ToString()
                    });
                }
                return true;
            }, IntPtr.Zero);
        }
        return result;
    }

    public static List<int> FindProcessIdsByName(string processName)
    {
        return Process.GetProcessesByName(processName)
                     .Select(p => p.Id)
                     .ToList();
    }

    private delegate bool EnumThreadDelegate(IntPtr hWnd, IntPtr lParam);

    [DllImport("user32.dll")]
    static extern bool EnumThreadWindows(int dwThreadId, EnumThreadDelegate lpfn, IntPtr lParam);

    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    public static extern IntPtr PostMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

    public const uint WM_PAINT = 0x000F;
}

public class WindowInfo
{
    public IntPtr Handle { get; set; }
    public string ClassName { get; set; }
    public string WindowName { get; set; }

    public override string ToString()
    {
        return $"Handle: 0x{Handle.ToInt64():X8}, Class: {ClassName}, Title: {WindowName}";
    }
}

//class Program
//{
//    static void Main(string[] args)
//    {
//        Console.Write("输入目标PID: ");
//        if (int.TryParse(Console.ReadLine(), out int pid))
//        {
//            try
//            {
//                var windows = WindowFinder.GetWindowParamsByPid(pid);
//                Console.WriteLine($"找到 {windows.Count} 个窗口:");
//                foreach (var win in windows)
//                {
//                    Console.WriteLine(win);
//                    Console.WriteLine($"FindWindow调用示例:");
//                    Console.WriteLine($"  FindWindow(\"{win.ClassName}\", null)");
//                    Console.WriteLine($"  FindWindow(null, \"{win.WindowName}\")");
//                    Console.WriteLine($"  FindWindow(\"{win.ClassName}\", \"{win.WindowName}\")");
//                    Console.WriteLine();
//                }
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine($"错误: {ex.Message}");
//            }
//        }
//        else
//        {
//            Console.WriteLine("无效的PID输入");
//        }
//        Console.ReadKey();
//    }
//}