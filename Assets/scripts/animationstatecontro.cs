using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;

public class animationstatecontro : MonoBehaviour
{
    Animator animator;
    int iswalkingHash;
    int isrunningHash;
    int walkbackHash;
    int leftsidewalkHash;
    int rightsidewalkHash;

    public float rotationSpeed = 10f;

    void Start()
    {
        animator = GetComponent<Animator>();
        iswalkingHash = Animator.StringToHash("iswalking");
        isrunningHash = Animator.StringToHash("isrunning");
        walkbackHash = Animator.StringToHash("walkback");
        leftsidewalkHash = Animator.StringToHash("leftsidewalk");
        rightsidewalkHash = Animator.StringToHash("rightsidewalk");
    }

    void Update()
    {
        bool iswalking = animator.GetBool(iswalkingHash);
        bool isrunning = animator.GetBool(isrunningHash);
        bool walkback = animator.GetBool(walkbackHash);
        bool leftsidewalk = animator.GetBool(leftsidewalkHash);
        bool rightsidewalk = animator.GetBool(rightsidewalkHash);

        bool forwardpressed = Keyboard.current.wKey.isPressed;
        bool sprint = Keyboard.current.leftShiftKey.isPressed && forwardpressed;
        bool back = Keyboard.current.sKey.isPressed;
        bool left = Keyboard.current.aKey.isPressed;
        bool right = Keyboard.current.dKey.isPressed;

        // Rotate player with mouse
        float mouseX = Mouse.current.delta.x.ReadValue();
        transform.Rotate(Vector3.up * mouseX * rotationSpeed * Time.deltaTime);

        // walking
        if (!iswalking && forwardpressed)
        {
            animator.SetBool(iswalkingHash, true);
        }
        if (iswalking && !forwardpressed)
        {
            animator.SetBool(iswalkingHash, false);
        }

        // running
        if (!isrunning && sprint)
        {
            animator.SetBool(isrunningHash, true);
        }
        if (isrunning && !sprint)
        {
            animator.SetBool(isrunningHash, false);
        }

        // back
        if (!walkback && back)
        {
            animator.SetBool(walkbackHash, true);
        }
        if (walkback && !back)
        {
            animator.SetBool(walkbackHash, false);
        }

        // left
        if (!leftsidewalk && left)
        {
            animator.SetBool(leftsidewalkHash, true);
        }
        if (leftsidewalk && !left)
        {
            animator.SetBool(leftsidewalkHash, false);
        }

        // right
        if (!rightsidewalk && right)
        {
            animator.SetBool(rightsidewalkHash, true);
        }
        if (rightsidewalk && !right)
        {
            animator.SetBool(rightsidewalkHash, false);
        }
    }

}
