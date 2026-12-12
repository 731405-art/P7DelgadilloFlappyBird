using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameControl : MonoBehaviour
{
    public GameObject gameOverText;
    public bool gameOver = false;

    public static GameControl instance;

    public float scrollSpeed = -1.5f;

    private float score = 0;

    public Text scoreText;

    public AudioClip scoreSound;

    AudioSource audioSource;

    void Awake()
    {
        if (instance == null)
        { 
            instance = this;
        }

        else if (instance != this)
        {
            Destroy(gameObject);

        }

    }

    // Start is called before the first frame update
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
     if (gameOver == true && (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0)))
        { SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        
        }
    }


    public void BirdScored()
    {
        if (gameOver)
            return;
        score++;
        scoreText.text = "Score: " + score.ToString();
        audioSource.PlayOneShot(scoreSound);    
    }


    public void BirdDied()
    {

        gameOverText.SetActive(true);
        gameOver = true;
    }
}
