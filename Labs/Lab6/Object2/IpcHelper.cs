using System;
using System.Runtime.InteropServices;
using System.Text;

namespace Lab6Ipc
{
    public static class IpcHelper
    {
        public const int WM_COPYDATA = 0x004A;
        public const int WM_USER = 0x0400;

        public const int MSG_OBJ2_DONE = WM_USER + 101;
        public const int MSG_OBJ3_START = WM_USER + 102;
        public const int MSG_OBJ3_DONE = WM_USER + 103;
        public const int MSG_CLOSE_ALL = WM_USER + 104;

        [StructLayout(LayoutKind.Sequential)]
        public struct COPYDATASTRUCT
        {
            public IntPtr dwData;
            public int cbData;
            public IntPtr lpData;
        }

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern IntPtr SendMessage(IntPtr hWnd, int Msg, IntPtr wParam, ref COPYDATASTRUCT lParam);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern bool PostMessage(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern IntPtr FindWindow(string? lpClassName, string lpWindowName);

        [DllImport("user32.dll")]
        public static extern bool SetForegroundWindow(IntPtr hWnd);

        public static void SendString(IntPtr targetHwnd, string text)
        {
            byte[] bytes = Encoding.Unicode.GetBytes(text + "\0");
            IntPtr ptr = Marshal.AllocHGlobal(bytes.Length);
            try
            {
                Marshal.Copy(bytes, 0, ptr, bytes.Length);
                COPYDATASTRUCT cds = new COPYDATASTRUCT
                {
                    dwData = IntPtr.Zero,
                    cbData = bytes.Length,
                    lpData = ptr
                };
                SendMessage(targetHwnd, WM_COPYDATA, IntPtr.Zero, ref cds);
            }
            finally
            {
                Marshal.FreeHGlobal(ptr);
            }
        }

        public static string? ReadString(IntPtr lParam)
        {
            COPYDATASTRUCT cds = Marshal.PtrToStructure<COPYDATASTRUCT>(lParam);
            if (cds.lpData == IntPtr.Zero || cds.cbData <= 0) return null;
            return Marshal.PtrToStringUni(cds.lpData);
        }
    }
}