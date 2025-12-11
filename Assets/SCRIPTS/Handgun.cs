using Fusion;
using UnityEditor;
using UnityEngine;

public class Handgun : Weapon
{
    [SerializeField] NetworkObject bullet;

    [SerializeField] private NetworkObject bulletHole;
    [SerializeField] private NetworkObject sparkles;

    [SerializeField] LayerMask terrainLayer;
    [SerializeField] LayerMask dianaLayer;

    [SerializeField] private Transform firePoint;


    [Rpc(RpcSources.InputAuthority, RpcTargets.All)]
    public override void RpcRigidbodyShoot()
    {
        if (!HasInputAuthority) return;

        RpcRequestShoot(firePoint.position, firePoint.forward);
    }

    [Rpc(RpcSources.InputAuthority, RpcTargets.StateAuthority)]
    private void RpcRequestShoot(Vector3 pos, Vector3 dir, RpcInfo info = default)
    {
        var spawnedBullet = Runner.Spawn(bullet, pos, Quaternion.LookRotation(dir), info.Source, (runner, obj) =>
        {
            obj.GetComponent<BulletKCC>().Initialize(dir, info.Source);
        });
    }



    [Rpc(RpcSources.InputAuthority,RpcTargets.All)]
    public override void RpcRaycastShoot()
    { 
        if (Physics.Raycast(cameraPos.position,cameraPos.forward,out hitInfo,range,terrainLayer))
        {
            RpcSpawnBulletHole(hitInfo.point, hitInfo.normal);

        }

        if (Physics.Raycast(cameraPos.position, cameraPos.forward, out hitInfo, range, dianaLayer))
        {
            RpcSpawnSparkles(hitInfo.point);

        }
    }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    public void RpcSpawnBulletHole(Vector3 hitPoint, Vector3 hitNormal, RpcInfo info = default)
    {
        Runner.Spawn(bulletHole, hitPoint + (hitNormal * 0.1f), Quaternion.FromToRotation(Vector3.up, hitNormal));
    }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    public void RpcSpawnSparkles(Vector3 hitPoint, RpcInfo info = default)
    {
        Runner.Spawn(sparkles, hitPoint, Quaternion.identity);
    }


    public override void Reload()
    {
       
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawRay(cameraPos.position, cameraPos.forward * range);
    }
}
