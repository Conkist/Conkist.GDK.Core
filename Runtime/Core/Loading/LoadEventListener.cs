using UnityEngine;
using Cysharp.Threading.Tasks;
using Conkist.GDK.Loading;

namespace Conkist.GDK
{
    /// <summary>
    /// Base class for listening to loading events.
    /// Provides common functionality for handling load progress and status updates.
    /// </summary>
    public abstract class LoadEventListener : MonoBehaviour
    {
        protected LoadType loadType = LoadType.Hidden;

        protected virtual void OnEnable()
        {
            // Subscribe to loading events in derived classes
        }

        protected virtual void OnDisable()
        {
            // Unsubscribe from loading events in derived classes
        }

        /// <summary>
        /// Called when download progress is updated.
        /// </summary>
        public virtual void DownloadProgress(AssetsDownloadStatus status)
        {
            // Override in derived classes
        }

        /// <summary>
        /// Called when load progress is updated.
        /// </summary>
        public virtual void LoadProgress(float progress)
        {
            // Override in derived classes
        }

        /// <summary>
        /// Called when loading completes.
        /// </summary>
        public virtual void LoadCompleted()
        {
            // Override in derived classes
        }

        /// <summary>
        /// Called when loading fails.
        /// </summary>
        public virtual void LoadFailed(string error = null)
        {
            // Override in derived classes
        }

        /// <summary>
        /// Called when a load starts for a given address.
        /// </summary>
        protected virtual UniTask OnLoadStarted(string address)
        {
            return UniTask.CompletedTask;
        }

        /// <summary>
        /// Called when fade out/loading completion animation triggers.
        /// </summary>
        protected virtual UniTask OnFadeOut(string address)
        {
            return UniTask.CompletedTask;
        }
    }
}
