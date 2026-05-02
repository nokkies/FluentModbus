namespace FluentModbus;

/// <summary>
/// A serial port for Modbus RTU communication.
/// </summary>
public interface IModbusRtuSerialPort
{
    #region Methods

    /// <summary>
    /// Reads a number of bytes from the serial port input buffer and writes those bytes into a byte array at the specified offset.
    /// </summary>
    /// <param name="buffer">The byte array to write the input to.</param>
    /// <param name="offset">The offset in <paramref name="buffer"/> at which to write the bytes.</param>
    /// <param name="count">The maximum number of bytes to read. Fewer bytes are read if <paramref name="count"/> is greater than the number of bytes in the input buffer.</param>
    /// <returns>The number of bytes read.</returns>
    int Read(byte[] buffer, int offset, int count);

    /// <summary>
    /// Reads from the serial port input buffer and writes the bytes into a memory block.
    /// </summary>
    /// <param name="buffer">The memory block to write the input to.</param>
    /// <returns>The number of bytes read.</returns>
    int Read(Memory<byte> buffer);

    /// <summary>
    /// Asynchronously reads a number of bytes from the serial port input buffer and writes those bytes into a byte array at the specified offset.
    /// </summary>
    /// <param name="buffer">The byte array to write the input to.</param>
    /// <param name="offset">The offset in <paramref name="buffer"/> at which to write the bytes.</param>
    /// <param name="count">The maximum number of bytes to read. Fewer bytes are read if <paramref name="count"/> is greater than the number of bytes in the input buffer.</param>
    /// <param name="token">A token to cancel the current operation.</param>
    /// <returns>The number of bytes read.</returns>
    Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken token);

    /// <summary>
    /// Asynchronously reads from the serial port input buffer and writes the bytes into a memory block.
    /// </summary>
    /// <param name="buffer">The memory block to write the input to.</param>
    /// <param name="cancellationToken">A token to cancel the current operation.</param>
    /// <returns>The number of bytes read.</returns>
    ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken);

    /// <summary>
    /// Writes a specified number of bytes to the serial port using data from a buffer.
    /// </summary>
    /// <param name="buffer">The byte array that contains the data to write to the port.</param>
    /// <param name="offset">The zero-based byte offset in the <paramref name="buffer"/> parameter at which to begin copying bytes to the port.</param>
    /// <param name="count">The number of bytes to write.</param>
    void Write(byte[] buffer, int offset, int count);

    /// <summary>
    /// Writes the provided data to the serial port.
    /// </summary>
    /// <param name="buffer">The data to write to the port.</param>
    void Write(ReadOnlyMemory<byte> buffer);

    /// <summary>
    /// Asynchronously writes a specified number of bytes to the serial port using data from a buffer.
    /// </summary>
    /// <param name="buffer">The byte array that contains the data to write to the port.</param>
    /// <param name="offset">The zero-based byte offset in the <paramref name="buffer"/> parameter at which to begin copying bytes to the port.</param>
    /// <param name="count">The number of bytes to write.</param>
    /// <param name="token">A token to cancel the current operation.</param>
    Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken token);

    /// <summary>
    //
    /// Asynchronously writes the provided data to the serial port.
    /// </summary>
    /// <param name="buffer">The data to write to the port.</param>
    /// <param name="cancellationToken">A token to cancel the current operation.</param>
    ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken);

    /// <summary>
    /// Opens a new serial port connection.
    /// </summary>
    void Open();

    /// <summary>
    /// Closes the port connection, sets the <see cref="IsOpen"/> property to <see langword="true"/>, and disposes of the internal Stream object.
    /// </summary>
    void Close();

    #endregion Methods

    #region Properties

    /// <summary>
    /// Gets the port for communications, including but not limited to all available COM ports.
    /// </summary>
    string PortName { get; }

    /// <summary>
    /// Gets a value indicating the open or closed status of the serial port object.
    /// </summary>
    bool IsOpen { get; }

    #endregion Properties
}