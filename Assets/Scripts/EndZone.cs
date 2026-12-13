using UnityEngine;

public class EndZone : MonoBehaviour
{
    [SerializeField] Player player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Object"))
        {
            player.score -= 10;
            player.lives -= 1;
        }
        Destroy(other.gameObject);
    }
}
