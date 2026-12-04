using System.Threading.Tasks;

namespace Sand.Bluetooth;

// Abstraction over Bluetooth LE device discovery/advertisement scanning.
internal interface IBluetoothDiscovery
{
    Task<string> WaitForDeviceAsync();
}
