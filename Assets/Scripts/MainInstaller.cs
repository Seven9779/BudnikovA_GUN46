using UnityEngine;
using Zenject;

namespace Game.Zenject
{
    public class MainInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.Bind<SceneController>().FromComponentOn(gameObject).AsSingle();
        }
    }
}