using MediatR;

namespace SaveScummer.Core
{
    public class ChangeMonitorStatus : INotification
    {
        public bool IsEnabled { get; init; }
    }
}