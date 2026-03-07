using System;
using System.Collections.Generic;
using FileExprorer2.Core.NativeMethods;
using FileExprorer2.Models;

namespace FileExprorer2.Services
{
    internal class DiskService
    {
        public List<DiskInfo> GetDrives()
        {
            var result = new List<DiskInfo>();

            uint size = Kernel32.GetLogicalDriveStrings(0, null);
            var buffer = new char[size];
            Kernel32.GetLogicalDriveStrings(size, buffer);

            var tempBuf = new string(buffer).Split('\0');

            foreach (var drive in tempBuf)
            {
                if (string.IsNullOrEmpty(drive)) continue;

                Kernel32.GetDiskFreeSpaceEx(drive, out ulong free, out ulong total, out ulong _);

                result.Add(new DiskInfo
                {
                    Letter = drive,
                    FreeBytes = (long)free,
                    TotalBytes = (long)total
                });
            }

            return result;
        }
    }
}