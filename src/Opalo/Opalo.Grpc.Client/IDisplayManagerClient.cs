using Opalo.Models;
using System;
using System.Collections.ObjectModel;
using System.Drawing;

namespace Opalo.Grpc.Client
{
    public interface IDisplayManagerClient : IDisposable
    {
        ReadOnlyCollection<DisplayMonitor> DisplayMonitors { get; }
        DisplayMonitor PrimaryMonitor { get; }
        Rectangle VirtulScreenBounds { get; }

        event EventHandler DisplayChanged;
    }
}