using System.Runtime.InteropServices;

namespace FluentModbus;

internal ref struct SpanReader
{
    private ReadOnlySpan<byte> _span;
    private int _position;

    public SpanReader(ReadOnlySpan<byte> span)
    {
        _span = span;
        _position = 0;
    }

    public int Position => _position;

    public void Seek(int offset)
    {
        _position = offset;
    }

    public byte ReadByte()
    {
        var value = _span[_position];
        _position += 1;
        return value;
    }

    public short ReadInt16()
    {
        var value = MemoryMarshal.Read<short>(_span.Slice(_position));
        _position += 2;
        return value;
    }

    public ushort ReadUInt16()
    {
        var value = MemoryMarshal.Read<ushort>(_span.Slice(_position));
        _position += 2;
        return value;
    }

    public int ReadInt32()
    {
        var value = MemoryMarshal.Read<int>(_span.Slice(_position));
        _position += 4;
        return value;
    }

    public uint ReadUInt32()
    {
        var value = MemoryMarshal.Read<uint>(_span.Slice(_position));
        _position += 4;
        return value;
    }

    public long ReadInt64()
    {
        var value = MemoryMarshal.Read<long>(_span.Slice(_position));
        _position += 8;
        return value;
    }

    public ulong ReadUInt64()
    {
        var value = MemoryMarshal.Read<ulong>(_span.Slice(_position));
        _position += 8;
        return value;
    }

    public float ReadFloat32()
    {
        var value = MemoryMarshal.Read<float>(_span.Slice(_position));
        _position += 4;
        return value;
    }

    public double ReadFloat64()
    {
        var value = MemoryMarshal.Read<double>(_span.Slice(_position));
        _position += 8;
        return value;
    }

    public short ReadInt16Reverse()
    {
        var value = ReadInt16();
        return BitConverter.IsLittleEndian ? Reverse(value) : value;
    }

    public ushort ReadUInt16Reverse()
    {
        var value = ReadUInt16();
        return BitConverter.IsLittleEndian ? Reverse(value) : value;
    }

    public int ReadInt32Reverse()
    {
        var value = ReadInt32();
        return BitConverter.IsLittleEndian ? Reverse(value) : value;
    }

    public uint ReadUInt32Reverse()
    {
        var value = ReadUInt32();
        return BitConverter.IsLittleEndian ? Reverse(value) : value;
    }

    public long ReadInt64Reverse()
    {
        var value = ReadInt64();
        return BitConverter.IsLittleEndian ? Reverse(value) : value;
    }

    public ulong ReadUInt64Reverse()
    {
        var value = ReadUInt64();
        return BitConverter.IsLittleEndian ? Reverse(value) : value;
    }

    public float ReadFloat32Reverse()
    {
        var value = ReadFloat32();
        return BitConverter.IsLittleEndian ? Reverse(value) : value;
    }

    public double ReadFloat64Reverse()
    {
        var value = ReadFloat64();
        return BitConverter.IsLittleEndian ? Reverse(value) : value;
    }

    private T ReadReverse<T>(byte[] data) where T : struct
    {
        data.AsSpan().Reverse();
        return MemoryMarshal.Cast<byte, T>(data)[0];
    }

    private static unsafe short Reverse(short value)
    {
        return (short)((value & 0xFF00) >> 8 | (value & 0x00FF) << 8);
    }

    private static unsafe ushort Reverse(ushort value)
    {
        return (ushort)((value & 0xFF00) >> 8 | (value & 0x00FF) << 8);
    }

    private static unsafe int Reverse(int value)
    {
        return (int)Reverse((uint)value);
    }

    private static unsafe uint Reverse(uint value)
    {
        value = (value >> 16) | (value << 16);
        return ((value & 0xFF00FF00) >> 8) | ((value & 0x00FF00FF) << 8);
    }

    private static unsafe long Reverse(long value)
    {
        return (long)Reverse((ulong)value);
    }

    private static unsafe ulong Reverse(ulong value)
    {
        value = (value >> 32) | (value << 32);
        value = ((value & 0xFFFF0000FFFF0000) >> 16) | ((value & 0x0000FFFF0000FFFF) << 16);
        return ((value & 0xFF00FF00FF00FF00) >> 8) | ((value & 0x00FF00FF00FF00FF) << 8);
    }

    private static unsafe float Reverse(float value)
    {
        uint temp = Reverse(*(uint*)&value);
        return *(float*)&temp;
    }

    private static unsafe double Reverse(double value)
    {
        ulong temp = Reverse(*(ulong*)&value);
        return *(double*)&temp;
    }
}
