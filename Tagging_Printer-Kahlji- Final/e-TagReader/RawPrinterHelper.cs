using System;
using System.Runtime.InteropServices;
using System.Text;

namespace _2CQR
{
    public static class RawPrinterHelper
    {
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
        public class DOC_INFO_1
        {
            [MarshalAs(UnmanagedType.LPStr)]
            public string pDocName;

            [MarshalAs(UnmanagedType.LPStr)]
            public string pOutputFile;

            [MarshalAs(UnmanagedType.LPStr)]
            public string pDataType;
        }

        [DllImport("winspool.Drv", EntryPoint = "OpenPrinterA", SetLastError = true, CharSet = CharSet.Ansi, ExactSpelling = true)]
        public static extern bool OpenPrinter(string src, out IntPtr hPrinter, IntPtr pd);

        [DllImport("winspool.Drv", EntryPoint = "ClosePrinter", SetLastError = true, ExactSpelling = true)]
        public static extern bool ClosePrinter(IntPtr hPrinter);

        [DllImport("winspool.Drv", EntryPoint = "StartDocPrinterA", SetLastError = true, CharSet = CharSet.Ansi, ExactSpelling = true)]
        public static extern bool StartDocPrinter(IntPtr hPrinter, int level, [In, MarshalAs(UnmanagedType.LPStruct)] DOC_INFO_1 di);

        [DllImport("winspool.Drv", EntryPoint = "EndDocPrinter", SetLastError = true, ExactSpelling = true)]
        public static extern bool EndDocPrinter(IntPtr hPrinter);

        [DllImport("winspool.Drv", EntryPoint = "StartPagePrinter", SetLastError = true, ExactSpelling = true)]
        public static extern bool StartPagePrinter(IntPtr hPrinter);

        [DllImport("winspool.Drv", EntryPoint = "EndPagePrinter", SetLastError = true, ExactSpelling = true)]
        public static extern bool EndPagePrinter(IntPtr hPrinter);

        [DllImport("winspool.Drv", EntryPoint = "WritePrinter", SetLastError = true, ExactSpelling = true)]
        public static extern bool WritePrinter(IntPtr hPrinter, IntPtr pBytes, int dwCount, out int dwWritten);

        public static bool SendStringToPrinter(string printerName, string data)
        {
            if (string.IsNullOrWhiteSpace(printerName))
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "Printer name is null or empty.");
                throw new ArgumentException("Printer name cannot be null or empty.", nameof(printerName));
            }

            IntPtr hPrinter;
            bool success = false;

            // Prepare DOC_INFO_1 structure
            DOC_INFO_1 docInfo = new DOC_INFO_1
            {
                pDocName = "Raw Label Print",
                pOutputFile = null,
                pDataType = "RAW"
            };

            IntPtr pBytes = Marshal.StringToCoTaskMemAnsi(data);

            try
            {
                //DC.ErrorLogFile(DC.ERRFILELOC, $"Attempting to open printer: {printerName}");

                if (!OpenPrinter(printerName.Normalize(), out hPrinter, IntPtr.Zero))
                {
                    int err = Marshal.GetLastWin32Error();
                    DC.ErrorLogFile(DC.ERRFILELOC, $"Failed to open printer '{printerName}'. Error code: {err}");
                    throw new ApplicationException("Failed to open printer: " + printerName);
                }

                DC.ErrorLogFile(DC.ERRFILELOC, $"Printer '{printerName}' opened successfully.");

                if (StartDocPrinter(hPrinter, 1, docInfo))
                {
                    //DC.ErrorLogFile(DC.ERRFILELOC, "StartDocPrinter succeeded.");

                    if (StartPagePrinter(hPrinter))
                    {
                        //DC.ErrorLogFile(DC.ERRFILELOC, "StartPagePrinter succeeded. Writing data to printer...");

                        if (!WritePrinter(hPrinter, pBytes, data.Length, out int bytesWritten))
                        {
                            int err = Marshal.GetLastWin32Error();
                            DC.ErrorLogFile(DC.ERRFILELOC, $"WritePrinter failed. Error code: {err}");
                        }
                        else
                        {
                            DC.ErrorLogFile(DC.ERRFILELOC, $"Data written to printer successfully. Bytes written: {bytesWritten}");
                        }

                        EndPagePrinter(hPrinter);
                        //DC.ErrorLogFile(DC.ERRFILELOC, "EndPagePrinter executed successfully.");
                    }
                    else
                    {
                        int err = Marshal.GetLastWin32Error();
                        DC.ErrorLogFile(DC.ERRFILELOC, $"StartPagePrinter failed. Error code: {err}");
                    }

                    EndDocPrinter(hPrinter);
                    //DC.ErrorLogFile(DC.ERRFILELOC, "EndDocPrinter executed successfully.");

                    success = true;
                }
                else
                {
                    int errorCode = Marshal.GetLastWin32Error();
                    DC.ErrorLogFile(DC.ERRFILELOC, $"StartDocPrinter failed. Error code: {errorCode}");
                    throw new ApplicationException($"StartDocPrinter failed with error code: {errorCode}");
                }

                if (!ClosePrinter(hPrinter))
                {
                    int err = Marshal.GetLastWin32Error();
                    DC.ErrorLogFile(DC.ERRFILELOC, $"ClosePrinter failed. Error code: {err}");
                }
                else
                {
                    DC.ErrorLogFile(DC.ERRFILELOC, $"Printer '{printerName}' closed successfully.");
                }
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, $"Raw print exception: {ex.Message}");
                success = false;
            }
            finally
            {
                Marshal.FreeCoTaskMem(pBytes);
                DC.ErrorLogFile(DC.ERRFILELOC, "Freed unmanaged memory for print data.");
            }

            return success;
        }
    }
}
