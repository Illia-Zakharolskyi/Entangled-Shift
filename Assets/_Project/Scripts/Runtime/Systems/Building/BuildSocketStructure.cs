using UnityEngine;

namespace EntangledShift.Runtime.Building
{
    public class BuildSocketStructure : BuildStructure
    {
        [field: SerializeField] public BuildingSocket BuiltOnSocket { get; set; }

        public override void Destroy()
        {
            BuiltOnSocket.Deoccupy();
            base.Destroy();
        }
    }
}
