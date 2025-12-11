using Fusion;
using System;
using UnityEngine;
using static Weapon;

public class WeaponHandler : NetworkBehaviour
{
    [SerializeField] private Weapon currentWeapon;
    private Action shoot;

    public override void FixedUpdateNetwork()
    {
        if (!HasInputAuthority)
        {
            return;
        }

        if (GetInput(out NetworkInfoData input))
        {
            if (input.shoot)
            {
                currentWeapon.RpcRigidbodyShoot();
                //currentWeapon.RpcRaycastShoot();
            }
        }

        else
        {
            Debug.Log("No hay input");
        }
    }

    private void SwitchWeapon()
    {
        switch (currentWeapon.shootType)
        {
            case ShootingType.Raycast:
                shoot = currentWeapon.RpcRaycastShoot;
                break;

            case ShootingType.Rigidbody:
                shoot = currentWeapon.RpcRaycastShoot;
                break;

            default:
                throw new ArgumentOutOfRangeException();
        }

    }

}
