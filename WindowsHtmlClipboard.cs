using System;
using System.Runtime.InteropServices;
using System.Text;

namespace CertExam_Studios_AlterNETUI_Test;

internal static class WindowsHtmlClipboard
{
    internal static string? Read()
    {
        uint format = RegisterClipboardFormat("HTML Format");
        if (format == 0 || !OpenClipboard(IntPtr.Zero)) return null;
        try
        {
            IntPtr data = GetClipboardData(format);
            if (data == IntPtr.Zero) return null;
            ulong capacity = GlobalSize(data).ToUInt64();
            if (capacity == 0 || capacity > 32 * 1024 * 1024) return null;
            IntPtr pointer = GlobalLock(data);
            if (pointer == IntPtr.Zero) return null;
            try
            {
                var bytes = new byte[(int)capacity];
                Marshal.Copy(pointer, bytes, 0, bytes.Length);
                int end = Array.IndexOf(bytes, (byte)0);
                return Encoding.UTF8.GetString(bytes, 0, end < 0 ? bytes.Length : end);
            }
            finally { GlobalUnlock(data); }
        }
        finally { CloseClipboard(); }
    }

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern uint RegisterClipboardFormat(string format);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool OpenClipboard(IntPtr window);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool CloseClipboard();

    [DllImport("user32.dll")]
    private static extern IntPtr GetClipboardData(uint format);

    [DllImport("kernel32.dll")]
    private static extern UIntPtr GlobalSize(IntPtr memory);

    [DllImport("kernel32.dll")]
    private static extern IntPtr GlobalLock(IntPtr memory);

    [DllImport("kernel32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GlobalUnlock(IntPtr memory);
}
