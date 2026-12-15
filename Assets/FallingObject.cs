using UnityEngine;

public enum FallingType { Coin, Bomb }

/// <summary>A coin or bomb that falls and checks whether the player caught it.</summary>
public class FallingObject : MonoBehaviour
{
    public FallingType type;
    public float speed = 4f;

    PlayerController player;
    float radius = 0.35f;

    void Start()
    {
        player = FindObjectOfType<PlayerController>();
    }

    void Update()
    {
        var gm = GameManager.Instance;
        if (gm.State != GameState.Playing) return;

        transform.position += Vector3.down * speed * Time.deltaTime;
        if (type == FallingType.Bomb) transform.Rotate(0, 0, 90f * Time.deltaTime);

        // Caught by the player?
        if (player != null)
        {
            Vector3 p = player.transform.position;
            Vector3 o = transform.position;
            bool hitX = Mathf.Abs(o.x - p.x) < player.HalfWidth + radius;
            bool hitY = Mathf.Abs(o.y - p.y) < player.HalfHeight + radius;
            if (hitX && hitY)
            {
                if (type == FallingType.Coin) gm.AddScore(10);
                else gm.LoseLife();
                Destroy(gameObject);
                return;
            }
        }

        // Fell off the bottom
        if (transform.position.y < -Camera.main.orthographicSize - 1f)
            Destroy(gameObject);
    }
}
