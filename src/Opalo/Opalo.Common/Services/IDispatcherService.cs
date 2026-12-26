using System;

namespace Opalo.Common.Services
{
    public interface IDispatcherService
    {
        bool TryEnqueue(Action action);
    }
}
