using System.Buffers;

namespace FluentModbus;

internal class ModbusFrameBuffer : IDisposable
{
    private IMemoryOwner<byte> _memoryOwner;
    private bool _disposedValue = false;

    public ModbusFrameBuffer(int size)
    {
        _memoryOwner = MemoryPool<byte>.Shared.Rent(size);
    }

    public Memory<byte> Buffer => _memoryOwner.Memory;

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposedValue)
        {
            if (disposing)
            {
                _memoryOwner.Dispose();
            }

            _disposedValue = true;
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}