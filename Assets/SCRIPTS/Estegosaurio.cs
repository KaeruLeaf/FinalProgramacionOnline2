using Fusion;
using UnityEngine;
using System.Collections;

public class Estegosaurio : NetworkBehaviour
{
    [Networked]
    public bool IsWalking { get; set; }

    [SerializeField] private GameObject spawnerPrefab; // Prefab del spawner de dianas
    [SerializeField] private float spawnerDuration = 60f; // Tiempo que dura el spawner activo

    private bool isSpawned = false;
    private Animator animator;
    private BoxCollider boxCollider;
    private void Awake()
    {
        animator = GetComponent<Animator>();
        boxCollider = GetComponent<BoxCollider>();
    }

    public override void Spawned()
    {
        isSpawned = true;
    }

    private void Update()
    {
        if (!isSpawned) return;

        animator.SetBool("IsWalking", IsWalking);
    }

    public void OnHit(PlayerRef shooter)
    {
        if (Object.HasStateAuthority)
        {
            IsWalking = true;
            StartCoroutine(HandleSpawner());
        }
        else
        {
            RPC_ActivateWalking();
        }
    }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    private void RPC_ActivateWalking()
    {
        IsWalking = true;
        StartCoroutine(HandleSpawner());
    }

    private IEnumerator HandleSpawner()
    {
        boxCollider.enabled = false;

        NetworkObject spawnerInstance = Runner.Spawn(
     spawnerPrefab.GetComponent<NetworkObject>(),
     transform.position,
     Quaternion.identity,
     Object.InputAuthority
 );

        yield return new WaitForSeconds(spawnerDuration);

        spawnerInstance.GetComponent<DianaSpawner>().StopAllCoroutines();

        Runner.Despawn( spawnerInstance );

        boxCollider.enabled = true;

        IsWalking = false;

        GameManager.instance.ShowGameOver();

        Diana[] dianas = FindObjectsOfType<Diana>();

        foreach (var diana in dianas)
        {
            if (diana != null && diana.Object != null)
            {
                Runner.Despawn(diana.Object);
            }
        }

    }
}
