using Fusion;
using UnityEngine;

public abstract class Weapon : NetworkBehaviour
{
    [SerializeField] protected ShootingType shootingType;

    public ShootingType shootType
    {
        get => shootingType;
    }

    [SerializeField] protected LayerMask hitLayers;
    [SerializeField] protected Transform cameraPos;

    [SerializeField] protected float damage;
    [SerializeField] protected float fireRate;
    [SerializeField] protected float range;
    [SerializeField] protected int magSize;
    [SerializeField] protected int ammoInStock;
    [SerializeField] protected int maxAmmoCapacity;
    [SerializeField] protected float reloadTime;
    protected RaycastHit hitInfo;

    public abstract void RpcRigidbodyShoot();
    public virtual void RpcRaycastShoot()
    {

    }


    public virtual void Reload()
    {

    }

    public enum ShootingType
    {
        Raycast, Rigidbody
    }

}
