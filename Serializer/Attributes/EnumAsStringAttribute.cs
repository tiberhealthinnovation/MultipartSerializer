namespace TiberHealth.Serializer.Attributes
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Enum, AllowMultiple = false, Inherited = true)]
    public class EnumAsStringAttribute : Attribute, IMultipartAttribute
    {
        public bool Enabled { get; set; }

        public EnumAsStringAttribute() => Enabled = true; // Default as truthy
        public EnumAsStringAttribute(bool enabled) : this() => Enabled = enabled;
    }
}
