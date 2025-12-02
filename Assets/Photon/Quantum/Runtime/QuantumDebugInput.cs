namespace Quantum {
  using Photon.Deterministic;
  using UnityEngine;

  /// <summary>
  /// A Unity script that creates empty input for any Quantum game.
  /// </summary>
  public class QuantumDebugInput : MonoBehaviour {

    private void OnEnable() {
      QuantumCallback.Subscribe(this, (CallbackPollInput callback) => PollInput(callback));
    }
    
    private static AssetRef<EntityPrototype> _spawnPrototype;
    private static bool _spawnRequested;

    /// <summary>
    /// Set an empty input when polled by the simulation.
    /// </summary>
    /// <param name="callback"></param>
    public void PollInput(CallbackPollInput callback) {
#if DEBUG
      if (callback.IsInputSet) {
        Debug.LogWarning($"{nameof(QuantumDebugInput)}.{nameof(PollInput)}: Input was already set by another user script, unsubscribing from the poll input callback. Please delete this component.", this);
        QuantumCallback.UnsubscribeListener(this);
        return;
      }
#endif
      //Gather input data from Unity
      var direction = new Vector3 
      {
        x = UnityEngine.Input.GetAxisRaw("Horizontal"),
        z = UnityEngine.Input.GetAxisRaw("Vertical")
      };

      //Convert Unity input data to Quantum input
      Quantum.Input i = new Quantum.Input();
      i.MyDirection = direction.ToFPVector3();
      i.SpawnRequested = _spawnRequested;
      i.SpawnPrototype = _spawnPrototype;
      
      //Reset variables after consumption
      _spawnRequested = false;
      _spawnPrototype = default;
      
      //--------
      callback.SetInput(i, DeterministicInputFlags.Repeatable);
    }
    
    /// <summary>
    /// Request a one-time spawn action to be sent with the next input poll.
    /// </summary>
    public static void RequestSpawn(AssetRef<EntityPrototype> prototype)
    {
      _spawnRequested = true;
      _spawnPrototype = prototype;
    }
  }
}
