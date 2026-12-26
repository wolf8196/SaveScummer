using System;

namespace SaveScummer.Core.Abstractions
{
    public interface ITimeService
    {
        DateTime Now { get; }
    }
}