using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem.Android;

public class AgentController : MonoBehaviour
{
    public NavMeshAgent agent;
    public Animator anim;

    void Start()
    {
        if(agent == null)
        {
            agent = GetComponent<NavMeshAgent>();
        }

        if(anim  == null)
        {
            anim = GetComponent<Animator>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (agent == null || anim == null)
            return;

        Vector3 velocity = agent.velocity;
        anim.SetFloat("Speed", velocity.magnitude);
    }
}
