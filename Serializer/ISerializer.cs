namespace TiberHealth.Serializer
{
    public interface ISerializer
    {
        public HttpContent[] ToContent();
    }
}
