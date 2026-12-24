using System.Runtime.Serialization;
using System.Xml;

static class BinarySerialization
{
    public static void Write<T>(Stream stream, T value)
    {
        var serializer = new DataContractSerializer(typeof(T));
        using var writer = XmlDictionaryWriter.CreateBinaryWriter(stream, null, null, ownsStream: false);
        serializer.WriteObject(writer, value);
    }

    public static T Read<T>(Stream stream)
    {
        var serializer = new DataContractSerializer(typeof(T));
        using var reader = XmlDictionaryReader.CreateBinaryReader(stream, new XmlDictionaryReaderQuotas());
        return serializer.ReadObject(reader) is T value
            ? value
            : throw new SerializationException($"Нет объекта типа {typeof(T).Name}.");
    }
}
