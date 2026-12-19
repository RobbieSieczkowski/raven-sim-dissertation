using UnityEngine;
using UnityEngine.Rendering;

public class RavenAgent
{
    public Transform transform;

    public float noiseOffset;

    public float stress = 0f;

    public RavenAgent(Transform birdTransform, float offset)
    {
        transform = birdTransform;

        noiseOffset = offset;
    }
}
