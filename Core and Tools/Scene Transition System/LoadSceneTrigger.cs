using UnityEngine;

/// <summary>Loads a scene, by name or by build index, with the chosen transitions. Call Load from a UnityEvent, e.g. a button.</summary>
public class LoadSceneTrigger : MonoBehaviour
{
    public enum SceneSource
    {
        SceneName,
        BuildIndex
    }

    [SerializeField] SceneSource sceneSource = SceneSource.SceneName;
    [SerializeField] string sceneName;
    [SerializeField] int buildIndex;
    [SerializeField] SceneTransition outTransition;
    [SerializeField] SceneTransition inTransition;


    public void Load()
    {
        if (sceneSource == SceneSource.SceneName)
            SceneLoader.I.Load(sceneName, outTransition, inTransition);
        else
            SceneLoader.I.Load(buildIndex, outTransition, inTransition);
    }
}
