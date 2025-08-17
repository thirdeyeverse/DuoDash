using UnityEngine;

public class ScrollBG : MonoBehaviour
{
    [Header("Required Scripts")]
    [SerializeField] GameManager gameManager;

    [Header("Scroll Logic")]
    [SerializeField] private Material mat;
    [SerializeField] private Vector2 tiling;

    [Header("Scroll Smoothness")]
    [SerializeField] private float smoothSpeed = 5f;

    private float currentScrollSpeed;
    private float currentYOffset = 0f;

    void Start()
    {
        tiling = mat.mainTextureOffset;
        currentScrollSpeed = gameManager.ScrollSpeed; 
    }

    void Update()
    {
        // Smoothly move currentScrollSpeed toward target ScrollSpeed
        currentScrollSpeed = Mathf.Lerp(currentScrollSpeed, gameManager.ScrollSpeed, Time.deltaTime * smoothSpeed);

        
        currentYOffset = Mathf.Repeat(currentYOffset + currentScrollSpeed * Time.deltaTime, 1f);

        
        mat.mainTextureOffset = new Vector2(0f, currentYOffset);
    }
}
