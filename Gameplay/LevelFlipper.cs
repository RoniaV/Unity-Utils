using UnityEngine;

/// <summary>Mirrors a level horizontally and/or vertically, randomly on start or on demand.</summary>
public class LevelFlipper : MonoBehaviour
{
    [Header("Random flip on start")]
    [SerializeField] bool randomizeOnAwake = true;
    [SerializeField] bool canFlipHorizontally = true;
    [SerializeField] bool canFlipVertically = false;
    [Tooltip("Use a fixed seed to get the same result every time.")]
    [SerializeField] bool useSeed = false;
    [SerializeField] int seed = 0;
    [Header("Elements to flip")]
    [Tooltip("Objects that are moved to the mirrored position (their local position is inverted).")]
    [SerializeField] Transform[] mirroredPositions;
    [Tooltip("Objects that are mirrored through a negative local scale, such as walls or sprites.")]
    [SerializeField] Transform[] mirroredScales;

    private System.Random random;


    void Awake()
    {
        random = useSeed ? new System.Random(seed) : new System.Random();

        if (!randomizeOnAwake)
            return;

        Flip(canFlipHorizontally && RandomBool(), canFlipVertically && RandomBool());
    }

    public void Flip(bool horizontal, bool vertical)
    {
        foreach (Transform element in mirroredPositions)
            FlipLocalPosition(element, horizontal, vertical);

        foreach (Transform element in mirroredScales)
            FlipLocalScale(element, horizontal, vertical);
    }

    private bool RandomBool()
    {
        return random.Next(2) == 0;
    }

    private static void FlipLocalPosition(Transform element, bool horizontal, bool vertical)
    {
        Vector3 position = element.localPosition;
        position.x = horizontal ? -position.x : position.x;
        position.y = vertical ? -position.y : position.y;
        element.localPosition = position;
    }

    private static void FlipLocalScale(Transform element, bool horizontal, bool vertical)
    {
        Vector3 scale = element.localScale;
        scale.x = horizontal ? -scale.x : scale.x;
        scale.y = vertical ? -scale.y : scale.y;
        element.localScale = scale;
    }
}
