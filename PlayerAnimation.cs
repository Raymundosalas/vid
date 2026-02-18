using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    private Animator animator;
    private bool enMovimiento = false;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        float movimiento = Input.GetAxis("Horizontal");

        if (movimiento != 0)
        {
            enMovimiento = true;
        }
        else
        {
            enMovimiento = false;
        }

        animator.SetBool("isRunning", enMovimiento);
    }
}
