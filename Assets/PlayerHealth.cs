using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField]
    private EventReference deathStinger;
    private bool isDead;
    
    public void Die()
    {
        if (isDead)
            return;
        isDead = true;
        // Play the FMOD event at the player's world position.
        RuntimeManager.PlayOneShot(deathStinger, transform.position);
        // Add your death logic here.
        // For example:
        // animator.SetTrigger("Death");
        // Disable movement;
        // Reload the level;
    }

}
