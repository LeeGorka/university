using System;
using System.IO;
using FileExprorer2.Core.NativeMethods;

namespace FileExprorer2.Services
{
    internal class FolderService
    {
        private static readonly IntPtr INVALID_HANDLE = new IntPtr(-1);

        public bool CopyFolder(string sourcePath, string destPath)
        {
            Kernel32.CreateDirectory(destPath, IntPtr.Zero);

            IntPtr handle = Kernel32.FindFirstFile(sourcePath + "\\*", out WIN32_FIND_DATA findData);
            if (handle == INVALID_HANDLE)
                return false;

            do
            {
                if (findData.cFileName == "." || findData.cFileName == "..")
                    continue;

                string srcItem = Path.Combine(sourcePath, findData.cFileName);
                string dstItem = Path.Combine(destPath, findData.cFileName);
                bool isDir = (findData.dwFileAttributes & DirAttributes.DIRECTORY) != 0;

                if (isDir)
                    CopyFolder(srcItem, dstItem);
                else
                    Kernel32.CopyFile(srcItem, dstItem, false);
            }
            while (Kernel32.FindNextFile(handle, out findData));

            Kernel32.FindClose(handle);
            return true;
        }

        public bool MoveFolder(string sourcePath, string destPath)
        {
            if (Kernel32.MoveFileEx(sourcePath, destPath, MoveFileFlags.REPLACE_EXISTING))
                return true;

            if (CopyFolder(sourcePath, destPath))
            {
                DeleteFolder(sourcePath);
                return true;
            }
            return false;
        }

        public bool RenameFolder(string sourcePath, string newName)
        {
            string parentDir = Path.GetDirectoryName(sourcePath);
            string newPath = Path.Combine(parentDir, newName);
            return Kernel32.MoveFileEx(sourcePath, newPath, MoveFileFlags.REPLACE_EXISTING);
        }

        public bool DeleteFolder(string path)
        {
            IntPtr handle = Kernel32.FindFirstFile(path + "\\*", out WIN32_FIND_DATA findData);
            if (handle == INVALID_HANDLE)
                return false;

            do
            {
                if (findData.cFileName == "." || findData.cFileName == "..")
                    continue;

                string item = Path.Combine(path, findData.cFileName);
                bool isDir = (findData.dwFileAttributes & DirAttributes.DIRECTORY) != 0;

                if (isDir)
                    DeleteFolder(item);
                else
                    Kernel32.DeleteFile(item);
            }
            while (Kernel32.FindNextFile(handle, out findData));

            Kernel32.FindClose(handle);
            return Kernel32.RemoveDirectory(path);
        }
    }
}