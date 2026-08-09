 
namespace Sagian.DataStructures
{
  public interface INEEOR
  {
    object Get(string key);

    object GetDefault(string key, object defaultValue);

    void Put(string key, object value);

    object this[string key] { get; set; }

    bool CanRead(string key);

    bool CanWrite(string key);

    int Count { get; }

    bool Contains(string key);

    void Remove(string key);

    bool CanRemove(string key);

    bool IsProperty(string key);
  }
}
