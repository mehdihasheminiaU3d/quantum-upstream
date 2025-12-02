using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;

namespace QuantumUser.View
{
    /// <summary>
    /// Preloads addressable prototypes (prefabs and .qprototype assets) before enabling spawn UI.
    /// Works with local Addressables profiles and can be pointed to remote content later.
    /// </summary>
    public class AddressablePrototypeLoader : MonoBehaviour
    {
        [Tooltip("Addressables label that groups the crate/tree prefab + .qprototype entries.")]
        [SerializeField]
        private string _prototypeLabel = "quantum-prototypes";

        [Tooltip("Optional spawn buttons that should stay disabled until prototypes are loaded.")]
        [SerializeField]
        private List<SpawnUIButton> _spawnButtons = new();

        [Tooltip("Progress UI (e.g. a spinner) that is active while prototypes are being fetched.")]
        [SerializeField]
        private GameObject _loadingIndicator;

        private AsyncOperationHandle<IList<UnityEngine.Object>>? _loadHandle;
        private bool _isReady;

        private void Awake()
        {
            SetButtonInteractable(false);

            if (_loadingIndicator != null)
            {
                _loadingIndicator.SetActive(true);
            }
        }

        private async void Start()
        {
            await PreloadPrototypesAsync();
            Debug.Log($">>> Preloading Completed");
        }

        /// <summary>
        /// Initializes Addressables, downloads dependencies, and loads the prototype assets.
        /// </summary>
        public async Task PreloadPrototypesAsync()
        {
            if (_isReady)
            {
                return;
            }
            
            // Ensure the Addressables system is ready (works for local and remote profiles).
            await Addressables.InitializeAsync().Task;

            // Download bundle dependencies for the label (no-op for local mode).
            var downloadHandle = Addressables.DownloadDependenciesAsync(_prototypeLabel, true);
            await downloadHandle.Task;
            
            
            // Load the assets so Quantum can resolve AssetRefs at runtime.
            _loadHandle = Addressables.LoadAssetsAsync<UnityEngine.Object>(_prototypeLabel, _ => { });
            await _loadHandle.Value.Task;

            _isReady = true;
            SetButtonInteractable(true);

            if (_loadingIndicator != null)
            {
                _loadingIndicator.SetActive(false);
            }
        }

        private void OnDestroy()
        {
            if (_loadHandle.HasValue)
            {
                Addressables.Release(_loadHandle.Value);
            }
        }

        private void SetButtonInteractable(bool interactable)
        {
            foreach (var button in _spawnButtons)
            {
                if (button == null)
                {
                    continue;
                }

                button.SetInteractable(interactable && button.HasPrototype);
            }
        }
    }
}