using UnityEngine;

namespace EntangledShift.Runtime.Building
{
    public interface IAnimationable
    {
        void Animate(GameObject buildObject, float duration, float dropHeight);
    }
}
