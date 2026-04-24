using UnityEngine;

public class JoystickController : MonoBehaviour
{
    public static JoystickController Instance;
    public PlayerMovement playerMovement;
    public GameObject joystick;
    [SerializeField] private Joystick joystickControl;
    

    private void Awake()
    {
        Instance = this;
    }

    private void Start() {
        playerMovement = GetComponent<PlayerMovement>();
    }

    public void ResetJoystick()
    {
        joystickControl.OnPointerUp(null); // reset nội bộ joystick
    }

    public void Show()
    {
        ResetJoystick();
        joystick.SetActive(true);

        if (playerMovement == null)
        {
            playerMovement = FindObjectOfType<PlayerMovement>();
        }
        playerMovement.input = Vector2.zero;
    }

    public void Hide()
    {
        ResetJoystick();
        joystick.SetActive(false);

        if (playerMovement == null)
        {
            playerMovement = FindObjectOfType<PlayerMovement>();
        }
        playerMovement.input = Vector2.zero;
    }
}
