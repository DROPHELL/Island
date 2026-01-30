using UnityEngine;

public class TriggerWolf : MonoBehaviour
{
    Animator _animator;
    Transform _player;

    public float followDistance = 6f;
    public float stopDistance = 8f;

    void Start()
    {
        _player = GameObject.FindGameObjectWithTag("Player").transform;
        _animator = GetComponent<Animator>();
    }

    void Update()
    {
        float dist = Vector3.Distance(transform.position, _player.position);

        if (dist < followDistance)
            _animator.SetBool("isNearPlayer", true);
        else if (dist > stopDistance)
            _animator.SetBool("isNearPlayer", false);
    }
}
