using UnityEngine;

public class ObjectBehaviour : MonoBehaviour
{
    [SerializeField] float speed;
    [SerializeField] float rotation;
    [SerializeField] float range;
    [SerializeField] Vector3 target;
    Vector3 dir;
    [SerializeField] Rigidbody rb;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        target = Camera.main.transform.position + new Vector3(0, 2);
        dir = target - transform.position;
        rb.AddForce(dir.normalized * speed, ForceMode.Impulse);
        Vector3 torque = new Vector3(RandomFloat(), RandomFloat(), RandomFloat());
        rb.AddTorque(torque);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    float RandomFloat()
    {
        float ranFloat = Random.Range(-rotation, rotation);
        return ranFloat;
    }
}
