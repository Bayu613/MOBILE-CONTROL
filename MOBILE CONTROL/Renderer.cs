using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MOBILE_CONTROL
{
    public class Renderer
    {
        public static void TypeWrite(string text, int delay = 35)
        {
            foreach (char c in text)
            {
                Console.Write(c);
                Thread.Sleep(delay);
            }
            Console.WriteLine();
        }

        public static void TypeWrite2(string text, int delay = 35)
        {
            foreach (char c in text)
            {
                Console.Write(c);
                Thread.Sleep(delay);
            }
        }

        public static void Watermark()
        {
            Console.Title = "SUNARDEXPLOIT";


            Console.ForegroundColor = ConsoleColor.Blue;


            Console.WriteLine(@"
[ SUNARDXPLOIT ]
--------------------------------------------------
   ____ _   _ _   _   _   ____  ____  __  ____  _     ___ ___ _____ 
  / ___| | | | \ | | / \ |  _ \|  _ \ \ \/ /  _ \| |   / _ \_ _|_   _|
  \___ \ | | |  \| |/ _ \| |_) | | | | \  /| |_) | |  | | | | |  | |  
   ___) | |_| | |\  / ___ \  _ <| |_| | /  \|  __/| |__| |_| | |  | |  
  |____/ \___/|_| \/_/   \_\_| \_\____/ /_/\_\_|   |_____\___/___| |_|  
--------------------------------------------------
");

            Console.ResetColor();
        }











        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr GetConsoleWindow();

        [DllImport("user32.dll", EntryPoint = "GetWindowLongPtr", SetLastError = true)]
        private static extern IntPtr GetWindowLongPtr(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll", EntryPoint = "SetWindowLongPtr", SetLastError = true)]
        private static extern IntPtr SetWindowLongPtr(IntPtr hWnd, int nIndex, IntPtr dwNewLong);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter,
            int X, int Y, int cx, int cy, uint uFlags);

        private const int GWL_STYLE = -16;

        private const long WS_OVERLAPPEDWINDOW = 0x00CF0000;
        private const long WS_CAPTION = 0x00C00000;
        private const long WS_SYSMENU = 0x00080000;
        private const long WS_THICKFRAME = 0x00040000;  // resizable border
        private const long WS_MINIMIZEBOX = 0x00020000;
        private const long WS_MAXIMIZEBOX = 0x00010000;

        private const uint SWP_NOMOVE = 0x0002;
        private const uint SWP_NOSIZE = 0x0001;
        private const uint SWP_NOZORDER = 0x0004;
        private const uint SWP_FRAMECHANGED = 0x0020;



        public static void SetConsoleWindow()
        {
            try
            {
                // TOGGLE WINDOW SIZE
                int width = 100;
                int height = 30;

                Console.SetWindowSize(width, height);
                Console.SetBufferSize(width, height);

                IntPtr handle = GetConsoleWindow();
                IntPtr stylePtr = GetWindowLongPtr(handle, GWL_STYLE);
                long style = stylePtr.ToInt64();

                // Remove resizing and maximize bits, but keep caption, sysmenu, minimizebox
                style &= ~WS_THICKFRAME;   // Remove resizing border
                style &= ~WS_MAXIMIZEBOX;  // Remove maximize box

                SetWindowLongPtr(handle, GWL_STYLE, new IntPtr(style));

                SetWindowPos(handle, IntPtr.Zero, 0, 0, 0, 0,
                    SWP_NOMOVE | SWP_NOSIZE | SWP_NOZORDER | SWP_FRAMECHANGED);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed to set console window: " + ex.Message);
            }
        }

        //[DllImport("kernel32.dll")]
        //static extern IntPtr GetConsoleWindow();

        [DllImport("user32.dll")]
        static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        const int SW_HIDE = 0;

        public static void HideConsoleWindow()
        {
            var handle = GetConsoleWindow();
            ShowWindow(handle, SW_HIDE);
        }
    }
}
