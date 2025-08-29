using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MyPlayer : MonoBehaviour
{
    private Animator animator;
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        animator.SetBool("Run",Input.GetKey(KeyCode.W));
        float direction = Input.GetAxis("Horizontal");
        animator.SetFloat("Direction", direction);
        if(Input.GetMouseButton(0)){
            animator.SetTrigger("Attack");
        }
    }
}
