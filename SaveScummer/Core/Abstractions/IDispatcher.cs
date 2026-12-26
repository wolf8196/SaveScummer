using System;

namespace SaveScummer.Core.Abstractions
{
    public interface IDispatcher
    {
        void Invoke(Action action);
    }
}