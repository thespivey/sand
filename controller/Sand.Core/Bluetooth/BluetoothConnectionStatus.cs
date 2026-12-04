namespace Sand.Bluetooth;

// A platform-agnostic stand-in for Windows.Devices.Bluetooth.BluetoothConnectionStatus
// so the rest of the app never has to reference WinRT types directly.
public enum BluetoothConnectionStatus
{
    Disconnected,
    Connected,
}
