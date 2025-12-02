using Quantum;
using UnityEngine;
using Button = UnityEngine.UI.Button;

namespace QuantumUser.View
{
    public class SpawnUIButton : MonoBehaviour
    {
        [SerializeField]
        private AssetRef<EntityPrototype> _prototype;
        
        [SerializeField]
        private Button _button;

        public bool HasPrototype => _prototype.IsValid;

        private void Awake()
        {
            if (_button == null)
            {
                _button = GetComponent<Button>();
            }
        }
        
        /// <summary>
        /// Triggered by the Unity UI Button to request a deterministic spawn.
        /// </summary>
        public void OnClick()
        {
            if (_prototype.IsValid == false)
            {
                return;
            }

            QuantumDebugInput.RequestSpawn(_prototype);
        }

        public void SetInteractable(bool interactable)
        {
            if (_button != null)
            {
                _button.interactable = interactable;
            }
        }
    }
}