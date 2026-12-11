using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// Mueve la capsula con WASD y mira con el mouse.
// V = alternar camara primera/tercera persona. Esc = soltar el mouse. Click = volver a capturarlo.
[RequireComponent(typeof(CharacterController))]
public class JugadorController : MonoBehaviour
{
    public Transform pivote;      // sobre la "cabeza", rota arriba/abajo
    public Transform camara;      // hija del pivote
    public float velocidad = 5f;
    public float sensibilidad = 2f;
    public float gravedad = -20f;
    public float distanciaTerceraPersona = 3.5f;
    public bool terceraPersona = true;

    private CharacterController cc;
    private float pitch;
    private float velY;

    private void Start()
    {
        cc = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        Vector2 mov, look;
        bool alternarCamara, soltar, click;

#if ENABLE_LEGACY_INPUT_MANAGER
        mov = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        look = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")) * sensibilidad;
        alternarCamara = Input.GetKeyDown(KeyCode.V);
        soltar = Input.GetKeyDown(KeyCode.Escape);
        click = Input.GetMouseButtonDown(0);
#else
        var k = Keyboard.current;
        var m = Mouse.current;
        if (k == null || m == null) return;
        mov = new Vector2(
            (k.dKey.isPressed ? 1 : 0) - (k.aKey.isPressed ? 1 : 0),
            (k.wKey.isPressed ? 1 : 0) - (k.sKey.isPressed ? 1 : 0));
        look = m.delta.ReadValue() * 0.05f * sensibilidad;
        alternarCamara = k.vKey.wasPressedThisFrame;
        soltar = k.escapeKey.wasPressedThisFrame;
        click = m.leftButton.wasPressedThisFrame;
#endif

        if (soltar) { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
        if (click && Cursor.lockState != CursorLockMode.Locked)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        if (alternarCamara) terceraPersona = !terceraPersona;

        // Mirar
        if (Cursor.lockState == CursorLockMode.Locked)
        {
            transform.Rotate(0f, look.x, 0f);
            pitch = Mathf.Clamp(pitch - look.y, -70f, 70f);
            pivote.localEulerAngles = new Vector3(pitch, 0f, 0f);
        }

        // Camara (con colision simple para no atravesar paredes)
        float d = terceraPersona ? distanciaTerceraPersona : 0f;
        if (d > 0f && Physics.Raycast(pivote.position, -pivote.forward, out RaycastHit hit, d,
                ~0, QueryTriggerInteraction.Ignore))
        {
            d = Mathf.Max(0.1f, hit.distance - 0.2f);
        }
        camara.localPosition = new Vector3(0f, 0f, -d);

        // Mover
        Vector3 dir = transform.right * mov.x + transform.forward * mov.y;
        dir = Vector3.ClampMagnitude(dir, 1f) * velocidad;

        if (cc.isGrounded && velY < 0f) velY = -2f;
        velY += gravedad * Time.deltaTime;
        dir.y = velY;

        cc.Move(dir * Time.deltaTime);
    }

    private void OnGUI()
    {
        GUI.Label(new Rect(10, 10, 500, 24), "WASD mover | Mouse mirar | V camara | Esc soltar mouse");
    }
}
