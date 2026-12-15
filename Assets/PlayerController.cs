using UnityEngine;

/// <summary>Moves the paddle with A/D, arrow keys, or by holding the mouse / touch.</summary>
public class PlayerController : MonoBehaviour
{
    public float keyboardSpeed = 10f;
    public float followSpeed = 20f;

    Camera cam;
    float halfScreenWidth;

    public float HalfWidth => transform.localScale.x * 0.5f;
    public float HalfHeight => transform.localScale.y * 0.5f;

    void Start()
    {
        cam = Camera.main;
        halfScreenWidth = cam.orthographicSize * cam.aspect;
        transform.position = new Vector3(0f, -cam.orthographicSize + 1f, 0f);
    }

    void Update()
    {
        if (GameManager.Instance.State != GameState.Playing) return;

        Vector3 pos = transform.position;

        float h = Input.GetAxisRaw("Horizontal");
        if (Mathf.Abs(h) > 0.01f)
        {
            pos.x += h * keyboardSpeed * Time.deltaTime;
        }
        else if (Input.GetMouseButton(0))
        {
            float targetX = cam.ScreenToWorldPoint(Input.mousePosition).x;
            pos.x = Mathf.MoveTowards(pos.x, targetX, followSpeed * Time.deltaTime);
        }

        float limit = halfScreenWidth - HalfWidth;
        pos.x = Mathf.Clamp(pos.x, -limit, limit);
        transform.position = pos;
    }
}
