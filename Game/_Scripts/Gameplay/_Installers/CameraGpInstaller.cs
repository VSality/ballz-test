using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Game.Gameplay._Installers
{
    public class CameraGpInstaller : MonoBehaviour, IInstaller
    {
        [SerializeField] private Camera _camera;
        
        public void Install(IContainerBuilder builder)
        {
            builder.RegisterComponent(_camera);
        }
    }
}
