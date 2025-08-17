using UnityEngine;

public enum PlayerState { None, White, Black }

public class Player : MonoBehaviour
{
    public static Player Instance;

    private void Awake()
    {
        Instance = this;
    }

    [Header("Required Scripts")]
    [SerializeField] GameManager gameManager;

    [Header("Player Logic")]
    [SerializeField] Color MyColor;
    [SerializeField] Color Color_1, Color_2;
    [SerializeField] SpriteRenderer MySprite;

    public PlayerState MyState;

    [Header("Animation")]
    [SerializeField] Animator MyAnimator;

    [Header("Sounds")]
    [SerializeField] AudioSource MySource;
    [SerializeField] AudioClip SoundFile;

    private void Start()
    {
        gameManager = GameManager.Instance;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Obstacle OB = collision.GetComponent<Obstacle>();

        if(OB != null)
        {
            
            if(OB.MyState == MyState)
            {
                gameManager.CollectPoints();
                //Add Score
            }
            else
            {
              //  Debug.Log($"{OB.MyState}   {MyState}");
                gameManager.GameOver();
                //GameOver
            }

            OB.Explode();
        }
    }

    public void ChangeMyState()
    {
        switch (MyState)
        {
            case PlayerState.None:
                break;
            case PlayerState.White:
                MyState = PlayerState.Black;
                break;
            case PlayerState.Black:
                MyState = PlayerState.White;
                break;
            default:
                break;
        }
        ScaleAnimation();
        SetColor();
    }

    void ScaleAnimation()
    {
        PlaySound();
        MyAnimator.Play("ScaleAnimation");
    }

    public void SetColor()
    {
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
    }


    void PlaySound()
    {
        MySource.clip = SoundFile;
        SoundManager.Instance.PlaySound(MySource);
    }


}
