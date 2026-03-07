namespace FileExprorer2.Core.NativeMethods
{
    internal static class DirAttributes
    {
        public const uint DIRECTORY = 0x0010;
        public const uint HIDDEN = 0x0002;
    }

    internal static class MoveFileFlags
    {
        public const uint REPLACE_EXISTING = 0x0001;
    }
}