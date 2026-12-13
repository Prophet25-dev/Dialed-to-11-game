using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public int score;
    public int lives = 3;
    [SerializeField] GameManager gameManager;
    [SerializeField] float increment;
    [SerializeField] ParticleSystem stoneHit;
    [SerializeField] TextMeshProUGUI livesText;
    [SerializeField] AudioSource source;
    [SerializeField] AudioClip bang;
    [SerializeField] AudioClip explode;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        score = 0;
    }

    // Update is called once per frame
    void Update()
    {
        livesText.text = "Lives: "+lives;
        Vector3 pos = Mouse.current.position.ReadValue();
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            
            Ray ray = Camera.main.ScreenPointToRay(pos);
            Debug.DrawRay(ray.origin, ray.direction * 10, Color.red, 2.0f);
            if (Physics.Raycast(ray, out RaycastHit hitInfo, 20.0f))
            {
                if (hitInfo.transform.CompareTag("Object"))
                {
                    Destroy(hitInfo.transform.gameObject);
                    stoneHit.transform.position = hitInfo.transform.position;
                    stoneHit.Play();

                    
                    source.PlayOneShot(bang);
                    
                    score++;
                    gameManager.cooldownTime -= increment;
                }
                if (hitInfo.transform.CompareTag("Bomb"))
                {
                    Destroy(hitInfo.transform.gameObject);
                    source.PlayOneShot(explode);
                    lives--;
                    stoneHit.transform.position = hitInfo.transform.position;
                    stoneHit.Play();
                }
            }
        }
        if(lives <= 0)
        {
            gameManager.gameOver = true;
        }
    }
}
