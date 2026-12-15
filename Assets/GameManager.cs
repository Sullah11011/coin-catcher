using UnityEngine;

public enum GameState { Playing, GameOver }

/// <summary>Holds score, lives, difficulty and draws the UI.</summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int Score { get; private set; }
    public int Lives { get; private set; }
    public int HighScore { get; private set; }
    public GameState State { get; private set; }

    /// <summary>Goes from 0 upward as time passes; used to ramp up speed.</summary>
    public float Difficulty { get; private set; }

    const int StartLives = 3;
    GUIStyle bigStyle, midStyle;

    void Awake()
    {
        Instance = this;
        HighScore = PlayerPrefs.GetInt("CoinCatcher_HighScore", 0);
        StartGame();
    }

    void Update()
    {
        if (State == GameState.Playing)
        {
            Difficulty += Time.deltaTime * 0.05f;
        }
        else if (Input.GetKeyDown(KeyCode.R) || Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            StartGame();
        }
    }

    public void StartGame()
    {
        Score = 0;
        Lives = StartLives;
        Difficulty = 0f;
        State = GameState.Playing;

        foreach (var f in FindObjectsOfType<FallingObject>())
            Destroy(f.gameObject);
    }

    public void AddScore(int amount)
    {
        if (State != GameState.Playing) return;
        Score += amount;
        if (Score > HighScore)
        {
            HighScore = Score;
            PlayerPrefs.SetInt("CoinCatcher_HighScore", HighScore);
        }
    }

    public void LoseLife()
    {
        if (State != GameState.Playing) return;
        Lives--;
        if (Lives <= 0)
        {
            Lives = 0;
            State = GameState.GameOver;
        }
    }

    void OnGUI()
    {
        if (bigStyle == null)
        {
            bigStyle = new GUIStyle(GUI.skin.label) { fontSize = 48, alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
            midStyle = new GUIStyle(GUI.skin.label) { fontSize = 24, alignment = TextAnchor.MiddleCenter };
            bigStyle.normal.textColor = Color.white;
            midStyle.normal.textColor = Color.white;
        }

        var left = new GUIStyle(midStyle) { alignment = TextAnchor.UpperLeft };
        var right = new GUIStyle(midStyle) { alignment = TextAnchor.UpperRight };
        left.normal.textColor = Color.white;
        right.normal.textColor = Color.white;

        GUI.Label(new Rect(15, 10, 400, 40), "Score: " + Score, left);
        GUI.Label(new Rect(Screen.width - 415, 10, 400, 40), "Lives: " + Lives, right);
        GUI.Label(new Rect(15, 45, 400, 40), "Best: " + HighScore, left);

        if (State == GameState.GameOver)
        {
            GUI.Label(new Rect(0, Screen.height / 2f - 80, Screen.width, 70), "GAME OVER", bigStyle);
            GUI.Label(new Rect(0, Screen.height / 2f - 10, Screen.width, 40), "Final score: " + Score, midStyle);
            GUI.Label(new Rect(0, Screen.height / 2f + 30, Screen.width, 40), "Press R / Space / Click to restart", midStyle);
        }
    }
}
