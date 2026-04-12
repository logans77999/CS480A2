using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Observer : MonoBehaviour
{
    public Transform player;
    public PlayerMovement playerMovement;
    public GameEnding gameEnding;
    public PlayerHealth playerHealth;

    bool m_IsPlayerInRange;

    void OnTriggerEnter(Collider other)
    {
        if (other.transform == player)
        {
            m_IsPlayerInRange = true;
            playerMovement.EnterDangerZone();
            if (playerHealth != null)
            {
                playerHealth.StartTakingDamage();
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.transform == player)
        {
            m_IsPlayerInRange = false;
            playerMovement.ExitDangerZone();
            if (playerHealth != null)
            {
                playerHealth.StopTakingDamage();
            }
        }
    }

    void Update()
    {
        if (m_IsPlayerInRange)
        {
            Vector3 direction = player.position - transform.position + Vector3.up;
            direction.Normalize();

            float dot = Vector3.Dot(transform.forward, direction);

            if (dot > 0.5f)
            {
                Ray ray = new Ray(transform.position, direction);
                RaycastHit hit;

                if (Physics.Raycast(ray, out hit))
                {
                    if (hit.collider.transform == player)
                    {
                        // Only end game if player is visible AND dead
                        if (playerHealth != null && playerHealth.IsDead())
                        {
                            gameEnding.CaughtPlayer();
                        }
                    }
                }
            }
        }
    }
}