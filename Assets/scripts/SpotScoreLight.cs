using UnityEngine;

public class SpotScoreLight : MonoBehaviour
{
    public Transform target;

    public float height = 4f;
    public float backOffset = 2f;
    public float followSpeed = 6f;
    public float lookSpeed = 10f;

    void LateUpdate()
    {
        if (target == null) return;

        // Calculate target position
        Vector3 targetPos = target.position + Vector3.up * height - Vector3.back * backOffset;
        transform.position = Vector3.Lerp(transform.position, targetPos, followSpeed * Time.deltaTime);

        // Look at the target
        Quaternion lookRotation = Quaternion.LookRotation(target.position - transform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, lookSpeed * Time.deltaTime);
    }
   
    void Start()
    {
        
    }

    void Update()
    {
        
    }
}
