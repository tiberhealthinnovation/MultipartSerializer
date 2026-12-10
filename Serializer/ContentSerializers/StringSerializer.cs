namespace TiberHealth.Serializer.ContentSerializers
{
    internal sealed class StringSerializer : ContentSerializer<string>
    {
        internal StringSerializer(string value, IContentSerializer parent, PropertyInfo property, ISerializerOptions serializerOptions) :
            base(value, parent, property, serializerOptions)
        {
        }

        protected override HttpContent[] Content() =>
            new[] { Content<StringContent>() };
    }
}
