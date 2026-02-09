using UnityEngine;

public class Sensor_HeroKnight : MonoBehaviour
{
    private int m_ColCount = 0;
    private float m_DisableTimer = 0f;

    public float CoyoteTimeBuffer = 0.1f;
    private float coyoteTimer = 0f;

    public bool State()
    {
        if (m_DisableTimer > 0)
            return false;

        return coyoteTimer > 0;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        m_ColCount++;
        coyoteTimer = CoyoteTimeBuffer; // Reset coyote time when we touch something
    }

    void OnTriggerExit2D(Collider2D other)
    {
        m_ColCount--;
        // Do not reset coyoteTimer to allow "hang time"
    }

    void Update()
    {
        m_DisableTimer -= Time.deltaTime;

        // Decrease coyote timer only if no collision
        if (m_ColCount <= 0)
            coyoteTimer -= Time.deltaTime;
        else
            coyoteTimer = CoyoteTimeBuffer;
    }

    public void Disable(float duration)
    {
        m_DisableTimer = duration;
        coyoteTimer = 0f; // Optional: cancel coyote time on disable
    }
}
