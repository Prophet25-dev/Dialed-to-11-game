using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] AudioSource source;
    [SerializeField] AudioClip theme;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        source.clip = theme;
        source.Play();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void play()
    {
        SceneManager.LoadScene("0");
    }

    public void Quit()
    {
        Application.Quit();
    }
}
