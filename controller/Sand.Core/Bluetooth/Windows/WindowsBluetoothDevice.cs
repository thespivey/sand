#if SAND_WINDOWS
using System;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
using Windows.Devices.Bluetooth;
using Windows.Devices.Bluetooth.GenericAttributeProfile;
using Windows.Storage.Streams;

namespace Sand.Bluetooth.Windows;

// Windows implementation of IBluetoothDevice, backed by the WinRT Bluetooth LE APIs.
internal class WindowsBluetoothDevice : IBluetoothDevice
{
    private static readonly Guid ServiceId = new Guid("0000ffe0-0000-1000-8000-00805f9b34fb");
    private static readonly Guid ReadCharacteristicId = new Guid("0000ffe4-0000-1000-8000-00805f9b34fb");
    private static readonly Guid WriteCharacteristicId = new Guid("0000ffe9-0000-1000-8000-00805f9b34fb");

    private BluetoothLEDevice? _device;
    private GattDeviceService? _service;
    private GattCharacteristic? _readCharacteristic;
    private GattCharacteristic? _writeCharacteristic;

    public event Action<BluetoothConnectionStatus>? ConnectionStatusChanged;
    public event Action<byte[]>? MessageReceived;

    public async Task ConnectAsync(string id)
    {
        _device = await BluetoothLEDevice.FromIdAsync(id);
        _device.ConnectionStatusChanged += (_, _) => ConnectionStatusChanged?.Invoke(Convert(_device.ConnectionStatus));

        GattDeviceServicesResult serviceResult;
        do
        {
            serviceResult = await _device.GetGattServicesForUuidAsync(ServiceId, BluetoothCacheMode.Uncached);
        } while (serviceResult.Services.Count == 0);
        _service = serviceResult.Services[0];

        _readCharacteristic = await GetCharacteristic(ReadCharacteristicId);
        _writeCharacteristic = await GetCharacteristic(WriteCharacteristicId);

        await _readCharacteristic.WriteClientCharacteristicConfigurationDescriptorAsync(GattClientCharacteristicConfigurationDescriptorValue.Indicate);
        _readCharacteristic.ValueChanged += ReadCharacteristic_ValueChanged;
    }

    private async Task<GattCharacteristic> GetCharacteristic(Guid id)
    {
        GattCharacteristicsResult result;
        do
        {
            result = await _service!.GetCharacteristicsForUuidAsync(id, BluetoothCacheMode.Uncached);
        } while (result.Characteristics.Count == 0);
        return result.Characteristics[0];
    }

    private void ReadCharacteristic_ValueChanged(GattCharacteristic sender, GattValueChangedEventArgs args)
    {
        MessageReceived?.Invoke(args.CharacteristicValue.ToArray());
    }

    public async Task SendMessageAsync(byte[] message)
    {
        var status = await _writeCharacteristic!.WriteValueAsync(message.AsBuffer(), GattWriteOption.WriteWithResponse);
        if (status != GattCommunicationStatus.Success)
        {
            throw new Exception($"Write error {status}");
        }
    }

    private static BluetoothConnectionStatus Convert(global::Windows.Devices.Bluetooth.BluetoothConnectionStatus status)
    {
        return status == global::Windows.Devices.Bluetooth.BluetoothConnectionStatus.Connected
            ? BluetoothConnectionStatus.Connected
            : BluetoothConnectionStatus.Disconnected;
    }
}
#endif
