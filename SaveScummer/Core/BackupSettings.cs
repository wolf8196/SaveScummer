using MahApps.Metro.Controls;

namespace SaveScummer.Core
{
    public class BackupSettings
    {
        public BackupSourceKind SourceKind { get; init; } = BackupSourceKind.File;

        public string SourcePath { get; init; } = string.Empty;

        public string DestinationPath { get; init; } = string.Empty;

        public HotKey? BackupHotKey { get; init; }

        public HotKey? RestoreHotKey { get; init; }
    }
}