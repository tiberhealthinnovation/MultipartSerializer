namespace TiberHealth.Serializer.ContentSerializers
{
    internal sealed class ClassSerializer<TValue> : ContentSerializer<TValue>
    {
        internal ClassSerializer(TValue value, ISerializerOptions serializerOptions) : base(value, null, null, serializerOptions)
        {
        }

        internal ClassSerializer(TValue value, IContentSerializer parent, PropertyInfo property, ISerializerOptions serializerOptions)
            : base(value, parent, property, serializerOptions)
        {
        }

        protected override HttpContent[] Content() =>
            IsFile(out var attribute)
                ? SerializeFile(attribute)
                : Properties
                    .Where(prop => prop.IsNotIgnore())
                    .SelectMany(SerializeProperty)
                    .ToArray();

        private bool IsFile(out MultipartFileAttribute attribute)
        {
            if (Property != null)
                return Property.HasCustomAttribute(out attribute) ||
                       PropertyType.HasCustomAttribute(out attribute) ||
                       Property.PropertyType.HasCustomAttribute(out attribute);

            attribute = null;
            return false;
        }

        private HttpContent[] SerializeProperty(PropertyInfo property)
        {
            if (property == null) return Array.Empty<HttpContent>();
            var propValue = property.GetValue(Value);

            if (propValue == null) return Array.Empty<HttpContent>();

            var serializerType = typeof(ContentSerializer<>).MakeGenericType(new[] { propValue.GetType() });
            var serializer = Activator.CreateInstance(serializerType, propValue, this, property, SerializerOptions) as ISerializer;
            return serializer?.ToContent() ?? Array.Empty<HttpContent>();
        }

        private HttpContent[] SerializeFile(MultipartFileAttribute attribute)
        {
            var byteArray = attribute.GetFile(Value);
            var fileContents = new ByteArraySerializer(byteArray, GetParent(), Property, SerializerOptions).ToContent();

            attribute.SetDisposition(Value, fileContents.SingleOrDefault()?.Headers);
            return fileContents;
        }

    }
}
