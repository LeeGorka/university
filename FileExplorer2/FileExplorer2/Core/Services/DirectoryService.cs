using System;
using System.Collections.Generic;
using System.IO;
using FileExprorer2.Core.Models;
using FileExprorer2.Core.NativeMethods;

namespace FileExprorer2.Services
{
    internal class DirectoryService
    {
        private static readonly IntPtr INVALID_HANDLE = new IntPtr(-1);

        public List<FolderInfo> GetContents(string path)
        {
            var result = new List<FolderInfo>();

            IntPtr handle = Kernel32.FindFirstFile(path + "\\*", out WIN32_FIND_DATA findData);

            if (handle == INVALID_HANDLE)
                return result;

            do
            {
                if (findData.cFileName == "." || findData.cFileName == "..")
                    continue;

                bool isDir = (findData.dwFileAttributes & DirAttributes.DIRECTORY) != 0;

                result.Add(new FolderInfo
                {
                    Name = findData.cFileName,
                    Path = System.IO.Path.Combine(path, findData.cFileName),
                    IsFolder = isDir,
                    Size = ((long)findData.nFileSizeHigh << 32) | findData.nFileSizeLow
                });
            }
            while (Kernel32.FindNextFile(handle, out findData));

            Kernel32.FindClose(handle);
            return result;
        }
    }
}