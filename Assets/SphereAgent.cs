using UnityEngine;
using UnityEngine.AI;

public class SphereAgent : MonoBehaviour
{
    public Transform target;
    private NavMeshAgent agent;
    private LineRenderer line;
    public AudioSource arrivalSound;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.SetDestination(target.position);

        // Crear LineRenderer
        line = gameObject.AddComponent<LineRenderer>();
        line.widthMultiplier = 0.1f;
        line.material = new Material(Shader.Find("Sprites/Default"));
        line.startColor = Color.cyan;
        line.endColor = Color.blue;
    }

    void Update()
    {
        // Dibujar ruta
        if (agent.hasPath)
        {
            line.positionCount = agent.path.corners.Length;
            line.SetPositions(agent.path.corners);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Target")) // etiqueta la rosa como "Target"
        {
            // reproducir sonido SIEMPRE
            if (arrivalSound != null)
            {
                arrivalSound.Play();
                Debug.Log(" Agente rojo tocó la rosa : sonido reproducido");
            }

            // resetear y recalcular destino
            agent.ResetPath();
            agent.SetDestination(collision.gameObject.transform.position);
            Debug.Log(" Agente rojo recalculó destino hacia la nueva posición de la rosa");
        }
    }
}
