using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameControl : MonoBehaviour
{
    //ccreating the variable i need for this script
    public GameObject gameOverText;
    public bool gameOver = false;

    public static GameControl instance;
    public float scrollSpeed = -1.5f;
    private float score = 0;
    public Text scoreText;
    //create the variables for the audio clips when scoring
    public AudioClip scoreSound;
    AudioSource audioSource;

    //Awake is called before the start function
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
        //checks if the game is over and the player presses the space bar or clickes the mouse button to resttart the game
        if(gameOver == true && (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButton(0)))
        {
            //Reload the current scene
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    public void BirdScored()
    {
        if (gameOver)
            return;
        score++;
        scoreText.text = " score: " + score.ToString();
        //play the score sound
        audioSource.PlayOneShot(scoreSound);
    }

    public void BirdDied()
    {
        //set the game over text to active
        gameOverText.SetActive(true);
        gameOver = true;
    }
}
