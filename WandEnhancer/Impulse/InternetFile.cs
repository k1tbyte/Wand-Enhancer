using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace WandEnhancer.Impulse
{
    internal static class InternetFile
    {
        // .NET Framework FileStream rejects alternate stream paths. Keep Windows download checks on the extracted EXE.
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern SafeFileHandle CreateFile(string path, uint access, FileShare share, IntPtr security,
            FileMode mode, uint flags, IntPtr template);

        public static void Mark(string path)
        {
            const uint GenericWrite = 0x40000000;
            using (var handle = CreateFile(path + ":Zone.Identifier", GenericWrite, FileShare.None, IntPtr.Zero,
                       FileMode.CreateNew, 0, IntPtr.Zero))
            {
                if (handle.IsInvalid) throw new IOException("Zone.Identifier", new Win32Exception());
                using (var writer = new StreamWriter(new FileStream(handle, FileAccess.Write)))
                    writer.Write("[ZoneTransfer]\r\nZoneId=3\r\n");
            }
        }
    }
}
