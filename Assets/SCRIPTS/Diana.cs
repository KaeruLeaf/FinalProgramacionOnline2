using UnityEngine;
using Fusion;

public class Diana : NetworkBehaviour
{
      public void OnHit(PlayerRef shooter)
    {
        if (Runner.IsServer)
        {
            GameManager.instance.AddScore(shooter, 1);
        }

        if (Object.HasStateAuthority)
        {
            Runner.Despawn(Object);
        }
    }
}
