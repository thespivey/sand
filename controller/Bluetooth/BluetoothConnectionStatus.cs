namespace Sand.Bluetooth;

// A platform-agnostic stand-in for Windows.Devices.Bluetooth.BluetoothConnectionStatus
// so the rest of the app never has to reference WinRT types directly.
internal enum BluetoothConnectionStatus
{
    Disconnected,
    Connected,
}
