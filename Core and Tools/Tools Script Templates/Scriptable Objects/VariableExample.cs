using UnityEngine;

namespace ToolTemplates.Data
{
    /// <summary>Uses the shared variable or creates an isolated copy for this object.</summary>
    public class VariableExample : MonoBehaviour
    {
        public IntVariable Current { get; private set; }

        [SerializeField] IntVariable source;
        [SerializeField] SignalChannel increment;
        [SerializeField] bool useCopy = true;

        private IntVariable copy;


        void Awake()
        {
            if (source == null || increment == null)
            {
                enabled = false;
                return;
            }

            if (useCopy)
            {
                copy = Instantiate(source);
                copy.ResetValue();
            }

            Current = useCopy ? copy : source;
        }

        void OnEnable()
        {
            if (increment != null && Current != null)
                increment.Raised += AddOne;
        }

        void OnDisable()
        {
            if (increment != null)
                increment.Raised -= AddOne;
        }

        void OnDestroy()
        {
            if (copy != null)
                Destroy(copy);
        }

        private void AddOne()
        {
            Current.Set(Current.Value + 1);
            Debug.Log($"{name}: {Current.Value}", this);
        }
    }
}
