using Sorter.Core.Format;

namespace Sorter.Core.Runners;

internal sealed class RunReader : IDisposable, IComparable<RunReader>
{
    private readonly FileStream _stream;

    private byte[] _buffer;
    private ParsedLine _currentLineInfo;
    private int _dataEnd;
    private int _dataStart;
    private bool _endOfStream;
    private int _lineLength;
    private int _lineStart;

    internal RunReader(string path, int bufferSize)
    {
        _stream = new FileStream(
            path, FileMode.Open, FileAccess.Read, FileShare.Read, 1, FileOptions.SequentialScan);

        _buffer = new byte[bufferSize];
    }

    public int CompareTo(RunReader? other)
    {
        if (other is null)
        {
            return 1;
        }

        return LineFormat.Compare(StringPart(), _currentLineInfo.Number, other.StringPart(),
            other._currentLineInfo.Number);
    }

    public void Dispose()
    {
        _stream.Dispose();
    }

    internal bool ReadLine()
    {
        var newlineOffset = FindNewline();

        while (newlineOffset < 0 && !_endOfStream)
        {
            Refill();
            newlineOffset = FindNewline();
        }

        if (newlineOffset >= 0)
        {
            SetCurrentLine(newlineOffset);
            _dataStart += newlineOffset + 1;
            return true;
        }

        var remaining = _dataEnd - _dataStart;

        if (remaining == 0)
        {
            return false;
        }

        SetCurrentLine(remaining);
        _dataStart = _dataEnd;
        return true;
    }

    internal void WriteCurrentTo(Stream target)
    {
        target.Write(_buffer, _lineStart, _lineLength);
        target.WriteByte((byte)'\n');
    }

    private int FindNewline()
    {
        return _buffer.AsSpan(_dataStart, _dataEnd - _dataStart).IndexOf((byte)'\n');
    }

    private void Refill()
    {
        if (_dataStart > 0)
        {
            Buffer.BlockCopy(_buffer, _dataStart, _buffer, 0, _dataEnd - _dataStart);
            _dataEnd -= _dataStart;
            _dataStart = 0;
        }
        else if (_dataEnd == _buffer.Length)
        {
            Array.Resize(ref _buffer, _buffer.Length * 2);
        }

        var read = _stream.Read(_buffer, _dataEnd, _buffer.Length - _dataEnd);

        if (read == 0)
        {
            _endOfStream = true;
        }

        _dataEnd += read;
    }

    private void SetCurrentLine(int length)
    {
        if (EndsWithCarriageReturn(length))
        {
            length--;
        }

        _lineStart = _dataStart;
        _lineLength = length;
        _currentLineInfo = LineFormat.Parse(_buffer.AsSpan(_lineStart, _lineLength));
    }

    private bool EndsWithCarriageReturn(int length)
    {
        return length > 0 && _buffer[_dataStart + length - 1] == (byte)'\r';
    }

    private ReadOnlySpan<byte> StringPart()
    {
        return _buffer.AsSpan(_lineStart + _currentLineInfo.StringPartStart,
            _lineLength - _currentLineInfo.StringPartStart);
    }
}
