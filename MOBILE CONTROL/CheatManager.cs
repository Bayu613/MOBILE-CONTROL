using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace MOBILE_CONTROL
{
    public static class CheatManager
    {
        // Ambil variabel logs agar bisa dibaca Web Server
        public static string StatusLogs = "Ready";

        // --- BAGIAN 1: P/INVOKE (PINDAHKAN DARI FORM1) ---
        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern IntPtr OpenProcess(uint processAccess, bool bInheritHandle, int processId);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern IntPtr GetProcAddress(IntPtr hModule, string lpProcName);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
        public static extern IntPtr GetModuleHandle(string lpModuleName);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern IntPtr VirtualAllocEx(IntPtr hProcess, IntPtr lpAddress, uint dwSize, uint flAllocationType, uint flProtect);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool WriteProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, uint nSize, out uint lpNumberOfBytesWritten);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern IntPtr CreateRemoteThread(IntPtr hProcess, IntPtr lpThreadAttributes, uint dwStackSize, IntPtr lpStartAddress, IntPtr lpParameter, uint dwCreationFlags, out uint lpThreadId);

        // --- BAGIAN 2: LOGIKA INJEKSI (CORE) ---

        // Fungsi untuk Download DLL dari GitHub
        public static async Task DownloadDll()
        {
            string path = @"C:\Windows\Temp\AotBst.dll";
            using (HttpClient client = new HttpClient())
            {
                byte[] data = await client.GetByteArrayAsync("https://raw.githubusercontent.com/subhajit0019-dot/AotBst.dll/refs/heads/main/AotBst.dll");
                File.WriteAllBytes(path, data);
            }
        }

        // Fungsi untuk Ekstrak DLL dari Resource Internal (esp11)
        public static void ExtractInternalResources()
        {
            string outputDir = @"C:\Windows\Temp";
            string[] resources = Assembly.GetExecutingAssembly().GetManifestResourceNames();
            var targets = new[] { "cimgui.dll", "Client.dll" };

            foreach (var name in targets)
            {
                var resName = resources.FirstOrDefault(r => r.EndsWith(name));
                if (resName == null) continue;
                using (Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream(resName))
                {
                    using (FileStream fs = new FileStream(Path.Combine(outputDir, name), FileMode.Create))
                        s.CopyTo(fs);
                }
            }
        }

        // Fungsi Utama yang dipanggil Remote Server
        // Pastikan ini Task, bukan void
        public static async Task StartEspSequence()
        {
            await DownloadDll(); // Program akan MENUNGGU sampai download 100% selesai
            ExtractInternalResources();
            await Task.Delay(1000); // Beri jeda tambahan untuk I/O disk
            RunInjection();
        }

        private static bool RunInjection()
        {
            string processName = "HD-Player";
            Process[] target = Process.GetProcessesByName(processName);
            if (target.Length == 0) return false;

            IntPtr hProcess = OpenProcess(0x001F0FFF, false, target[0].Id);
            if (hProcess == IntPtr.Zero) return false;

            // Panggil InjectDLL static (pindahkan logika InjectDLL kamu ke sini)
            bool dll1 = DoInject(hProcess, @"C:\Windows\Temp\cimgui.dll");
            bool dll2 = DoInject(hProcess, @"C:\Windows\Temp\AotBst.dll");

            return dll1 && dll2;
        }

        private static bool DoInject(IntPtr hProcess, string path)
        {
            IntPtr alloc = VirtualAllocEx(hProcess, IntPtr.Zero, (uint)(path.Length + 1), 0x1000 | 0x2000, 0x40);
            byte[] bytes = Encoding.ASCII.GetBytes(path);
            WriteProcessMemory(hProcess, alloc, bytes, (uint)bytes.Length, out _);
            IntPtr loadLib = GetProcAddress(GetModuleHandle("kernel32.dll"), "LoadLibraryA");
            IntPtr thread = CreateRemoteThread(hProcess, IntPtr.Zero, 0, loadLib, alloc, 0, out _);
            return thread != IntPtr.Zero;
        }
    }
}
