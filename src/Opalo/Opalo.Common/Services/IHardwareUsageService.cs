using Opalo.Models.Services;
using System;

namespace Opalo.Common.Services
{
    public interface IHardwareUsageService
    {
        event EventHandler<HardwareUsageEventArgs> HWMonitor;

        void Start();
        void Stop();
    }
}