using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] float gravityModifier;
    [SerializeField] GameObject[] objects;
    [SerializeField] Transform objectParent;
    bool canSpawn = true;
    public bool gameOver = false;
    [SerializeField] public float cooldownTime;
    [SerializeField] Transform restartScreen;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Physics.gravity = Vector3.down;
        Physics.gravity *= gravityModifier;

        Time.timeScale = 1;

        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (canSpawn)
        {
            StartCoroutine(CoolDown());
        }
        if (gameOver)
        {
            Time.timeScale = 0;
            restartScreen.gameObject.SetActive(true);
        }
        cooldownTime = Mathf.Clamp(cooldownTime, 0.2f, 2f);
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

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void MainMenu()
    {
        SceneManager.LoadScene("Main Menu");
    }


}
