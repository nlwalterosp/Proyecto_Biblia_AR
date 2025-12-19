using UnityEngine;

public class CharacterControllerSimple : MonoBehaviour
{
    private Animator animator;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void PlayIntro()
    {
        animator.SetTrigger("Show");
    }
}
