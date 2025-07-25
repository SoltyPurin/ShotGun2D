using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimeTestMove : MonoBehaviour
{
    [SerializeField] Animator animator;
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.I))
        animator.SetTrigger("1Trigger");
    }
}
