using UnityEngine;
using Zenject;

namespace Game.Zenject
{
    public class GameInstaller : MonoInstaller
    {
        [SerializeField] private CellPaletteSettings _cellPaletteSettings;
        [SerializeField] private CheckerPaletteSettings _checkerPaletteSettings;
        [SerializeField] private GridSettings _gridSettings;
        [SerializeField] private BoardView _boardView;
        [SerializeField] private CheckersController checkersController;
        [SerializeField] private InputManager _inputManager;
        
        public override void InstallBindings()
        {
            Container.Bind<Controls>().AsSingle();

            Container.Bind<GridFactory>().AsSingle();

            Container.BindInterfacesAndSelfTo<BoardController>()
                .AsSingle();

            Container.Bind<CheckersFactory>().AsSingle();

            Container.BindInstance(_gridSettings);
            Container.BindInstance(_cellPaletteSettings);
            Container.BindInstance(_checkerPaletteSettings);
            Container.Bind<MoveGenerator>().AsSingle();
            Container.Bind<CommandInvoker>().AsSingle();
            Container.Bind<CommandFactory>().AsSingle();
            Container.BindInstance(_inputManager); Container.BindInstance(_boardView);
            Container.BindInstance(checkersController);
            Container.BindInterfacesAndSelfTo<GameController>().AsSingle();
        }
    }
}