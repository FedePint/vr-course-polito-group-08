using UnityEngine;

[ExecuteAlways]
public class PoseFromClip : MonoBehaviour
{
    public AnimationClip clip;
    public float time = 0f;

    void OnEnable() { Apply(); }

    [ContextMenu("Apply Pose")]
    void Apply()
    {
#if UNITY_EDITOR
        if (!Application.isPlaying && clip != null)
            clip.SampleAnimation(gameObject, time);
#endif
    }
}