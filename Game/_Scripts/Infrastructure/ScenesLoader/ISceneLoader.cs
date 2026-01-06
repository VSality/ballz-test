using System;
using Cysharp.Threading.Tasks;
using Game.Infrastructure.Enums;

namespace Game.Infrastructure.ScenesLoader
{
    public interface ISceneLoader
    {
        UniTask LoadNewScene(SceneName sceneName, Action<SceneName> onLoaded = null);
    }
}
