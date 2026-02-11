using Pnukee.Framework.Net;

namespace Pnukee.ERP.Web.Sistema.Data;

public interface IPostData
{
    public string Key { get; }
    public object GetValue();
}

public interface IPostDataFile : IPostData, IDisposable
{
    public string FileName { get; }
    public Stream Stream { get; }
}

public abstract class PostData<T> : IPostData
{
    public PostData(string Key, T Value)
    {
        this.Key = Key;
        this.Value = Value;
    }

    public T Value { get; }

    #region Implementation of IPostData

    public string Key { get; }
    public virtual object GetValue()
    {
        return this.Value;
    }

    #endregion
}

public class StringPostData : PostData<string>
{
    public StringPostData(string Key, string Value) : base(Key, Value)
    {
    }
}
public class DateTimePostData : PostData<DateTime>
{
    public DateTimePostData(string Key, DateTime Value) : base(Key, Value)
    {
    }

    public override object GetValue()
    {
        return this.Value.ToISO();
    }

}

public class IntPostData : PostData<long>
{
    public IntPostData(string Key, long Value) : base(Key, Value)
    {
    }
}

public class DecimalPostData : PostData<decimal>
{
    public DecimalPostData(string Key, decimal Value) : base(Key, Value)
    {
    }
    public override object GetValue()
    {
        return this.Value.ToNumeralString();
    }
}

public class BinPostData : IPostDataFile
{
    public BinPostData(string Key, string FileName)
    {
        this.Key = Key;
        this.FileName = FileName;
        this.Stream = new MemoryStream(File.ReadAllBytes(FileName));
    }

    public BinPostData(string Key, string FileName, Stream Stream)
    {
        this.Key = Key;
        this.FileName = FileName;
        this.Stream = Stream;
    }

    #region Implementation of IPostData

    public string Key { get; }
    public object GetValue()
    {
        return this.Stream;
    }

    #endregion

    #region Implementation of IDisposable

    public void Dispose()
    {
        this.Stream?.Dispose();
    }

    #endregion

    #region Implementation of IPostDataFile

    public string FileName { get; }
    public Stream Stream { get; }

    #endregion
}