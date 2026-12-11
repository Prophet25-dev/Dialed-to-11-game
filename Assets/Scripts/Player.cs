using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public float score;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        score = 0;
    }

    // Update is called once per frame
    void Update()
    {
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
                    score++;
                }
            }
        }
        
    }
}
