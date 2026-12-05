
using UnityEngine;

[RequireComponent(typeof(EnemyMovement))]
public class EnemyController : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private string playerTag = "Player";

    [Header("References")]
    [SerializeField] private EnemyMovement enemyMovement;

    private Transform player;

    public Transform Target => player;

    private void Awake()
    {
        if (enemyMovement == null)
            enemyMovement = GetComponent<EnemyMovement>();
    }

    private void Start()
    {
        FindPlayer();
    }

    private void FindPlayer()
    {
        GameObject playerObject =
            GameObject.FindGameObjectWithTag(playerTag);

        if (playerObject == null)
        {
            Debug.LogWarning(
                $"{name}: No object with tag '{playerTag}' found."
            );

            return;
        }

        player = playerObject.transform;
        enemyMovement.SetTarget(player);
    }
}
