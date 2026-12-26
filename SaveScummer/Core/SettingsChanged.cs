using MediatR;

namespace SaveScummer.Core
{
    public class SettingsChangedMessage : INotification
    {
        public required BackupSettings Settings { get; init; }
    }
}