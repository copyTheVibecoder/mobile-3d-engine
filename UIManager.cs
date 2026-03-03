using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameObject joystick;  // Reference to the joystick game object
    public GameObject button;     // Reference to the button game object

    void Update()
    {
        // Handle mobile controls here
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            // Example touch control for joystick
            if (touch.phase == TouchPhase.Moved)
            {
                Vector2 touchPosition = touch.position;
                // Move the joystick accordingly
                MoveJoystick(touchPosition);
            }

            // Example touch control for button
            if (touch.phase == TouchPhase.Began && IsTouchingButton(touch.position))
            {
                ButtonPressed();
            }
        }
    }

    void MoveJoystick(Vector2 position)
    {
        // Implement joystick movement logic
        joystick.transform.position = position;
    }

    bool IsTouchingButton(Vector2 touchPosition)
    {
        // Implement button hit detection logic
        return button.GetComponent<Collider2D>().bounds.Contains(touchPosition);
    }

    void ButtonPressed()
    {
        // Implement button pressed logic
        Debug.Log("Button pressed!");
    }
}