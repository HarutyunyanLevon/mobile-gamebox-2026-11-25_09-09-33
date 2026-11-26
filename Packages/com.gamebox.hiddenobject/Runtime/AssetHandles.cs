using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Gamebox.HiddenObject
{
    // Owns every Addressables handle the level acquires, so leaving the level (scope dispose) releases them all,
    // including loads still in flight when the build was cancelled.
    public sealed class AssetHandles : IDisposable
    {
        private readonly List<AsyncOperationHandle> _handles = new List<AsyncOperationHandle>();

        public int Count => _handles.Count;

        public async UniTask<T> LoadAsync<T>(string key, CancellationToken cancellation)
        {
            AsyncOperationHandle<T> handle = Addressables.LoadAssetAsync<T>(key);
            _handles.Add(handle);
            try
            {
                return await handle.WithCancellation(cancellation);
            }
            catch (Exception e) when (!(e is OperationCanceledException))
            {
                // A failed load still holds a handle; drop it now so nothing half-loaded stays behind.
                _handles.Remove(handle);
                Addressables.Release(handle);
                throw;
            }
        }

        public void Dispose()
        {
            foreach (AsyncOperationHandle handle in _handles)
            {
                if (handle.IsValid())
                {
                    Addressables.Release(handle);
                }
            }

            _handles.Clear();
        }
    }
}
