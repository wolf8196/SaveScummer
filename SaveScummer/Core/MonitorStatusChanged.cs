using MediatR;

namespace SaveScummer.Core
{
    public class MonitorStatusChanged : INotification
    {
        public bool IsEnabled { get; init; }
    }
}