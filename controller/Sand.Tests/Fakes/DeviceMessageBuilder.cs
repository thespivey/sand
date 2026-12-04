using Sand.Model;
using Sand.Protocol.Serialization;

namespace Sand.Tests.Fakes;

// Builds raw wire-format byte arrays for the handful of device->app messages the
// controller tests need to simulate, matching the layout Reader.Read(...) expects.
// Writer is intentionally not used here for strings: it has no string overload
// because the app never sends strings to the device (only Reader reads them).
internal static class DeviceMessageBuilder
{
    public static byte[] AllCompletesData() =>
        new Frame(Topic.AskConnection, Verb.AllCompletesData, ack: false, Array.Empty<byte>()).Serialize();

    public static byte[] AllStateDataDuringTheRun(
        byte brightness = 50,
        bool enableBreath = false,
        bool enableColorShift = false,
        ushort colorShiftIntervalSeconds = 0)
    {
        List<byte> data = new();
        WriteByte(data, brightness);
        WriteString(data, ""); // unused string field
        WriteColor(data, default);
        WriteByte(data, 0); // speed
        WriteString(data, ""); // playlistId
        WriteUShort(data, 0); // patternId
        WriteUShort(data, 0); // progress
        WriteByte(data, 0); // status
        WriteBool(data, false); // shuffle
        WriteBool(data, false); // loop
        WriteBool(data, false); // unused bool
        WriteBool(data, enableBreath);
        WriteBool(data, enableColorShift);
        WriteUShort(data, colorShiftIntervalSeconds);
        WriteString(data, ""); // unused string
        WriteBool(data, false); // unused bool
        WriteByte(data, 0); // unused byte
        WriteString(data, ""); // unused string
        WriteBool(data, false); // unused bool
        WriteByte(data, 0); // unused byte
        WriteBool(data, false); // unused bool

        return new Frame(Topic.ReceiveSandPaintingRunData, Verb.AllStateDataDuringTheRun, ack: false, data.ToArray())
            .Serialize();
    }

    private static void WriteBool(List<byte> data, bool value) => data.Add((byte)(value ? 1 : 0));

    private static void WriteByte(List<byte> data, byte value) => data.Add(value);

    private static void WriteUShort(List<byte> data, ushort value)
    {
        data.Add((byte)(value & 0xFF));
        data.Add((byte)((value >> 8) & 0xFF));
    }

    private static void WriteColor(List<byte> data, Color value)
    {
        data.Add(value.r);
        data.Add(value.g);
        data.Add(value.b);
    }

    private static void WriteString(List<byte> data, string value)
    {
        foreach (char c in value)
        {
            data.Add((byte)c);
        }
        data.Add(0);
    }
}
