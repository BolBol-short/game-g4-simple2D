using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerLaneMovement : MonoBehaviour
{
    [SerializeField, Range(0f, 1f)] private float lowerLaneY = 0.3f;
    [SerializeField, Range(0f, 1f)] private float upperLaneY = 0.5f;

    private RectTransform playerRect;
    private Quaternion lowerLaneRotation;
    private bool isOnUpperLane;

    private void Awake()
    {
        playerRect = GetComponent<RectTransform>();
        lowerLaneRotation = playerRect.localRotation;
        isOnUpperLane = playerRect.anchorMax.y >= (lowerLaneY + upperLaneY) * 0.5f;
    }

    private void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            return;
        }

        isOnUpperLane = !isOnUpperLane;
        float laneY = isOnUpperLane ? upperLaneY : lowerLaneY;
        playerRect.anchorMin = new Vector2(playerRect.anchorMin.x, laneY);
        playerRect.anchorMax = new Vector2(playerRect.anchorMax.x, laneY);
        playerRect.localRotation = isOnUpperLane
            ? Quaternion.Euler(0f, 0f, 180f)
            : lowerLaneRotation;
    }
}
