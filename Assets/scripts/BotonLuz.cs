using UnityEngine;

// Boton de pared que prende/apaga las luces de la casa cada vez que lo tocas.
[RequireComponent(typeof(Collider))]
public class BotonLuz : MonoBehaviour
{
    public Light[] luces;
    public Renderer[] focos;   // las esferas del techo, para que se vean apagadas
    public Color colorApagado = new Color(0.15f, 0.15f, 0.15f);

    private Color[] coloresEncendido;
    private Renderer rend;
    private Color colorOriginal;
    private bool encendido = true;

    private void Awake()
    {
        coloresEncendido = new Color[focos.Length];
        for (int i = 0; i < focos.Length; i++)
            coloresEncendido[i] = focos[i].material.color;

        rend = GetComponent<Renderer>();
        if (rend != null) colorOriginal = rend.material.color;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<CharacterController>() == null) return;

        encendido = !encendido;
        foreach (var l in luces) l.enabled = encendido;
        for (int i = 0; i < focos.Length; i++)
            focos[i].material.color = encendido ? coloresEncendido[i] : colorApagado;

        if (rend != null) rend.material.color = Color.white;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponent<CharacterController>() == null) return;
        if (rend != null) rend.material.color = colorOriginal;
    }
}
