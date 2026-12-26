using System;
using SaveScummer.Core.Abstractions;

namespace SaveScummer.Core.Services
{
    public class TimeService : ITimeService
    {
        public DateTime Now => DateTime.Now;
    }
}