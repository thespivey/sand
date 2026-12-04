using System;

namespace Sand.Bluetooth;

// Selects the right Bluetooth implementation for the platform the app is running on.
// The Windows-flavored TFM always uses the WinRT implementation (it's the only one
// compiled in); the cross-platform TFM uses the BlueZ/D-Bus implementation on Linux
// and throws on any other OS, since no implementation is available there.
internal static class BluetoothDeviceFactory
{
    public static IBluetoothDevice CreateDevice()
    {
#if SAND_WINDOWS
        return new Windows.WindowsBluetoothDevice();
#else
        if (OperatingSystem.IsLinux())
        {
            return new Linux.LinuxBluetoothDevice();
        }

        throw new PlatformNotSupportedException(
            "No Bluetooth implementation is available for this operating system.");
#endif
    }

    public static IBluetoothDiscovery CreateDiscovery()
    {
#if SAND_WINDOWS
        return new Windows.WindowsBluetoothDiscovery();
#else
        if (OperatingSystem.IsLinux())
        {
            return new Linux.LinuxBluetoothDiscovery();
        }

        throw new PlatformNotSupportedException(
            "No Bluetooth implementation is available for this operating system.");
#endif
    }
}
