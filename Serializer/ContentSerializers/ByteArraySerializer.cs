namespace TiberHealth.Serializer.ContentSerializers
{
    internal sealed class ByteArraySerializer : ContentSerializer<byte[]>
    {
        internal ByteArraySerializer(byte[] value, IContentSerializer parent, PropertyInfo property, ISerializerOptions serializerOptions)
            : base(value, parent, property, serializerOptions)
        {
        }

        protected override HttpContent[] Content() => new[] { Content<ByteArrayContent>() };
    }
}
