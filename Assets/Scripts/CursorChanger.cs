using UnityEngine;
using UnityEngine.InputSystem;

public class CursorChanger : MonoBehaviour
{
    public Texture2D leftCursor;
    public Texture2D rightCursor;
    public Texture2D middleCursor;

    //왼쪽 클릭
    public void OnOrbit(InputValue value)
    {
        Cursor.SetCursor(value.isPressed ? leftCursor : null, Vector2.zero, CursorMode.Auto);
    }

    //휠 클릭
    public void OnPan(InputValue value)
    {
        Cursor.SetCursor(value.isPressed ? middleCursor : null, Vector2.zero, CursorMode.Auto);
    }

    //오른쪽 클릭
    public void OnFreelook(InputValue value)
    {
        Cursor.SetCursor(value.isPressed ? rightCursor : null, Vector2.zero, CursorMode.Auto);
    }
}
