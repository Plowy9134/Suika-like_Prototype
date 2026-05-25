using UnityEngine;
using UnityEngine.InputSystem;
public class Movement : MonoBehaviour
{
    [SerializeField] private float MovementSpeed;
    private Vector2 _move;
    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }
    void Update()
    {
        var pos = transform.position;
        pos.x = Mathf.Clamp(transform.position.x, -1.029f, 1.253f);
        transform.position = pos;
        if (_move.x > 0)
        {
            transform.Translate(MovementSpeed * Time.deltaTime * Vector3.right);
        }
        if (_move.x < 0)
        {
            transform.Translate(MovementSpeed * Time.deltaTime * Vector3.left);
        }
    }
    public void Move(InputAction.CallbackContext context)
    {
        _move = context.ReadValue<Vector2>();
    }
}