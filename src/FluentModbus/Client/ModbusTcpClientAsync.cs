
 /* This is automatically translated code. */
 
namespace FluentModbus
{
	public partial class ModbusTcpClient
	{
		///<inheritdoc/>
        protected override async Task<Memory<byte>> TransceiveFrameAsync(byte unitIdentifier, ModbusFunctionCode functionCode, Action<SpanWriter> extendFrame, CancellationToken cancellationToken = default)
        {
            // WARNING: IF YOU EDIT THIS METHOD, REFLECT ALL CHANGES ALSO IN TransceiveFrameAsync!

            int frameLength;
            int partialLength;

            ushort protocolIdentifier;
            ushort bytesFollowing;

            byte rawFunctionCode;

            bool isParsed;

            bytesFollowing = 0;

            // build request
            var writer = new SpanWriter(_frameBuffer.Buffer.Span);
            writer.Seek(7);
            extendFrame(writer);
            frameLength = writer.Position;

            writer.Seek(0);

            if (BitConverter.IsLittleEndian)
            {
                writer.WriteReverse(GetTransactionIdentifier());                // 00-01  Transaction Identifier
                writer.WriteReverse((ushort)0);                                 // 02-03  Protocol Identifier
                writer.WriteReverse((ushort)(frameLength - 6));                 // 04-05  Length
            }
            else
            {
                writer.Write(GetTransactionIdentifier());                       // 00-01  Transaction Identifier
                writer.Write((ushort)0);                                        // 02-03  Protocol Identifier
                writer.Write((ushort)(frameLength - 6));                        // 04-05  Length
            }
            
            writer.Write(unitIdentifier);                                       // 06     Unit Identifier

            // send request
            await _networkStream.WriteAsync(_frameBuffer.Buffer.Slice(0, frameLength), cancellationToken).ConfigureAwait(false);

            // wait for and process response
            frameLength = 0;
            isParsed = false;

            while (true)
            {
                using var timeoutCts = new CancellationTokenSource(_networkStream.ReadTimeout);
                
                // https://stackoverflow.com/a/62162138
                // https://github.com/Apollo3zehn/FluentModbus/blob/181586d88cbbef3b2b3e6ace7b29099e04b30627/src/FluentModbus/ModbusRtuSerialPort.cs#L54
                using (timeoutCts.Token.Register(_networkStream.Close))
                using (cancellationToken.Register(timeoutCts.Cancel))
                {
                    try
                    {
                        partialLength = await _networkStream.ReadAsync(_frameBuffer.Buffer.Slice(frameLength), cancellationToken).ConfigureAwait(false);
                    }
                    catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                    {
                        throw;
                    }
                    catch (OperationCanceledException) when (timeoutCts.IsCancellationRequested)
                    {
                        throw new TimeoutException("The asynchronous read operation timed out.");
                    }
                    catch (IOException) when (timeoutCts.IsCancellationRequested && !cancellationToken.IsCancellationRequested)
                    {
                        throw new TimeoutException("The asynchronous read operation timed out.");
                    }
                }

                /* From MSDN (https://docs.microsoft.com/en-us/dotnet/api/system.io.stream.read):
                 * Implementations of this method read a maximum of count bytes from the current stream and store 
                 * them in buffer beginning at offset. The current position within the stream is advanced by the 
                 * number of bytes read; however, if an exception occurs, the current position within the stream 
                 * remains unchanged. Implementations return the number of bytes read. The implementation will block 
                 * until at least one byte of data can be read, in the event that no data is available. Read returns
                 * 0 only when there is no more data in the stream and no more is expected (such as a closed socket or end of file).
                 * An implementation is free to return fewer bytes than requested even if the end of the stream has not been reached.
                 */
                if (partialLength == 0)
                    throw new InvalidOperationException(ErrorMessage.ModbusClient_TcpConnectionClosedUnexpectedly);

                frameLength += partialLength;

                if (frameLength >= 7)
                {
                    if (!isParsed) // read MBAP header only once
                    {
                        var reader = new SpanReader(_frameBuffer.Buffer.Span);

                        // read MBAP header
                        _ = reader.ReadUInt16Reverse();                                     // 00-01  Transaction Identifier
                        protocolIdentifier = reader.ReadUInt16Reverse();                    // 02-03  Protocol Identifier               
                        bytesFollowing = reader.ReadUInt16Reverse();                        // 04-05  Length
                        _ = reader.ReadByte();                                              // 06     Unit Identifier

                        if (protocolIdentifier != 0)
                            throw new ModbusException(ErrorMessage.ModbusClient_InvalidProtocolIdentifier);

                        isParsed = true;
                    }

                    // full frame received
                    if (frameLength - 6 >= bytesFollowing)
                        break;
                }
            }

            var finalReader = new SpanReader(_frameBuffer.Buffer.Span);
            finalReader.Seek(7);
            rawFunctionCode = finalReader.ReadByte();

            if (rawFunctionCode == (byte)ModbusFunctionCode.Error + (byte)functionCode)
                ProcessError(functionCode, (ModbusExceptionCode)_frameBuffer.Buffer.Span[8]);

            else if (rawFunctionCode != (byte)functionCode)
                throw new ModbusException(ErrorMessage.ModbusClient_InvalidResponseFunctionCode);

            return _frameBuffer.Buffer.Slice(7, frameLength - 7);
        }	
	}
}