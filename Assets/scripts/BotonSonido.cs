using UnityEngine;

// Boton de piso: cuando la capsula lo toca, suena un tono y cambia de color.
// El tono se genera por codigo, no hacen falta archivos de audio.
[RequireComponent(typeof(Collider))]
public class BotonSonido : MonoBehaviour
{
    public enum Onda { Seno, Cuadrada, Sierra }

    public float frecuencia = 440f;
    public Onda forma = Onda.Seno;
    public float duracion = 0.35f;
    [Range(0f, 1f)] public float volumen = 0.4f;

    private AudioSource fuente;
    private Renderer rend;
    private Color colorOriginal;

    private void Awake()
    {
        fuente = gameObject.AddComponent<AudioSource>();
        fuente.playOnAwake = false;
        fuente.spatialBlend = 0f;
        fuente.clip = CrearTono();

        rend = GetComponent<Renderer>();
        if (rend != null) colorOriginal = rend.material.color;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<CharacterController>() == null) return;
        fuente.Stop();
        fuente.volume = volumen;
        fuente.Play();
        if (rend != null) rend.material.color = Color.white;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponent<CharacterController>() == null) return;
        if (rend != null) rend.material.color = colorOriginal;
    }

    private AudioClip CrearTono()
    {
        int sr = 44100;
        int n = Mathf.CeilToInt(sr * duracion);
        var datos = new float[n];
        for (int i = 0; i < n; i++)
        {
            float t = (float)i / sr;
            float fase = (t * frecuencia) % 1f;
            float v;
            switch (forma)
            {
                case Onda.Cuadrada: v = fase < 0.5f ? 1f : -1f; break;
                case Onda.Sierra: v = 2f * fase - 1f; break;
                default: v = Mathf.Sin(2f * Mathf.PI * frecuencia * t); break;
            }
            float env = Mathf.Min(1f, (n - i) / (sr * 0.1f)); // fade out
            datos[i] = v * env;
        }
        var clip = AudioClip.Create("tono_" + frecuencia, n, 1, sr, false);
        clip.SetData(datos, 0);
        return clip;
    }
}
