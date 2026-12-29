using UnityEngine;

namespace ToolTemplates.Specialized
{
    /// <summary>Raises an Animator trigger when the attached state finishes.</summary>
    public class StateSignal : StateMachineBehaviour
    {
        [SerializeField] string exitTrigger;


        public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            if (!string.IsNullOrWhiteSpace(exitTrigger))
                animator.SetTrigger(exitTrigger);
        }
    }
}
