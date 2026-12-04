using Sand.Bluetooth;

namespace Sand.Tests.Fakes;

// A test double for IBluetoothDevice that records sent messages and lets tests
// raise MessageReceived/ConnectionStatusChanged on demand, so controller logic
// (LightOperation, PatternOperation, ...) can be exercised without real hardware.
internal class FakeBluetoothDevice : IBluetoothDevice
{
    public event Action<BluetoothConnectionStatus>? ConnectionStatusChanged;
    public event Action<byte[]>? MessageReceived;

    public List<byte[]> SentMessages { get; } = new();

    public string? ConnectedId { get; private set; }

    public Task ConnectAsync(string id)
    {
        ConnectedId = id;
        return Task.CompletedTask;
    }

    public Task SendMessageAsync(byte[] message)
    {
        SentMessages.Add(message);
        return Task.CompletedTask;
    }

    public void Raise(byte[] message) => MessageReceived?.Invoke(message);

    public void RaiseConnectionStatusChanged(BluetoothConnectionStatus status) =>
        ConnectionStatusChanged?.Invoke(status);
}
