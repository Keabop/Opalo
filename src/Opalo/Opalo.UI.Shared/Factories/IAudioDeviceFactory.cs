using Opalo.Models;
using System.Collections.Generic;

namespace Opalo.UI.Shared.Factories;

public interface IAudioDeviceFactory
{
    AudioDevice GetDefaultRenderDevice();
    IEnumerable<AudioDevice> GetRenderDevices();
    AudioDevice? GetDeviceById(string id);
}