using UnityEngine;

/// <summary>
/// Attach this ONE script to an empty GameObject in your scene.
/// It builds the camera, player, spawner and game manager automatically.
/// </summary>
public class GameBootstrap : MonoBehaviour
{
    void Awake()
    {
        // Camera setup
        Camera cam = Camera.main;
        if (cam == null)
        {
            var camObj = new GameObject("Main Camera");
            camObj.tag = "MainCamera";
            cam = camObj.AddComponent<Camera>();
        }
        cam.orthographic = true;
        cam.orthographicSize = 5f;
        cam.transform.position = new Vector3(0, 0, -10);
        cam.backgroundColor = new Color(0.08f, 0.1f, 0.18f);
        cam.clearFlags = CameraClearFlags.SolidColor;

        // Game manager + spawner
        var gmObj = new GameObject("GameManager");
        gmObj.AddComponent<GameManager>();
        gmObj.AddComponent<Spawner>();

        // Player
        var player = new GameObject("Player");
        var sr = player.AddComponent<SpriteRenderer>();
        sr.sprite = SpriteFactory.Square(new Color(0.3f, 0.8f, 1f));
        sr.sortingOrder = 5;
        player.transform.localScale = new Vector3(2f, 0.4f, 1f);
        player.AddComponent<PlayerController>();
    }
}
