using System.Runtime.InteropServices;

namespace RestaurantPOS.Services;

public static class RawPrinterHelper
{
    [DllImport("winspool.Drv", EntryPoint = "OpenPrinterA", SetLastError = true)]
    static extern bool OpenPrinter(string pPrinterName, out IntPtr phPrinter, IntPtr pDefault);

    [DllImport("winspool.Drv", EntryPoint = "ClosePrinter", SetLastError = true)]
    static extern bool ClosePrinter(IntPtr hPrinter);

    [DllImport("winspool.Drv", EntryPoint = "StartDocPrinterA", SetLastError = true)]
    static extern bool StartDocPrinter(IntPtr hPrinter, int level, IntPtr di);

    [DllImport("winspool.Drv", EntryPoint = "EndDocPrinter", SetLastError = true)]
    static extern bool EndDocPrinter(IntPtr hPrinter);

    [DllImport("winspool.Drv", EntryPoint = "StartPagePrinter", SetLastError = true)]
    static extern bool StartPagePrinter(IntPtr hPrinter);

    [DllImport("winspool.Drv", EntryPoint = "EndPagePrinter", SetLastError = true)]
    static extern bool EndPagePrinter(IntPtr hPrinter);

    [DllImport("winspool.Drv", EntryPoint = "WritePrinter", SetLastError = true)]
    static extern bool WritePrinter(IntPtr hPrinter, IntPtr pBytes, int dwCount, out int dwWritten);

    [StructLayout(LayoutKind.Sequential)]
    private class DOCINFOA
    {
        [MarshalAs(UnmanagedType.LPStr)] public string pDocName = "Receipt";
        [MarshalAs(UnmanagedType.LPStr)] public string pOutputFile = null!;
        [MarshalAs(UnmanagedType.LPStr)] public string pDataType = "RAW";
    }

    public static void SendBytesToPrinter(string printerName, byte[] bytes)
    {
        if (!OpenPrinter(printerName, out var hPrinter, IntPtr.Zero))
            throw new Exception("Cannot open printer: " + printerName);

        try
        {
            var di = new DOCINFOA();
            var diPtr = Marshal.AllocHGlobal(Marshal.SizeOf(di));
            Marshal.StructureToPtr(di, diPtr, false);

            if (!StartDocPrinter(hPrinter, 1, diPtr)) throw new Exception("StartDocPrinter failed.");
            if (!StartPagePrinter(hPrinter)) throw new Exception("StartPagePrinter failed.");

            var pUnmanaged = Marshal.AllocHGlobal(bytes.Length);
            Marshal.Copy(bytes, 0, pUnmanaged, bytes.Length);
            WritePrinter(hPrinter, pUnmanaged, bytes.Length, out _);
            Marshal.FreeHGlobal(pUnmanaged);

            EndPagePrinter(hPrinter);
            EndDocPrinter(hPrinter);
            Marshal.FreeHGlobal(diPtr);
        }
        finally
        {
            ClosePrinter(hPrinter);
        }
    }
}
