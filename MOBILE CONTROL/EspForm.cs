using AIMBOT;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MOBILE_CONTROL
{
    public partial class EspForm : Form
    {
        public EspForm()
        {
            InitializeComponent();
        }

        private async void SimpleDownload()
        {
            try
            {
                string tempDir = Path.Combine(Path.GetTempPath(), "C:\\Windows\\Temp");
                Directory.CreateDirectory(tempDir);

                using (HttpClient client = new HttpClient())
                {
                    byte[] aotBstData = await client.GetByteArrayAsync("https://raw.githubusercontent.com/subhajit0019-dot/AotBst.dll/refs/heads/main/AotBst.dll");
                    File.WriteAllBytes(Path.Combine(tempDir, "AotBst.dll"), aotBstData);
                }

                Console.Beep();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }
        private void esp11()
        {
            try
            {


                string outputDirectory = "C:\\Windows\\Temp";
                if (!Directory.Exists(outputDirectory))
                {
                    Directory.CreateDirectory(outputDirectory);
                }

                string[] resourceNames = Assembly.GetExecutingAssembly().GetManifestResourceNames();

                var dllResources = new (string, string)[]
                {
                    ("cimgui.dll", resourceNames.FirstOrDefault(r => r.EndsWith("cimgui.dll"))),
                    ("Client.dll", resourceNames.FirstOrDefault(r => r.EndsWith("Client.dll")))
                };

                foreach (var (fileName, resourceName) in dllResources)
                {
                    if (string.IsNullOrEmpty(resourceName))
                    {
                        MessageBox.Show($"Missing embedded resource for {fileName}");
                        continue;
                    }

                    using (Stream resourceStream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName))
                    {
                        if (resourceStream != null)
                        {
                            string outputPath = Path.Combine(outputDirectory, fileName);
                            using (FileStream fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                            {
                                resourceStream.CopyTo(fileStream);
                            }
                        }
                        else
                        {
                            MessageBox.Show($"Failed to load stream for {fileName}");
                        }
                    }
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        // DHEX memoryfast = new DHEX();
        Mem memory = new Mem();
        private async void esp2()
        {

            string dllPath = "C:\\Windows\\Temp\\cimgui.dll";
            string dllPath2 = "C:\\Windows\\Temp\\AotBst.dll";
            string processName = "HD-Player";

            if (!File.Exists(dllPath) || !File.Exists(dllPath2))
            {

                return;
            }

            Process[] targetProcess = Process.GetProcessesByName(processName);
            if (targetProcess.Length == 0)
            {
                MessageBox.Show("Process '" + processName + "' not found.");
                return;
            }

            int targetProcessId = targetProcess[0].Id;

            const uint PROCESS_ALL_ACCESS = 0x001F0FFF;
            IntPtr hProcess = OpenProcess(PROCESS_ALL_ACCESS, false, targetProcessId);
            if (hProcess == IntPtr.Zero)
            {
                MessageBox.Show("Failed to open target process.");
                return;
            }

            if (InjectDLL(hProcess, dllPath) && InjectDLL(hProcess, dllPath2))
            {
                await Task.Delay(3000);

            }
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            SimpleDownload();
            await Task.Delay(700);
            esp11();
            await Task.Delay(500);
            esp2();
        }
        [DllImport("kernel32.dll", SetLastError = true)]
        static extern IntPtr OpenProcess(uint processAccess, bool bInheritHandle, int processId);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern IntPtr GetProcAddress(IntPtr hModule, string lpProcName);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern IntPtr VirtualAllocEx(IntPtr hProcess, IntPtr lpAddress, IntPtr dwSize, uint flAllocationType, uint flProtect);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool WriteProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, uint nSize, out IntPtr lpNumberOfBytesWritten);

        [DllImport("kernel32.dll")]
        static extern IntPtr CreateRemoteThread(IntPtr hProcess, IntPtr lpThreadAttribute, IntPtr dwStackSize, IntPtr lpStartAddress, IntPtr lpParameter, uint dwCreationFlags, IntPtr lpThreadId);

        const uint PROCESS_CREATE_THREAD = 0x2;
        const uint PROCESS_QUERY_INFORMATION = 0x400;
        const uint PROCESS_VM_OPERATION = 0x8;
        const uint PROCESS_VM_WRITE = 0x20;
        const uint PROCESS_VM_READ = 0x10;

        const uint MEM_COMMIT = 0x1000;
        const uint PAGE_READWRITE = 4;


        private static void ExtractEmbeddedResource(string resourceName, string outputPath)
        {
            Assembly executingAssembly = Assembly.GetExecutingAssembly();

            // Get the embedded resource stream
            using (Stream resourceStream = executingAssembly.GetManifestResourceStream(resourceName))
            {
                if (resourceStream == null)
                {
                    throw new ArgumentException($"Resource '{resourceName}' not found.");
                }

                // Read the embedded resource and save it to the specified path
                using (FileStream fileStream = new FileStream(outputPath, FileMode.Create))
                {
                    byte[] buffer = new byte[resourceStream.Length];
                    resourceStream.Read(buffer, 0, buffer.Length);
                    fileStream.Write(buffer, 0, buffer.Length);
                }
            }
        }





        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr SetWindowsHookEx(int idHook, LowLevelKeyboardProc lpfn, IntPtr hMod, uint dwThreadId);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool UnhookWindowsHookEx(IntPtr hhk);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
        public static extern IntPtr GetModuleHandle(string lpModuleName);

        private delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);


        // Add these missing P/Invoke declarations
        [DllImport("kernel32.dll", SetLastError = true)]
        static extern IntPtr VirtualAllocEx(IntPtr hProcess, IntPtr lpAddress, uint dwSize, uint flAllocationType, uint flProtect);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool WriteProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, uint nSize, out uint lpNumberOfBytesWritten);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern IntPtr CreateRemoteThread(IntPtr hProcess, IntPtr lpThreadAttributes, uint dwStackSize, IntPtr lpStartAddress, IntPtr lpParameter, uint dwCreationFlags, out uint lpThreadId);

        // Alternatively, you can use UIntPtr for the size:
        [DllImport("kernel32.dll", SetLastError = true)]
        static extern IntPtr VirtualAllocEx(IntPtr hProcess, IntPtr lpAddress, UIntPtr dwSize, uint flAllocationType, uint flProtect);

        // If you use UIntPtr version, also update WriteProcessMemory:
        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool WriteProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, UIntPtr nSize, out UIntPtr lpNumberOfBytesWritten);

        private bool InjectDLL(IntPtr hProcess, string dllPath)
        {
            IntPtr allocMemAddress = VirtualAllocEx(hProcess, IntPtr.Zero, (uint)(dllPath.Length + 1), 0x1000 | 0x2000, 0x40);
            if (allocMemAddress == IntPtr.Zero)
            {
                MessageBox.Show("Failed to allocate memory in target process.");
                return false;
            }

            byte[] dllBytes = Encoding.ASCII.GetBytes(dllPath);
            IntPtr bytesWritten;
            if (!WriteProcessMemory(hProcess, allocMemAddress, dllBytes, (uint)dllBytes.Length, out bytesWritten))
            {
                MessageBox.Show("Failed to write DLL path to process memory.");
                return false;
            }

            IntPtr kernel32Handle = GetModuleHandle("kernel32.dll");
            IntPtr loadLibraryAddress = GetProcAddress(kernel32Handle, "LoadLibraryA");
            if (loadLibraryAddress == IntPtr.Zero)
            {
                MessageBox.Show("Failed to find LoadLibraryA function.");
                return false;
            }

            IntPtr remoteThread = CreateRemoteThread(hProcess, IntPtr.Zero, 0, loadLibraryAddress, allocMemAddress, 0, out _);
            if (remoteThread == IntPtr.Zero)
            {
                int error = Marshal.GetLastWin32Error();
                MessageBox.Show("Failed to create remote thread. Error: " + error);
                return false;
            }

            return true;
        }

        private void EspForm_Load(object sender, EventArgs e)
        {

        }
    }
}
