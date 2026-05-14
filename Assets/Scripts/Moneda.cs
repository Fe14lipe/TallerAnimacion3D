using UnityEngine;

public class Moneda : MonoBehaviour
{
    [Header("Ajustes Visuales")]
    public float velocidadGiro = 150f;

    [Header("Efectos (VFX)")]
    // Arrastra aquí el Prefab azul de tu Particle System
    public GameObject efectoExplosion;

    [Header("Ajustes de Sonido")]
    public AudioClip sonidoMoneda;
    [Range(0f, 1f)]
    public float volumen = 5f;

    void Update()
    {
        // Gira la moneda de lado
        transform.Rotate(Vector3.right * velocidadGiro * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        // Verifica que el personaje tenga el Tag "Player"
        if (other.CompareTag("Player"))
        {
            // 1. APARECER FRAGMENTOS
            if (efectoExplosion != null)
            {
                // Crea las partículas en la misma posición que la moneda
                GameObject particulas = Instantiate(efectoExplosion, transform.position, Quaternion.identity);

                // Destruye el objeto de las partículas después de 2 segundos para no gastar memoria
                Destroy(particulas, 2f);
            }

            // 2. SONIDO
            if (sonidoMoneda != null)
            {
                AudioSource.PlayClipAtPoint(sonidoMoneda, transform.position, volumen);
            }

            // 3. LOG Y DESTRUCCIÓN
            Debug.Log("¡Moneda recogida con efectos!");
            Destroy(gameObject);
        }
    }
}