using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class ClickPointDetector : MonoBehaviour
{
    public GameObject paticle;
    public LayerMask mask;
    public float distance = 1000f;
    public NavMeshAgent[] agents;

    public void OnAttack()
    {
        Vector2 pointer = Mouse.current.position.value;
        Ray ray = Camera.main.ScreenPointToRay(pointer);
        if(Physics.Raycast(ray, out RaycastHit hit, distance, mask))
        {
            Debug.Log(hit.point);
            paticle.SetActive(true);
            paticle.transform.position = hit.point + Vector3.up * 0.01f;

            foreach (NavMeshAgent a in agents)
            {
                a.SetDestination(hit.point);
            }
        }
    }
}
