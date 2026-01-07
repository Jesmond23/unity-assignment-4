using UnityEngine;


[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(SphereCollider))]


public class Basketball : MonoBehaviour
{
    private Rigidbody rb;
    private AudioSource audioSource;
    
    [Header("Ball Settings")]
    public float bounciness = 0.7f;
    public AudioClip bounceSound;

    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();

        //Set up physics material
        PhysicsMaterial bouncyMat = new PhysicsMaterial();
        bouncyMat.bounciness = bounciness;
        bouncyMat.bounceCombine = PhysicsMaterialCombine.Maximum;
        GetComponent<SphereCollider>().material = bouncyMat;
    }

    void OnCollisionEnter(Collision collision)
    {
        //Play bounce sound if ball hits ground or wall

        if(audioSource!=null && bounceSound != null && collision.relativeVelocity.magnitude >2f)
        {
            audioSource.PlayOneShot(bounceSound,0.5f);
        }

    }

    
    void Update()
    {
        
    }
}
