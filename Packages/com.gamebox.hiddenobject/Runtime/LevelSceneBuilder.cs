using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Gamebox.HiddenObject
{
    // Turns a level config into the background and item views; looks come from the view prefabs, placement from JSON.
    public sealed class LevelSceneBuilder : ISceneBounds, IDisposable
    {
        private const string BackgroundContext = "background";
        private const string ItemViewContext = "item view prefab";

        private readonly AssetHandles _assets;
        private readonly List<SpriteRenderer> _instances = new List<SpriteRenderer>();

        public LevelSceneBuilder(AssetHandles assets) => _assets = assets;

        public Rect WorldBounds { get; private set; }

        // Built views in build order: the background first, then the items that loaded.
        public IReadOnlyList<SpriteRenderer> Instances => _instances;

        public async UniTask BuildAsync(LevelConfig level, CancellationToken cancellation)
        {
            SpriteRenderer background = await CreateBackgroundAsync(level, cancellation);
            if (background == null)
            {
                return;
            }

            WorldBounds = new Rect(background.bounds.min, background.bounds.size);
            GameObject itemView = await TryLoadAsync<GameObject>(level, ItemViewContext, HiddenObjectAddresses.ItemView, cancellation);
            if (itemView == null)
            {
                return;
            }

            foreach (LevelItemConfig item in level.Items)
            {
                await PlaceItemAsync(level, item, itemView, cancellation);
            }
        }

        public void Dispose()
        {
            foreach (SpriteRenderer instance in _instances)
            {
                // Scene unload may already have destroyed it; Unity's null check covers that.
                if (instance != null)
                {
                    Object.Destroy(instance.gameObject);
                }
            }

            _instances.Clear();
            WorldBounds = Rect.zero;
        }

        private async UniTask<SpriteRenderer> CreateBackgroundAsync(LevelConfig level, CancellationToken cancellation)
        {
            GameObject view = await TryLoadAsync<GameObject>(level, BackgroundContext, HiddenObjectAddresses.BackgroundView, cancellation);
            if (view == null)
            {
                return null;
            }

            Sprite sprite = await TryLoadAsync<Sprite>(level, BackgroundContext, level.SceneArtKey, cancellation);
            return sprite == null ? null : Spawn(view, sprite, Vector2.zero);
        }

        private async UniTask PlaceItemAsync(LevelConfig level, LevelItemConfig item, GameObject itemView, CancellationToken cancellation)
        {
            Sprite sprite = await TryLoadAsync<Sprite>(level, $"item '{item.Id}'", item.SpriteKey, cancellation);
            if (sprite == null)
            {
                return;
            }

            // Validation guarantees both values are present.
            Vector2 position = SceneSpace.ToWorld(item.Position.Value, level.SceneBounds, WorldBounds);
            Spawn(itemView, sprite, position).sortingOrder = item.SortingOrder.Value;
        }

        private SpriteRenderer Spawn(GameObject view, Sprite sprite, Vector2 position)
        {
            var instance = Object.Instantiate(view, position, Quaternion.identity).GetComponent<SpriteRenderer>();
            _instances.Add(instance);
            instance.sprite = sprite;
            return instance;
        }

        // Fail safe: a missing asset skips that part of the level and names the level and item, instead of ending the session.
        private async UniTask<T> TryLoadAsync<T>(LevelConfig level, string context, string key, CancellationToken cancellation)
            where T : Object
        {
            try
            {
                return await _assets.LoadAsync<T>(key, cancellation);
            }
            catch (Exception e) when (!(e is OperationCanceledException))
            {
                Debug.LogError($"Level '{level.LevelId}', {context}: could not load '{key}'. {e.Message}");
                return null;
            }
        }
    }
}
