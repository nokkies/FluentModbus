using System.Runtime.InteropServices;

namespace FluentModbus;

internal ref struct SpanWriter
{
    private Span<byte> _span;
    private int _position;

    public SpanWriter(Span<byte> span)
    {
        _span = span;
        _position = 0;
    }

    public int Position => _position;

    public void Seek(int offset)
    {
        _position = offset;
    }

    public void Write(byte value)
    {
        _span[_position] = value;
        _position += 1;
    }

    public void Write(short value)
    {
        MemoryMarshal.Write(_span.Slice(_position), ref value);
        _position += 2;
    }

    public void Write(ushort value)
    {
        MemoryMarshal.Write(_span.Slice(_position), ref value);
        _position += 2;
    }

    public void Write(int value)
    {
        MemoryMarshal.Write(_span.Slice(_position), ref value);
        _position += 4;
    }

    public void Write(uint value)
    {
        MemoryMarshal.Write(_span.Slice(_position), ref value);
        _position += 4;
    }

    public void Write(long value)
    {
        MemoryMarshal.Write(_span.Slice(_position), ref value);
        _position += 8;
    }

    public void Write(ulong value)
    {
        MemoryMarshal.Write(_span.Slice(_position), ref value);
        _position += 8;
    }

    public void Write(float value)
    {
        MemoryMarshal.Write(_span.Slice(_position), ref value);
        _position += 4;
    }

    public void Write(double value)
    {
        MemoryMarshal.Write(_span.Slice(_position), ref value);
        _position += 8;
    }

    public void WriteReverse(short value)
    {
        WriteReverse(BitConverter.GetBytes(value));
    }

    public void WriteReverse(ushort value)
    {
        WriteReverse(BitConverter.GetBytes(value));
    }

    public void WriteReverse(int value)
    {
        WriteReverse(BitConverter.GetBytes(value));
    }

    public void WriteReverse(uint value)
    {
        WriteReverse(BitConverter.GetBytes(value));
    }

    public void WriteReverse(long value)
    {
        WriteReverse(BitConverter.GetBytes(value));
    }

    public void WriteReverse(ulong value)
    {
        WriteReverse(BitConverter.GetBytes(value));
    }

    public void WriteReverse(float value)
    {
        WriteReverse(BitConverter.GetBytes(value));
    }

    public void WriteReverse(double value)
    {
        WriteReverse(BitConverter.GetBytes(value));
    }

    public void Write(ReadOnlySpan<byte> data)
    {
        data.CopyTo(_span.Slice(_position));
        _position += data.Length;
    }

    private void WriteReverse(byte[] data)
    {
        Array.Reverse(data);
        data.CopyTo(_span.Slice(_position));
        _position += data.Length;
    }
}
