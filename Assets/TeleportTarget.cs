using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class TeleportTarget : MonoBehaviour
{
    private Vector3 posA = new Vector3(-1824.11f, 0.463f, -606.96f);
    private Vector3 posB = new Vector3(-1815.054f, 0.836f, -606.55f);

    private bool enPosA = true;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log(" Rosa tocada por el Player, preparando teletransporte...");

            // Inicia la corutina con delay
            StartCoroutine(TeleportAfterDelay(collision.gameObject));
        }
    }

    private IEnumerator TeleportAfterDelay(GameObject player)
    {
        // Espera entre 3 y 5 segundos
        yield return new WaitForSeconds(Random.Range(3f, 5f));

        // Alternar entre posiciones
        if (Vector3.Distance(transform.position, posA) < 0.1f)
        {
            transform.position = posB;
            Debug.Log("Rosa estaba en PosA → se movió a PosB");
        }
        else
        {
            transform.position = posA;
            Debug.Log("Rosa estaba en PosB → se movió a PosA");
        }

        enPosA = !enPosA;

        // Recalcular destino del agente rojo
        NavMeshAgent agent = player.GetComponent<NavMeshAgent>();
        if (agent != null)
        {
            agent.SetDestination(transform.position);
            Debug.Log(" Agente rojo recalculó destino hacia la nueva posición de la rosa");
        }
    }
}
