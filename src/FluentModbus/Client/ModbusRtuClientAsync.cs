
 /* This is automatically translated code. */

namespace FluentModbus
{
	public partial class ModbusRtuClient
	{
		///<inheritdoc/>
        protected override async Task<Memory<byte>> TransceiveFrameAsync(byte unitIdentifier, ModbusFunctionCode functionCode, Action<SpanWriter> extendFrame, CancellationToken cancellationToken = default)
        {
            // WARNING: IF YOU EDIT THIS METHOD, REFLECT ALL CHANGES ALSO IN TransceiveFrameAsync!

            int frameLength;
            byte rawFunctionCode;
            ushort crc;

            // build request
            if (!(0 <= unitIdentifier && unitIdentifier <= 247))
                throw new ModbusException(ErrorMessage.ModbusClient_InvalidUnitIdentifier);

            // special case: broadcast (only for write commands)
            if (unitIdentifier == 0)
            {
                switch (functionCode)
                {
                    case ModbusFunctionCode.WriteMultipleRegisters:
                    case ModbusFunctionCode.WriteSingleCoil:
                    case ModbusFunctionCode.WriteSingleRegister:
                    case ModbusFunctionCode.WriteMultipleCoils:
                    case ModbusFunctionCode.WriteFileRecord:
                    case ModbusFunctionCode.MaskWriteRegister:
                        break;
                    default:
                        throw new ModbusException(ErrorMessage.Modbus_InvalidUseOfBroadcast);
                }
            }

            var writer = new SpanWriter(_frameBuffer.Buffer.Span);
            writer.Write(unitIdentifier);                                      // 00     Unit Identifier
            extendFrame(writer);
            frameLength = writer.Position;

            // add CRC
            crc = ModbusUtils.CalculateCRC(_frameBuffer.Buffer.Slice(0, frameLength));
            writer.Write(crc);
            frameLength = writer.Position;

            // send request
            await _serialPort!.Value.Value.WriteAsync(_frameBuffer.Buffer.Slice(0, frameLength), cancellationToken).ConfigureAwait(false);

            // special case: broadcast (only for write commands)
            if (unitIdentifier == 0)
                return _frameBuffer.Buffer.Slice(0, 0);

            // wait for and process response
            frameLength = 0;

            while (true)
            {
                frameLength += await _serialPort!.Value.Value.ReadAsync(_frameBuffer.Buffer.Slice(frameLength), cancellationToken).ConfigureAwait(false);

                if (ModbusUtils.DetectResponseFrame(unitIdentifier, _frameBuffer.Buffer.Slice(0, frameLength)))
                {
                    break;
                }
                
                else
                {
                    // reset length because one or more chunks of data were received and written to
                    // the buffer, but no valid Modbus frame could be detected and now the buffer is full
                    if (frameLength == _frameBuffer.Buffer.Length)
                        frameLength = 0;
                }
            }

            var reader = new SpanReader(_frameBuffer.Buffer.Span);
            _ = reader.ReadByte();
            rawFunctionCode = reader.ReadByte();

            if (rawFunctionCode == (byte)ModbusFunctionCode.Error + (byte)functionCode)
                ProcessError(functionCode, (ModbusExceptionCode)_frameBuffer.Buffer.Span[2]);

            else if (rawFunctionCode != (byte)functionCode)
                throw new ModbusException(ErrorMessage.ModbusClient_InvalidResponseFunctionCode);

            return _frameBuffer.Buffer.Slice(1, frameLength - 3);
        }	
	}
}