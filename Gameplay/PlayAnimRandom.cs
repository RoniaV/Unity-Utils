using System.Collections;
using UnityEngine;

/// <summary>Fires an Animator trigger periodically, waiting a random time between each one.</summary>
[RequireComponent(typeof(Animator))]
public class PlayAnimRandom : MonoBehaviour
{
    [SerializeField] float minTime = 1f;
    [SerializeField] float maxTime = 10f;
    [SerializeField] string triggerName = "Play";

    private Animator animator;
    private int triggerHash;


    void Awake()
    {
        animator = GetComponent<Animator>();
        triggerHash = Animator.StringToHash(triggerName);
    }

    void OnEnable()
    {
        StartCoroutine(PlayRoutine());
    }

    void OnDisable()
    {
        StopAllCoroutines();
    }

    private IEnumerator PlayRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(minTime, maxTime));
            animator.SetTrigger(triggerHash);
        }
    }
}
