namespace TiberHealth.Serializer.ContentSerializers
{
    internal class ContentSerializer<TValue> : SerializerBase<TValue>, IContentSerializer
    {
        private IContentSerializer ParentObject { get; }
        protected PropertyInfo Property { get; }
        protected ISerializerOptions SerializerOptions { get; }

        public virtual string Name
        {
            get
            {
                if (Property == null) return null;

                var parentName = ParentObject?.Name?.Trim(); // Trims might not be necessarry.
                var propertyName = DetermineName(Property, SerializerOptions?.DefaultNameResolver)?.Trim();

                var returnValue = !string.IsNullOrWhiteSpace(parentName) ? $"{parentName}[{propertyName}]" : propertyName;
                if (Property.PropertyType.IsEnumerable()) returnValue += "[]";

                return returnValue;
            }
        }

        protected IContentSerializer GetParent() => ParentObject;

        // ReSharper disable once MemberCanBeProtected.Global Justification: Used in Activator.Create.
        public ContentSerializer(
            TValue value,
            IContentSerializer parentObject,
            PropertyInfo property,
            ISerializerOptions serializerOptions) : base(value)
        {
            Property = property;
            ParentObject = parentObject;
            SerializerOptions = serializerOptions;
        }

        protected override HttpContent[] Content()
        {
            //TODO: Turn this into a proper factory, if possible
            if (IsEnum)
                return new EnumSerializer<TValue>(Value, ParentObject, Property, SerializerOptions).ToContent();

            if (IsType<byte[]>())
                return new ByteArraySerializer(Value as byte[], ParentObject, Property, SerializerOptions).ToContent();

            // check to see if object is date and should format is specific way
            if (Value is DateTime dateValue)
            {
                var attribute = Property.GetCustomAttribute<MultipartAttribute>();
                var format = attribute?.DateTimeFormat ??
                    SerializerOptions?.DefaultDateFormat;

                if (string.IsNullOrWhiteSpace(format)) format = "M/d/yyyy HH:mm:ss";
                return new StringSerializer(dateValue.ToString(format), ParentObject, Property, SerializerOptions).ToContent();
            }

            if (IsType<string>() || PropertyType.IsValueType)
                return new StringSerializer(Value.ToString(), ParentObject, Property, SerializerOptions).ToContent();

            if (IsType<IEnumerable>())
                return new EnumerableSerializer(Value as IEnumerable, ParentObject, Property, SerializerOptions)
                    .ToContent();

            return IsClass
                ? new ClassSerializer<TValue>(Value, ParentObject, Property, SerializerOptions).ToContent()
                : null;
        }

        protected HttpContent Content<TContent>(object valueOverride = null)
            where TContent : HttpContent =>
            SetHeaders(Activator.CreateInstance(typeof(TContent), valueOverride ?? Value) as HttpContent);

        protected virtual HttpContent SetHeaders(HttpContent content)
        {
            content.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data")
            {
                Name = $"\"{Name}\""
            };

            return content;
        }
    }
}
