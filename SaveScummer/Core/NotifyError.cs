using MediatR;

namespace SaveScummer.Core
{
    public class NotifyError : INotification
    {
        public required string Error { get; init; }
    }
}