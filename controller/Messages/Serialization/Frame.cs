using System;
using System.Collections.Generic;

namespace Sand.Protocol.Serialization;

internal class Frame
{
    private const byte Magic = 123;
    private const byte AckBit = 0x80;
    private const byte TopicMask = 0x7F;

    public Frame(Topic topic, Verb verb, bool ack, byte[] data)
    {
        Topic = topic;
        Verb = verb;
        Ack = ack;
        Data = data;
    }

    public Topic Topic { get; }
    public Verb Verb { get; }
    public bool Ack { get; }
    public byte[] Data { get; }

    public static Frame Parse(byte[] buffer)
    {
        int position = 0;

        var magic = buffer[position++];
        if (magic != Magic)
        {
            throw new Exception($"Invalid message: magic value = {magic}");
        }

        _ = buffer[position++]; // Unused and sometimes incorrect length

        var ackAndTopic = buffer[position++];
        bool ack = (ackAndTopic & AckBit) == AckBit;
        Topic topic = Topic.LookupTopic((byte)(ackAndTopic & TopicMask));
        Verb verb = topic.LookupVerb(buffer[position++]);

        var dataLength = buffer.Length - position - 1; // the final byte is the checksum
        var data = new byte[dataLength];
        Array.Copy(buffer, position, data, 0, dataLength);

        uint checksum = 0;
        for (int i = 0; i < buffer.Length - 1; i++)
        {
            checksum += buffer[i];
        }
        byte expectedChecksum = buffer[buffer.Length - 1];
        if ((byte)checksum != expectedChecksum)
        {
            throw new Exception($"Invalid checksum. Actual={checksum} Expected={expectedChecksum}");
        }

        return new Frame(topic, verb, ack, data);
    }

    public byte[] Serialize()
    {
        var message = new List<byte>();

        // Calculate the message size
        var messageSize = Data.Length + 4; /* magic, length, topic, checksum */
        if (Verb != Verb.None)
        {
            messageSize++; /* verb */
        }

        // Write the message
        message.Add(Magic);
        message.Add((byte)messageSize);
        message.Add((byte)(Topic.Value | (Ack ? AckBit : 0)));
        if (Verb != Verb.None)
        {
            message.Add(Verb.Value);
        }
        message.AddRange(Data);

        // Calculate the message checksum
        uint checksum = 0;
        foreach (byte b in message)
        {
            checksum += b;
        }

        // Append the checksum
        message.Add((byte)checksum);
        return message.ToArray();
    }
}
