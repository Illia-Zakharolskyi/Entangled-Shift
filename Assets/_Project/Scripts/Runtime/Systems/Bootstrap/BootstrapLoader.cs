using UnityEngine;
using UnityEngine.SceneManagement;

namespace EntangledShift.Runtime.Bootstrap
{
    public class BootstrapLoader : MonoBehaviour
    {
        [SerializeField] private string _sceneToLoad;

        private void Start()
        {
            if (_sceneToLoad != null)
            {
                SceneManager.LoadScene(_sceneToLoad);
            }
        }
    }
}
