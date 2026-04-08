using UnityEngine;

public class SphereInteraction : MonoBehaviour
{
    public Transform player;
    public Transform holdPoint;
    public GameObject objectToSpawn;
    public float interactDistance = 10f;
    public float throwForce = 10f;

    private Rigidbody rb;
    private bool isHeld = false;
    private bool hasBeenThrown = false;
    private bool hasSpawned = false;
    private float throwTime = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        Debug.Log("SphereInteraction Start");
    }

    void Update()
    {
        float distance = Vector3.Distance(player.position, transform.position);

        if (distance <= interactDistance && Input.GetKeyDown(KeyCode.E) && !isHeld && !hasBeenThrown)
        {
            Debug.Log("E pressed - grabbing sphere");
            GrabSphere();
        }

        if (isHeld && Input.GetKeyDown(KeyCode.Q))
        {
            Debug.Log("Q pressed - throwing sphere");
            ThrowSphere();
        }
    }

    void GrabSphere()
    {
        isHeld = true;
        hasSpawned = false;
        hasBeenThrown = false;

        rb.isKinematic = true;
        transform.SetParent(holdPoint);
        transform.localPosition = Vector3.zero;
    }

    void ThrowSphere()
    {
        isHeld = false;
        hasBeenThrown = true;
        throwTime = Time.time;

        transform.SetParent(null);
        rb.isKinematic = false;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.AddForce(holdPoint.forward * throwForce, ForceMode.Impulse);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!hasBeenThrown || hasSpawned)
            return;

        // ignore instant collision right after throw
        if (Time.time - throwTime < 0.3f)
            return;

        // only spawn when it hits the actual ground object
        if (collision.gameObject.name == "Ground")
        {
            Debug.Log("Sphere hit Ground");
            SpawnObjectAtLandingPoint();
        }
    }

    void SpawnObjectAtLandingPoint()
    {
        hasSpawned = true;
        hasBeenThrown = false;

        Vector3 spawnPosition = transform.position;

        RaycastHit hit;
        if (Physics.Raycast(transform.position, Vector3.down, out hit, 10f))
        {
            spawnPosition = hit.point;
        }

        spawnPosition.y += 0.1f;

        Instantiate(objectToSpawn, spawnPosition, Quaternion.identity);
        Debug.Log("Spawned object at: " + spawnPosition);
    }
}