using Sand.Model;
using System;

namespace Sand.Protocol.Serialization;

// A small, platform-agnostic binary reader over a plain byte array. This replaces the
// previous implementation built on Windows.Storage.Streams.DataReader so the message
// protocol has no dependency on WinRT types and can be shared by every platform-specific
// Bluetooth implementation.
internal class Reader
{
    private readonly byte[] _data;
    private int _position;

    public Reader(byte[] data)
    {
        _data = data;
        _position = 0;
    }

    public void Read(out bool value) => value = ReadByteCore() != 0;

    public void Read(out byte value) => value = ReadByteCore();

    public void Read(out ushort value)
    {
        byte low = ReadByteCore();
        byte high = ReadByteCore();
        value = (ushort)(low | (high << 8));
    }

    public void Read(out Color value)
    {
        value.r = ReadByteCore();
        value.g = ReadByteCore();
        value.b = ReadByteCore();
    }

    public void Read(out string value)
    {
        value = "";
        while (true)
        {
            var b = ReadByteCore();
            if (b == 0)
            {
                return;
            }

            value += (char)b;
        }
    }

    public byte[] DetachBuffer()
    {
        var remaining = new byte[_data.Length - _position];
        Array.Copy(_data, _position, remaining, 0, remaining.Length);
        _position = _data.Length;
        return remaining;
    }

    private byte ReadByteCore()
    {
        if (_position >= _data.Length)
        {
            throw new InvalidOperationException("Attempted to read past the end of the buffer.");
        }

        return _data[_position++];
    }
}
