using UnityEngine;

public class Obstacle : MonoBehaviour
{
    [Header("Required Scripts")]
    [SerializeField] GameManager gameManager;

    [Header("Obstacle Logic")]
    public PlayerState MyState;

    [SerializeField] Color Color_1, Color_2;
    [SerializeField] SpriteRenderer MySprite;
    [SerializeField] Color MyColor;

    [SerializeField] Explosion ExplodeObject;
    [SerializeField]
    bool isMoving = false;

    private void Start()
    {
        gameManager = GameManager.Instance;
    }

    public void SetObstacle(PlayerState State)
    {
        MyState = State;
        switch (MyState)
        {
            case PlayerState.None:
                break;
            case PlayerState.White:
                MyColor = Color_1;
                break;
            case PlayerState.Black:
                MyColor = Color_2;
                break;
            default:
                break;
        }
        MySprite.color = MyColor;
        isMoving = true;
    }

    public void Explode()
    {
        isMoving = false;

        Explosion Ex = Instantiate(ExplodeObject,transform.position,transform.rotation);
        Ex.PlayExplosion(MyColor);

        Destroy(gameObject);
    }

    void Move()
    {
        if (isMoving)
        {
            if (gameManager.GameFinished)
            {
                isMoving = false;
                Explode();
            }
            // Move down over time
            transform.position += Vector3.down * gameManager.ObstacleSpeed * Time.deltaTime;
        }
    }

    private void Update()
    {
        Move();
    }

}
