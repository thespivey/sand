using Sand.Model;
using Sand.Protocol.Serialization;

namespace Sand.Tests.Protocol;

public class SerializationTests
{
    [Fact]
    public void WriterAndReader_RoundTripPrimitives()
    {
        Writer writer = new();
        writer.Write(true);
        writer.Write(false);
        writer.Write((byte)0xAB);
        writer.Write((ushort)0xBEEF);
        writer.Write(123456u);
        writer.Write(new Color { r = 1, g = 2, b = 3 });

        Reader reader = new(writer.DetachBuffer());

        reader.Read(out bool boolTrue);
        reader.Read(out bool boolFalse);
        reader.Read(out byte b);
        reader.Read(out ushort u16);
        // uint has no Reader overload (not needed by the device->app direction), so
        // read it back manually as four little-endian bytes to validate the Writer.
        reader.Read(out byte u32_0);
        reader.Read(out byte u32_1);
        reader.Read(out byte u32_2);
        reader.Read(out byte u32_3);
        reader.Read(out Color color);

        Assert.True(boolTrue);
        Assert.False(boolFalse);
        Assert.Equal(0xAB, b);
        Assert.Equal(0xBEEF, u16);
        uint u32 = (uint)(u32_0 | (u32_1 << 8) | (u32_2 << 16) | (u32_3 << 24));
        Assert.Equal(123456u, u32);
        Assert.Equal(1, color.r);
        Assert.Equal(2, color.g);
        Assert.Equal(3, color.b);
    }

    [Fact]
    public void Reader_ReadsNullTerminatedString()
    {
        // Writer has no string overload (the app never sends strings to the device),
        // so the device->app string wire format is built by hand here, matching what
        // Reader.Read(out string) expects: ASCII bytes terminated by a 0 byte.
        byte[] buffer = { (byte)'h', (byte)'i', 0, 42 };

        Reader reader = new(buffer);
        reader.Read(out string s);
        reader.Read(out byte next);

        Assert.Equal("hi", s);
        Assert.Equal(42, next);
    }

    [Fact]
    public void Writer_WritesPointScaledToDeviceUnits()
    {
        Writer writer = new();
        writer.Write(new Point { Angle = 180, Radius = 0.5f });

        Reader reader = new(writer.DetachBuffer());
        reader.Read(out ushort angle);
        reader.Read(out ushort radius);

        Assert.Equal(180 * 1000 / 6, angle);
        Assert.Equal((ushort)(0.5f * 100000 / 2), radius);
    }

    [Fact]
    public void Reader_ThrowsWhenReadingPastEndOfBuffer()
    {
        Reader reader = new(Array.Empty<byte>());

        Assert.Throws<InvalidOperationException>(() => reader.Read(out byte _));
    }

    [Fact]
    public void Frame_RoundTripsThroughSerializeAndParse()
    {
        byte[] data = { 1, 2, 3 };
        Frame frame = new(Topic.SendsLightingAndColor, Verb.UpdateOtherLightControlStates, ack: false, data);

        byte[] serialized = frame.Serialize();
        Frame parsed = Frame.Parse(serialized);

        Assert.Equal(Topic.SendsLightingAndColor.Value, parsed.Topic.Value);
        Assert.Equal(Verb.UpdateOtherLightControlStates.Value, parsed.Verb.Value);
        Assert.False(parsed.Ack);
        Assert.Equal(data, parsed.Data);
    }

    [Fact]
    public void Frame_RoundTripsAckBit()
    {
        // Verb.None is intentionally excluded here: Frame.Serialize() omits the verb
        // byte for Verb.None, but Frame.Parse() unconditionally reads one (a pre-existing
        // asymmetry preserved from the original implementation), so a Verb.None frame is
        // only ever serialized to send to the device, never parsed back locally.
        Frame frame = new(Topic.SendsLightingAndColor, Verb.UpdateOtherLightControlStates, ack: true, new byte[] { 7 });

        Frame parsed = Frame.Parse(frame.Serialize());

        Assert.True(parsed.Ack);
        Assert.Equal(Topic.SendsLightingAndColor.Value, parsed.Topic.Value);
    }

    [Fact]
    public void Frame_Parse_ThrowsOnChecksumMismatch()
    {
        Frame frame = new(Topic.SendsLightingAndColor, Verb.UpdateOtherLightControlStates, ack: false, new byte[] { 9 });
        byte[] serialized = frame.Serialize();
        serialized[serialized.Length - 1] ^= 0xFF; // corrupt the checksum byte

        Assert.Throws<Exception>(() => Frame.Parse(serialized));
    }

    [Fact]
    public void Frame_VerbNoneRoundTrip_IsNotSupported()
    {
        // Documents a pre-existing asymmetry in the wire format that was preserved as-is:
        // Serialize() omits the verb byte when Verb is None, but Parse() always reads one.
        // A Verb.None frame (e.g. the app's outgoing Ack message) is therefore only ever
        // serialized to send to the device; it was never designed to be parsed back locally.
        Frame frame = new(Topic.AskNoConnectionData, Verb.None, ack: true, Array.Empty<byte>());

        Assert.ThrowsAny<Exception>(() => Frame.Parse(frame.Serialize()));
    }
}
