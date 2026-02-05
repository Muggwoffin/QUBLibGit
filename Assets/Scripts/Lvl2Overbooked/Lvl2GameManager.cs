using UnityEngine;
using UnityEngine.SceneManagement;

public class Lvl2GameManager : MonoBehaviour
{
    //MK - VARIABLES MOVED FROM CONTROLLER
    public HealthBar healthBar;
    [SerializeField] public int maxNoise;
    [SerializeField] public int currentNoise;
    public int noisePerPatron = 15;

    void Start()
    {
        currentNoise = 0;
        healthBar.SetMaxNoise(maxNoise);
        healthBar.SetNoise(currentNoise);
    }
    
    //METHODS MOVED FROM CONTROLLER
    public void AddPatronNoise(int amount)
    {
        currentNoise += amount;
        currentNoise = Mathf.Clamp(currentNoise, 0, maxNoise);
        healthBar.SetNoise(currentNoise);
        Debug.Log("Noise after Patron spawns: " + currentNoise);
    }
    
    public void RemovePatronNoise(int amount)
    {
        currentNoise -= amount;
        currentNoise = Mathf.Clamp(currentNoise, 0, maxNoise);
        healthBar.SetNoise(currentNoise);
        Debug.Log("Noise after Patron destroys: " + currentNoise);
    }

    public void MakeNoise(int noise)
    {
        currentNoise += noise;
        currentNoise = Mathf.Clamp(currentNoise, 0, maxNoise);
        Debug.Log("Current Noise:" + currentNoise);
        healthBar.SetNoise(currentNoise);

        if (currentNoise >= maxNoise)
        {
            Scene currentScene = SceneManager.GetActiveScene();
            SceneManager.LoadScene(currentScene.name);
        }
    }
    
}
