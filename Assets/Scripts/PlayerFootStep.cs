using UnityEngine;

public class PlayerFootStep : MonoBehaviour
{
    [SerializeField] private ParticleSystem footStepEffect;
    [SerializeField] private string targetTag = "Ground";
 
    void OnCollisionEnter2D(Collision2D other)
    {
        if(other.gameObject.CompareTag(targetTag))
        {
            footStepEffect.Play();
        }
    }

    
}
