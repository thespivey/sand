#if !SAND_WINDOWS
using Linux.Bluetooth;
using Linux.Bluetooth.Extensions;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Sand.Bluetooth.Linux;

// Linux implementation of IBluetoothDevice, backed by BlueZ (via D-Bus) using the
// Linux.Bluetooth package. Talks to the same GATT service/characteristics as the
// Windows implementation.
internal class LinuxBluetoothDevice : IBluetoothDevice
{
    private const string ServiceId = "0000ffe0-0000-1000-8000-00805f9b34fb";
    private const string ReadCharacteristicId = "0000ffe4-0000-1000-8000-00805f9b34fb";
    private const string WriteCharacteristicId = "0000ffe9-0000-1000-8000-00805f9b34fb";

    private static readonly TimeSpan ConnectTimeout = TimeSpan.FromSeconds(15);

    private Device? _device;
    private GattCharacteristic? _writeCharacteristic;

    public event Action<BluetoothConnectionStatus>? ConnectionStatusChanged;
    public event Action<byte[]>? MessageReceived;

    public async Task ConnectAsync(string id)
    {
        var parts = id.Split('|', 2);
        if (parts.Length != 2)
        {
            throw new ArgumentException($"Invalid device id: {id}", nameof(id));
        }
        var (adapterName, address) = (parts[0], parts[1]);

        var adapter = await BlueZManager.GetAdapterAsync(adapterName);
        _device = await adapter.GetDeviceAsync(address)
            ?? throw new Exception($"Device {address} was not found on adapter {adapterName}.");

        _device.Connected += (_, _) =>
        {
            ConnectionStatusChanged?.Invoke(BluetoothConnectionStatus.Connected);
            return Task.CompletedTask;
        };
        _device.Disconnected += (_, _) =>
        {
            ConnectionStatusChanged?.Invoke(BluetoothConnectionStatus.Disconnected);
            return Task.CompletedTask;
        };

        await _device.ConnectAsync();
        await _device.WaitForPropertyValueAsync("Connected", true, ConnectTimeout);
        await _device.WaitForPropertyValueAsync("ServicesResolved", true, ConnectTimeout);

        var service = await _device.GetServiceAsync(ServiceId)
            ?? throw new Exception($"GATT service {ServiceId} was not found.");

        var readCharacteristic = await service.GetCharacteristicAsync(ReadCharacteristicId)
            ?? throw new Exception($"GATT characteristic {ReadCharacteristicId} was not found.");
        _writeCharacteristic = await service.GetCharacteristicAsync(WriteCharacteristicId)
            ?? throw new Exception($"GATT characteristic {WriteCharacteristicId} was not found.");

        readCharacteristic.Value += (_, args) =>
        {
            MessageReceived?.Invoke(args.Value);
            return Task.CompletedTask;
        };
    }

    public async Task SendMessageAsync(byte[] message)
    {
        if (_writeCharacteristic == null)
        {
            throw new InvalidOperationException("Not connected to a device.");
        }

        await _writeCharacteristic.WriteValueAsync(message, new Dictionary<string, object>());
    }
}
#endif
