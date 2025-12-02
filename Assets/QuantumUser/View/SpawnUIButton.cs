using UnityEngine;
using Quantum;

namespace QuantumUser.View
{
    public class SpawnUIButton : MonoBehaviour
    {
        [SerializeField]
        private AssetRef<EntityPrototype> _prototype;
        
        /// <summary>
        /// Triggered by the Unity UI Button to request a deterministic spawn.
        /// </summary>
        public void OnClick()
        {
            QuantumDebugInput.RequestSpawn(_prototype);
        }
    }
}