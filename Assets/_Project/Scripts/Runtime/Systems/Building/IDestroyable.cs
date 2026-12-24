using EntangledShift.Runtime.Item;

namespace EntangledShift.Runtime.Building
{
    public interface IDestroyable : IMessageable
    {
        string Name { get; }
        void Destroy();
    }
}
