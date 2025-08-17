using UnityEngine;

public class Spawner : MonoBehaviour
{
    [Header("Required Scripts")]
    [SerializeField] GameManager gameManager;

    [Header("Spawn Logic")]
    [SerializeField] Obstacle OBSTACLE;
    [SerializeField] Transform SpawnPoint;

    

    public void Spawn(PlayerState State)
    {
        if (gameManager.GameFinished) return;

        Obstacle OB = Instantiate(OBSTACLE, SpawnPoint);
        OB.SetObstacle(State);
    }
}
