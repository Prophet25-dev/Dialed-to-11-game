using UnityEngine;

public class ObjectBehaviour : MonoBehaviour
{
    [SerializeField] float speed;
    [SerializeField] float rotation;
    [SerializeField] float range;
    [SerializeField] Vector3 dir;
    [SerializeField] Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb.AddForce(dir * speed, ForceMode.Impulse);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
