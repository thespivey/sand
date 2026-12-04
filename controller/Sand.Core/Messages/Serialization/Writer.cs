using Sand.Model;
using System.Collections.Generic;

namespace Sand.Protocol.Serialization;

// A small, platform-agnostic binary writer that builds a plain byte array. This
// replaces the previous implementation built on Windows.Storage.Streams.DataWriter so
// the message protocol has no dependency on WinRT types.
internal class Writer
{
    private readonly List<byte> _bytes = new();

    public void Write(bool value) => _bytes.Add((byte)(value ? 1 : 0));

    public void Write(byte value) => _bytes.Add(value);

    public void Write(ushort value)
    {
        _bytes.Add((byte)(value & 0xFF));
        _bytes.Add((byte)((value >> 8) & 0xFF));
    }

    public void Write(uint value)
    {
        _bytes.Add((byte)(value & 0xFF));
        _bytes.Add((byte)((value >> 8) & 0xFF));
        _bytes.Add((byte)((value >> 16) & 0xFF));
        _bytes.Add((byte)((value >> 24) & 0xFF));
    }

    public void Write(Color value)
    {
        _bytes.Add(value.r);
        _bytes.Add(value.g);
        _bytes.Add(value.b);
    }

    public void Write(Point point)
    {
        Write((ushort)(point.Angle * 1000 / 6));  // Scaled from 0-360 to 0-60000
        Write((ushort)(point.Radius * 100000 / 2)); // Scaled from 0-1 to 0-50000
    }

    public byte[] DetachBuffer() => _bytes.ToArray();
}
