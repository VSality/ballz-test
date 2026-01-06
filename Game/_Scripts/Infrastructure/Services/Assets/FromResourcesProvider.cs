using System.Threading;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;
using Object = System.Object;

namespace Game.Infrastructure.Services.Assets
{
    public class FromResourcesProvider : IAssetsService
    {
        public async UniTask<T> Load<T>(string path, CancellationToken token) where T : class
        {
            return await Resources.LoadAsync(path).WithCancellation(token) as T;
        }
        
        public void Clear(string nameRes)
        {
            
        }

    }
}