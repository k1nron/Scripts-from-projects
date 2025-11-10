using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class SwipeDetector : MonoBehaviour
{
    private CharacterMovement charMove;

    private PlayerControls controls;

    [SerializeField] private float minimumSwipeMagnitude = 10;
    private Vector2 _SwipeDirection;

    private Vector2 startPos;
    private Vector2 endPos;

    bool needToMove;

    private void Start()
    {
        charMove = FindAnyObjectByType<CharacterMovement>();
        controls = new PlayerControls();
        controls.Player.Enable();
        controls.Player.Touch.performed += TouchStart;
        controls.Player.Touch.canceled += TouchEnd;
        controls.Player.Swipe.performed += ProcessSwipeDelta;
        needToMove = false;
    }

    private void ProcessSwipeDelta(InputAction.CallbackContext context)
    {
        _SwipeDirection = context.ReadValue<Vector2>();
    }

    private void TouchStart(InputAction.CallbackContext context)
    {
        startPos = Touchscreen.current.primaryTouch.position.ReadValue();
    }

    private void TouchEnd(InputAction.CallbackContext context)
    {
        endPos = Touchscreen.current.primaryTouch.position.ReadValue();
        SwipeCalculations();
    }

    private void SwipeCalculations()
    {
        float distance = Vector2.Distance(startPos, endPos);

        if (distance < 110)
            return;

        Vector2 swipeDir = (startPos - endPos).normalized;

        charMove.FindSector(swipeDir);
    }
}