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
        StartCoroutine(moveToPortal());
        yield return new WaitForSeconds(0.2f);
        player.transform.position = otherPortal.position;
        //anim.SetTrigger("portalOut");
        anim.Play("portalOut");
        yield return new WaitForSeconds(0.2f);
        playerController.EnableMovementInputActions();
    }
    
    private IEnumerator moveToPortal()
    {
        float timer = 0;
        while (timer <= 0.2f)
        {
            player.transform.position =
                Vector2.MoveTowards(player.transform.position, transform.position, Time.deltaTime * 6);
            yield return new WaitForEndOfFrame();
            timer += Time.deltaTime;
        }
    }
}
