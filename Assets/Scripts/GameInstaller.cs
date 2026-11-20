using UnityEngine;
using Zenject;

namespace Game.Zenject
{
    public class GameInstaller : MonoInstaller
    {
        [SerializeField] private CellPaletteSettings _cellPaletteSettings;

        public override void InstallBindings()
        {
            Container.Bind<Controls>().AsSingle();
            Container.Bind<GridFactory>().AsSingle();
            Container.Bind<GridManager>().AsSingle();
            Container.Bind<InputCell>().AsSingle();
            Container.BindInstance(_cellPaletteSettings);
        }
    }
}