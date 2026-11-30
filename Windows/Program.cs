using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using RDPShadow.Forms;

namespace RDPShadow
{
    static class Program
    {
        private const string AppMutexName = "Local\\RDPShadow_SingleInstance_Mutex";
        private static Mutex _appMutex;

        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern bool BringWindowToTop(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        [DllImport("user32.dll")]
        private static extern bool AttachThreadInput(uint idAttach, uint idAttachTo, bool fAttach);

        [DllImport("kernel32.dll")]
        private static extern uint GetCurrentThreadId();

        [DllImport("user32.dll")]
        private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        private const int SW_RESTORE = 9;
        private const int SW_SHOW = 5;

        /// <summary>
        /// The main entry point for the RDPShadow application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            bool createdNew;
            try
            {
                _appMutex = new Mutex(true, AppMutexName, out createdNew);
            }
            catch
            {
                createdNew = true;
            }

            if (!createdNew)
            {
                // Another instance of RDP Shadow is already running on this machine
                ActivateExistingInstance();
                return;
            }

            try
            {
                EnsureDependencies();
                RunApplication();
            }
            finally
            {
                if (_appMutex != null)
                {
                    try { _appMutex.ReleaseMutex(); } catch { }
                    _appMutex.Dispose();
                }
            }
        }

        private static void ActivateExistingInstance()
        {
            try
            {
                Process current = Process.GetCurrentProcess();
                IntPtr targetHwnd = IntPtr.Zero;

                // Check processes with candidate names (installed executable, portable, or current process name)
                string[] candidateNames = { current.ProcessName, "RDPShadow", "RDP_Shadow_v1.0.0_x64_AMD_Portable" };
                foreach (string name in candidateNames)
                {
                    foreach (Process p in Process.GetProcessesByName(name))
                    {
                        if (p.Id != current.Id && p.MainWindowHandle != IntPtr.Zero)
                        {
                            targetHwnd = p.MainWindowHandle;
                            break;
                        }
                    }
                    if (targetHwnd != IntPtr.Zero) break;
                }

                if (targetHwnd == IntPtr.Zero)
                {
                    targetHwnd = FindWindow(null, "RDP Shadow");
                }

                if (targetHwnd != IntPtr.Zero)
                {
                    uint targetThread = GetWindowThreadProcessId(targetHwnd, out _);
                    uint currentThread = GetCurrentThreadId();

                    if (targetThread != 0 && targetThread != currentThread)
                    {
                        AttachThreadInput(currentThread, targetThread, true);
                        BringWindowToTop(targetHwnd);
                        ShowWindow(targetHwnd, SW_RESTORE);
                        SetForegroundWindow(targetHwnd);
                        AttachThreadInput(currentThread, targetThread, false);
                    }
                    else
                    {
                        BringWindowToTop(targetHwnd);
                        ShowWindow(targetHwnd, SW_RESTORE);
                        SetForegroundWindow(targetHwnd);
                    }
                }
            }
            catch { }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void RunApplication()
        {
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) =>
            {
                MessageBox.Show($"Application Error: {e.Exception.Message}", "RDP Shadow", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            };

            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
            {
                if (e.ExceptionObject is Exception ex)
                {
                    MessageBox.Show($"Fatal Error: {ex.Message}", "RDP Shadow Fatal", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }

        private static void EnsureDependencies()
        {
            // Hook AssemblyResolve to load dependencies strictly and securely from internal embedded resources.
            // This completely eliminates DLL planting / hijacking risks in user-writable directories.
            AppDomain.CurrentDomain.AssemblyResolve += (sender, args) =>
            {
                try
                {
                    string assemblyName = new AssemblyName(args.Name).Name;
                    string resourceName = "RDPShadow.lib." + assemblyName + ".dll";

                    using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName))
                    {
                        if (stream == null) return null;
                        byte[] assemblyData = new byte[stream.Length];
                        stream.Read(assemblyData, 0, assemblyData.Length);
                        return Assembly.Load(assemblyData);
                    }
                }
                catch
                {
                    return null;
                }
            };
        }
    }
}
