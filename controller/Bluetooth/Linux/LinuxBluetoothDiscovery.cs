#if !SAND_WINDOWS
using Linux.Bluetooth;
using Linux.Bluetooth.Extensions;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Sand.Bluetooth.Linux;

// Linux implementation of IBluetoothDiscovery, backed by BlueZ (via D-Bus) using the
// Linux.Bluetooth package. Watches for advertisement endpoints the same way the
// Windows implementation does, resolving a device whose name starts with "KS".
internal class LinuxBluetoothDiscovery : IBluetoothDiscovery
{
    private readonly TaskCompletionSource<string> _deviceFound = new();

    public async Task<string> WaitForDeviceAsync()
    {
        var adapter = (await BlueZManager.GetAdaptersAsync()).FirstOrDefault();
        if (adapter == null)
        {
            throw new InvalidOperationException("No Bluetooth adapter was found.");
        }

        // LinuxBluetoothDevice.ConnectAsync needs both the adapter and the device
        // address, so the discovered "id" encodes both, e.g. "hci0|AA:BB:CC:DD:EE:FF".
        var adapterName = adapter.ObjectPath.ToString().Split('/').Last();

        adapter.DeviceFound += async (_, args) =>
        {
            try
            {
                var properties = await args.Device.GetAllAsync();
                if (properties.Name != null && properties.Name.StartsWith("KS"))
                {
                    _deviceFound.TrySetResult($"{adapterName}|{properties.Address}");
                }
            }
            catch (Exception e)
            {
                Console.Error.WriteLine($"Error inspecting discovered device: {e}");
            }
        };

        await adapter.StartDiscoveryAsync();
        return await _deviceFound.Task;
    }
}
#endif
