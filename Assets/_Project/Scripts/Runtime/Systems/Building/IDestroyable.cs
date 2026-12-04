namespace EntangledShift.Runtime.Building
{
    public interface IDestroyable
    {
        string Name { get; }
        void Destroy();
    }
}
