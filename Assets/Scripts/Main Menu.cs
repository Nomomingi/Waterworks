using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject pausePanel; // Drag your Panel here in the Inspector
    private AudioSource[] audioSources;
    private bool isPaused = false;

    void Start()
    {
        pausePanel.SetActive(false);

        audioSources = GameObject.FindObjectsByType<AudioSource>();

    }

    void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (isPaused) OnResumeButtonPressed();
                else OnPauseButtonPressed();
            }
        }

    public void OnPauseButtonPressed()
    {
        pausePanel.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;
        foreach (AudioSource a in audioSources)
        {
            a.Stop();
        }
    }

    public void OnResumeButtonPressed()
    {
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;
        foreach (AudioSource a in audioSources)
        {
            a.Play();
        }
    }

    public void OnLevel1ButtonPressed()
    {
        PlayerAbilities.SetAbilities(false, false, false);
        SceneManager.LoadScene("Level 1");
    }
    public void OnLevel2ButtonPressed()
    {
        PlayerAbilities.SetAbilities(false, false, false);
        SceneManager.LoadScene("Level 2");
    }
    public void OnLevel3ButtonPressed()
    {
        PlayerAbilities.SetAbilities(true, false, false);
        SceneManager.LoadScene("Level 3");   
    }
    public void OnLevel4ButtonPressed()
    {
        PlayerAbilities.SetAbilities(true, false, false);
        SceneManager.LoadScene("Level 4");
    }
    public void OnLevel5ButtonPressed()
    {
        PlayerAbilities.SetAbilities(true, true, false);
        SceneManager.LoadScene("Level 5");
    }
    public void OnLevel6ButtonPressed()
    {
        PlayerAbilities.SetAbilities(true, true, true);
        SceneManager.LoadScene("Level 6"); 
    }

    public void OnQuitButtonPressed()
    {
        Debug.Log("Quitting...");
        Application.Quit();
    }
}
