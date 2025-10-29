using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI m_gameOverText;
    [SerializeField] TextMeshProUGUI m_timerText;
    [SerializeField] Score m_playerScore;
    [SerializeField] Score m_opponentScore;
    [SerializeField] float m_gameTimeInSeconds = 60f;
    float m_timer;
    bool m_gameIsPlaying = false;
    public static float RespawnHeight = 0.25f;

    void Start()
    {
        //set the time scale to zero to pause the game at the start
        Time.timeScale = 0f;

        //set the game timer to number of seconds in a round
        m_timer = m_gameTimeInSeconds;

        //update the timer text
        UpdateTimer();
    }

    void UpdateTimer()
    {
        // {0:0}:{1:00}
        // first number {0 and 1 } is the index 
        // : seperates the index and the formatting
        // the  0  are leading zeros
        m_timerText.text = string.Format("{0:0}:{1:00}",
                                         Mathf.Floor(m_timer / 60),
                                         Mathf.Floor(m_timer % 60));
    }


    void FixedUpdate()
    {
        //If the game isn't playing , stop here 
        if (!m_gameIsPlaying) return;

        //subtract the fixed delta time from the timer 
        m_timer -= Time.fixedDeltaTime;

        //If the timer hits zero, enter the game over state 
        if (m_timer <= 0)
        {
            GameOver();
            m_timer = 0;
        }

        //update the timer text
        UpdateTimer();
    }
    void GameOver()
    {
        m_gameIsPlaying = false;

        //pause the game by setting the time scale to zero
        Time.timeScale = 0f;

        //Display the end game text 
        string gameovertext;
        if (m_playerScore.ScoreValue > m_opponentScore.ScoreValue)
            gameovertext = "You Win!";
        else if (m_playerScore.ScoreValue < m_opponentScore.ScoreValue)
            gameovertext = "You Lose!";
        else
            gameovertext = "TIE!";

        m_gameOverText.text = gameovertext + "\n\nPress SPACE to Restart";

        //show the game over text once it has been set
        m_gameOverText.gameObject.SetActive(true);
    }

    public void RestartGame()
    {
        if (!m_gameIsPlaying)
        {
            //unpause the game by setting the time scale to 1
            Time.timeScale = 1f;

            //hide the game over text
            m_gameOverText.gameObject.SetActive(false);

            //Reset the game timer 
            m_timer = m_gameTimeInSeconds;
            m_gameIsPlaying = true;
        }
    }

}
