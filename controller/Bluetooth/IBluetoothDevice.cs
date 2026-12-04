using System;
using System.Threading.Tasks;

namespace Sand.Bluetooth;

// Abstraction over a connected Bluetooth LE sand-table device. This lets the rest of
// the app (Controller/*, Program.cs) work the same way regardless of which platform
// provides the underlying Bluetooth stack (WinRT on Windows, BlueZ/D-Bus on Linux).
internal interface IBluetoothDevice
{
    event Action<BluetoothConnectionStatus>? ConnectionStatusChanged;
    event Action<byte[]>? MessageReceived;

    Task ConnectAsync(string id);

    Task SendMessageAsync(byte[] message);
}
