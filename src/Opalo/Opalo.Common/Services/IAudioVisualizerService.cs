using System;

namespace Opalo.Common.Services
{
    public interface IAudioVisualizerService : IDisposable
    {
        event EventHandler<double[]> AudioDataAvailable;
        void Start(string deviceId = null);
        void Stop();
    }
}
