using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Portal : MonoBehaviour
{
    [SerializeField] private Transform otherPortal;

    private GameObject player;
    private Animator anim;


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (!player)
            {
                player = other.gameObject;
                anim = player.GetComponent<Animator>();
            }
            
            if (Vector2.Distance(transform.position, player.transform.position) > 0.5f)
            {
                StartCoroutine(portalInAnimation());
            }
        }
    }

    private IEnumerator portalInAnimation()
    {
        PlayerController playerController = player.GetComponent<PlayerController>();
        //anim.SetTrigger("portalIn");
        playerController.DisableMovementInputActions();
        anim.Play("portalIn");
        yield return new WaitForSeconds(0.1f);
        player.transform.position = otherPortal.position;
        //anim.SetTrigger("portalOut");
        anim.Play("portalOut");
        yield return new WaitForSeconds(0.1f);
        playerController.EnableMovementInputActions();
    }
}
