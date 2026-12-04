using Sand.Controller;
using Sand.Protocol.Serialization;
using Sand.Tests.Fakes;

namespace Sand.Tests.Controller;

public class LightOperationTests
{
    [Fact]
    public async Task LightOperation_SendsAckThenUpdatesBrightnessAndExits()
    {
        FakeBluetoothDevice device = new();
        LightOperation operation = new(device, brightness: 0.5f);

        Task runTask = operation.RunAsync();

        // Simulate the device announcing it is ready, then reporting its current state.
        device.Raise(DeviceMessageBuilder.AllCompletesData());
        await WaitUntilAsync(() => device.SentMessages.Count >= 1);

        device.Raise(DeviceMessageBuilder.AllStateDataDuringTheRun(brightness: 10));
        await WaitUntilAsync(() => device.SentMessages.Count >= 3);

        // The operation calls Exit() once it has sent the brightness update, which
        // cancels the dispatcher loop and ends RunAsync with a cancellation.
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => runTask);

        // Message 1: Ack for AllCompletesData. Message 2: Ack for AllStateDataDuringTheRun.
        // Message 3: the UpdateOtherLightControlStates command carrying the new brightness.
        Assert.Equal(3, device.SentMessages.Count);

        Frame updateFrame = Frame.Parse(device.SentMessages[2]);
        Assert.Equal(Topic.SendsLightingAndColor.Value, updateFrame.Topic.Value);
        Assert.Equal(Verb.UpdateOtherLightControlStates.Value, updateFrame.Verb.Value);

        Reader reader = new(updateFrame.Data);
        reader.Read(out bool _);
        reader.Read(out ushort _);
        reader.Read(out bool _);
        reader.Read(out byte brightness);
        Assert.Equal(50, brightness); // 0.5 brightness scaled to 0-100
    }

    private static async Task WaitUntilAsync(Func<bool> condition, int timeoutMs = 2000)
    {
        var deadline = DateTime.UtcNow.AddMilliseconds(timeoutMs);
        while (!condition())
        {
            if (DateTime.UtcNow > deadline)
            {
                throw new TimeoutException("Condition was not met in time.");
            }
            await Task.Delay(5);
        }
    }
}
