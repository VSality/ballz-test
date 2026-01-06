using System.Threading;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Game.Infrastructure.Services.Assets
{
    public interface IAssetsService
    {
        public UniTask<T> Load<T>(string path, CancellationToken token) where T : class;
        void Clear(string nameRes);
    }
}