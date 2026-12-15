using UnityEngine;

/// <summary>Spawns coins and bombs from the top of the screen, getting harder over time.</summary>
public class Spawner : MonoBehaviour
{
    float timer;
    Sprite coinSprite, bombSprite;

    void Start()
    {
        coinSprite = SpriteFactory.Circle(new Color(1f, 0.85f, 0.1f));
        bombSprite = SpriteFactory.Circle(new Color(0.9f, 0.2f, 0.2f));
    }

    void Update()
    {
        var gm = GameManager.Instance;
        if (gm.State != GameState.Playing) return;

        timer -= Time.deltaTime;
        if (timer > 0f) return;

        // Spawn faster as difficulty rises (min 0.3s)
        timer = Mathf.Max(0.3f, 1f - gm.Difficulty * 0.4f);
        Spawn(gm.Difficulty);
    }

    void Spawn(float difficulty)
    {
        Camera cam = Camera.main;
        float halfW = cam.orthographicSize * cam.aspect - 0.5f;
        float x = Random.Range(-halfW, halfW);
        float y = cam.orthographicSize + 1f;

        // Bomb chance rises from 20% up to 45%
        bool isBomb = Random.value < Mathf.Min(0.45f, 0.2f + difficulty * 0.05f);

        var obj = new GameObject(isBomb ? "Bomb" : "Coin");
        obj.transform.position = new Vector3(x, y, 0f);
        obj.transform.localScale = Vector3.one * 0.7f;

        var sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = isBomb ? bombSprite : coinSprite;

        var f = obj.AddComponent<FallingObject>();
        f.type = isBomb ? FallingType.Bomb : FallingType.Coin;
        f.speed = Random.Range(3f, 5f) + difficulty * 1.5f;
    }
}
