using Fusion;
using UnityEngine;

public class BulletKCC : NetworkBehaviour
{
    [SerializeField] private float speed = 20f;
    [SerializeField] private float lifeTime = 3f;
    [SerializeField] private float radius = 0.1f;

    [SerializeField] private NetworkObject bulletHole;
    [SerializeField] private NetworkObject sparkles;

    private Vector3 moveDirection;

    public PlayerRef ownerRef { get; set; }

    [Networked] private TickTimer lifeTimer { get; set; }

    public void Initialize(Vector3 direction, PlayerRef owner)
    {
        moveDirection = direction.normalized;
        ownerRef = owner;
    }

    public override void Spawned()
    {
        if (Object.HasStateAuthority)
        {
            lifeTimer = TickTimer.CreateFromSeconds(Runner, lifeTime);
        }
    }

    public override void FixedUpdateNetwork()
    {
        if (!Object.HasStateAuthority) return;

        // Mover la bala
        Vector3 nextPos = transform.position + moveDirection * speed * Runner.DeltaTime;

        // Detectar colisión usando Raycast
        if (Physics.SphereCast(transform.position, radius, moveDirection, out RaycastHit hit, speed * Runner.DeltaTime))
        {
            HandleHit(hit);
            return;
        }

        transform.position = nextPos;

        // Despawn por tiempo
        if (lifeTimer.Expired(Runner))
        {
            Runner.Despawn(Object);
        }
    }

    private void HandleHit(RaycastHit hit)
    {
        GameObject hitObj = hit.collider.gameObject;

        if (hitObj.CompareTag("Terreno"))
        {
            RpcSpawnBulletHole(hit.point, hit.normal);
            Runner.Despawn(Object);
        }
        else if (hitObj.CompareTag("Diana"))
        {
            RpcSpawnSparkles(hit.point);

            var diana = hitObj.GetComponent<Diana>();
            diana?.OnHit(ownerRef);

            Runner.Despawn(Object);
        }
        else if (hitObj.CompareTag("Dinosaur"))
        {
            var dino = hitObj.GetComponent<Estegosaurio>();
            dino?.OnHit(ownerRef);

            Runner.Despawn(Object);
        }
    }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    private void RpcSpawnBulletHole(Vector3 hitPoint, Vector3 hitNormal)
    {
        Runner.Spawn(bulletHole, hitPoint + hitNormal * 0.1f, Quaternion.FromToRotation(Vector3.up, hitNormal));
    }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    private void RpcSpawnSparkles(Vector3 hitPoint)
    {
        Runner.Spawn(sparkles, hitPoint, Quaternion.identity);
    }
}
