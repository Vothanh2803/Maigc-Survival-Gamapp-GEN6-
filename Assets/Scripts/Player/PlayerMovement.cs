using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private PlayerStats playerStats;

    [Header("Input")]
    [SerializeField] private Joystick joystick; // có thể null nếu test PC

    public Vector2 input;

    private void Awake()
    {
        playerStats = GetComponent<PlayerStats>();
    }

    void Update()
    {
        Move();
    }

    void Move()
    {
        if (!GameStateManager.Instance.IsPlaying()) return;

        Vector2 finalInput = GetMoveInput();
        if (finalInput.sqrMagnitude < 0.001f) return;

        float speed = playerStats.GetFinalStat(StatType.Speed);

        Vector2 move = finalInput * speed * Time.deltaTime * GameSpeedManager.Instance.Speed;

        transform.Translate(move);
        input = finalInput;
    }

    Vector2 GetMoveInput()
    {
        Vector2 keyboardInput = new Vector2(Input.GetAxisRaw("Horizontal"),Input.GetAxisRaw("Vertical"));

        if (keyboardInput.sqrMagnitude > 1f)
            keyboardInput.Normalize();

        // Nếu có joystick và joystick đang được kéo → ưu tiên joystick
        if (joystick != null)
        {
            Vector2 joystickInput = joystick.Direction;
            if (joystickInput.sqrMagnitude > 0.01f)
                return joystickInput;
        }

        return keyboardInput;
    }
}
