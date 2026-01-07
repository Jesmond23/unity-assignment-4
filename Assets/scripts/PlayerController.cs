using UnityEngine;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    private Animator anim;
    private CharacterController cc;
    public Animator spotlightAnimator;

    [Header("Movement")]
    public float moveSpeed = 3f;
    public float rotateSpeed = 10f;

    [Header("Jump/Gravity")]
    public float jumpSpeed = 5.5f;
    public float gravity = -20f;   
    private float vY = 0f;

    [Header("Basketball Shooting")]
    public GameObject basketballPrefab;
    public Transform throwPoint;
    public float throwForce = 8f;
    public float throwAngle = 90f;

    [Header("Game settings")]
    public int score = 0;

    private bool canThrow = true;
    private float throwCooldown = 0.5f;
    private float lastThrowTime;

    void Start()
    {
        anim = GetComponent<Animator>();
        cc   = GetComponent<CharacterController>();

        // Create throw point if not assigned
        if (throwPoint == null)
        {
            GameObject tp = new GameObject("ThrowPoint");
            tp.transform.parent = transform;
            tp.transform.localPosition = new Vector3(0.5f, 1.5f, 0.5f);
            throwPoint = tp.transform;
        }
    }

    void Update()
    {
        // Input
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        Vector3 move = new Vector3(h, 0f, v);
        float planar = move.magnitude;

        // Rotate toward motion
        if (planar > 0.01f)
        {
            Quaternion target = Quaternion.LookRotation(move.normalized, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, target, rotateSpeed * Time.deltaTime);
        }

        // Jump (trigger BEFORE velocity so anim starts this frame)
        bool grounded = cc.isGrounded;
        if (grounded && Input.GetKeyDown(KeyCode.Space))
        {
            anim.SetTrigger("isJump");  
            vY = jumpSpeed;
        }

        // Gravity
        if (grounded && vY < 0f) vY = -0.1f; else vY += gravity * Time.deltaTime;

        // Stop sliding during one-shot actions
        bool inThrow   = anim.GetCurrentAnimatorStateInfo(0).IsName("Throw");
        bool inVictory = anim.GetCurrentAnimatorStateInfo(0).IsName("Victory");

        Vector3 velocity = Vector3.zero;
        if (!inThrow && !inVictory) velocity = move.normalized * moveSpeed;
        velocity.y = vY;

        cc.Move(velocity * Time.deltaTime);

        // Animator params
        anim.SetFloat("Speed", planar);
        // Throw basketball
        if (Input.GetMouseButtonDown(0) && canThrow && Time.time - lastThrowTime > throwCooldown)
        {
            anim.SetTrigger("Throw");
            Invoke("SpawnBasketball", 0.3f); // Delay to sync with animation
            lastThrowTime = Time.time;
        }
        
        // Victory celebration
        if (Input.GetKeyDown(KeyCode.C))
        {
            anim.SetTrigger("Victory");
        }
    }

  

public Transform[] hoopAims;   
public float launchSpeed = 11f;   // tweak
public float facingBias = 0.25f;
[Range(0f,1f)] public float arc = 0.25f; 

Transform SelectHoopAim() {
    if (hoopAims == null || hoopAims.Length == 0) return null;

    // score hoops by angle and distance
    Transform best = null;
    float bestScore = float.NegativeInfinity;

    Vector3 pos = throwPoint.position;
    Vector3 fwd = transform.forward;

    foreach (var h in hoopAims) {
        if (!h) continue;
        Vector3 to = h.position - pos;
        float distXZ = new Vector3(to.x, 0, to.z).magnitude;
        float dirScore = Vector3.Dot(fwd, to.normalized); // 1=forward, -1=behind
        float score = dirScore * (1f + facingBias) - distXZ * 0.05f;
        if (score > bestScore) { bestScore = score; best = h; }
    }
    return best;
}

bool ComputeLaunch(Vector3 start, Vector3 end, float speed, out Vector3 v0) {
    v0 = Vector3.zero;
    Vector3 g = Physics.gravity;        
    Vector3 to = end - start;
    Vector3 toXZ = new Vector3(to.x, 0f, to.z);
    float y = to.y;
    float xz = toXZ.magnitude;
    float s2 = speed * speed;
    float gY = -g.y;

    float disc = s2*s2 - gY*(gY*xz*xz + 2f*y*s2);
    if (disc < 0f) return false;           // unreachable with this speed

    float root = Mathf.Sqrt(disc);
    // choose the lower angle so that it's more natural. Use +root for higher arc.
    float t = Mathf.Sqrt((s2 - root) / gY);

    Vector3 v0xz = toXZ.normalized * (xz / t);
    float v0y = y / t + 0.5f * gY * t;

    v0 = v0xz + Vector3.up * v0y;
    return true;
}

void SpawnBasketball() {
    if (!basketballPrefab) return;

    var ball = Instantiate(basketballPrefab, throwPoint.position, Quaternion.identity);
    var rb = ball.GetComponent<Rigidbody>();
    if (rb) {
        var target = SelectHoopAim();
        Vector3 v0;
        if (target && ComputeLaunch(throwPoint.position, target.position, launchSpeed, out v0)) {
            rb.linearVelocity = v0;                 
        } else {
            Vector3 dir = Quaternion.AngleAxis(35f, transform.right) * transform.forward;
            rb.linearVelocity = dir.normalized * 10f;
        }
        rb.useGravity = true;
    }
    Destroy(ball, 5f);
}


    public void AddScore(int points)
    {
        score += points;
        Debug.Log("Score " + score);
        if (spotlightAnimator) spotlightAnimator.SetTrigger("PlaySpotLight");
    }
}
