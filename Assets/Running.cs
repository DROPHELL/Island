using UnityEngine;

public class Running : StateMachineBehaviour
{
    private UnityEngine.AI.NavMeshAgent _nav;
    private float latestDirectionChangeTime;
    public float directionChangeTime = 5f;
    public float WolfVelocity = 50f;

    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        animator.SetInteger("nextState", 0);

        _nav = animator.GetComponent<UnityEngine.AI.NavMeshAgent>();
        _nav.ResetPath();

        Vector3 dir = new Vector3(Random.Range(-1f, 1f), 0, Random.Range(-1f, 1f)).normalized;
        Vector3 move = dir * WolfVelocity;

        Vector3 pos = new Vector3(
            animator.rootPosition.x + move.x,
            animator.rootPosition.y,
            animator.rootPosition.z + move.z
        );

        _nav.SetDestination(pos);
        latestDirectionChangeTime = Time.time;
    }

    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (Time.time - latestDirectionChangeTime > directionChangeTime)
        {
            latestDirectionChangeTime = Time.time;
            _nav.ResetPath();
            animator.SetInteger("nextState", Random.Range(1, 4)); // 1,2 або 3
        }
    }
}
