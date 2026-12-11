using System.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] float gravityModifier;
    [SerializeField] GameObject[] objects;
    [SerializeField] Transform objectParent;
    bool canSpawn = true;
    [SerializeField] float cooldownTime;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Physics.gravity = Vector3.down;
        Physics.gravity *= gravityModifier;

        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (canSpawn)
        {
            StartCoroutine(CoolDown());
        }
    }

    void SpawnObject(int objToSpawn)
    {
        Instantiate(objects[objToSpawn], GetRandomPos(), objects[objToSpawn].transform.rotation, objectParent);
    }

    Vector3 GetRandomPos()
    {
        Vector3 pos = new Vector3(Random.Range(-2.0f, 2.0f), -2f, 7f);
        return pos;
    }

    IEnumerator CoolDown()
    {
        canSpawn = false;
        SpawnObject(Random.Range(0, objects.Length));
        yield return new WaitForSeconds(cooldownTime);
        canSpawn = true;
    }
}
