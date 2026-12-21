using UnityEngine;

public class IntroSequenceManager : MonoBehaviour
{
    [Header("Boss")]
    [SerializeField] private Animator bossAnimator;
    [SerializeField] private string isAngryParam = "Is_Angry";

    // Collega questo metodo all'evento onFirstBlink di VRFadeScreen
    public void StartBossAngry()
    {
        if (bossAnimator != null)
            bossAnimator.SetBool(isAngryParam, true);
    }

    public void StopBossAngry()
    {
        if (bossAnimator != null)
            bossAnimator.SetBool(isAngryParam, false);
    }
}
