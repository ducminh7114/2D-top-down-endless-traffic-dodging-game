
using UnityEngine;

public class PlayAnim: MonoBehaviour
{
    public Animator animator;
    public string animationName = "Shiny_2";

    private void Start()
    {
        animator.Play(animationName, 0, 0f);
    }
}

