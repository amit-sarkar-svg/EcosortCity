using UnityEngine;

public enum TruckState
{
    Idle,
    CarryingWaste
}

public class TruckController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float acceleration = 15f;
    public float maxSpeed = 12f;
    public float turnSpeed = 100f;
    public float brakeForce = 25f;
    public float boostMultiplier = 2f;

    private float currentSpeed = 0f;

    [Header("Collection Settings")]
    public float collectRange = 8f;

    private TruckState state = TruckState.Idle;
    private Building targetBuilding;

    private float collectedWaste = 0f;
    private WasteType collectedWasteType;

    public Transform recyclingPlant;
    public Transform landfill;

    public GameObject garbageMesh;

    [Header("Radio System")]
    public AudioSource radioSource;
    public KeyCode radioKey = KeyCode.R;
    private bool isRadioOn = false;

    void Start()
    {
        // 🔊 Auto assign audio source
        if (radioSource == null)
            radioSource = GetComponent<AudioSource>();

        // 🚫 Start empty
        if (garbageMesh != null)
            garbageMesh.SetActive(false);
    }

    void Update()
    {
        HandleRadio();       // 🎵 Radio
        HandleInteraction(); // 🟢 E interaction
        HandleManualMovement(); // 🚛 Driving
    }

    // 🚛 GTA STYLE MOVEMENT
    void HandleManualMovement()
    {
        float moveInput = Input.GetAxis("Vertical");
        float turnInput = Input.GetAxis("Horizontal");

        float speedLimit = maxSpeed;

        if (Input.GetKey(KeyCode.LeftShift))
            speedLimit *= boostMultiplier;

        if (moveInput != 0)
            currentSpeed += moveInput * acceleration * Time.deltaTime;
        else
            currentSpeed = Mathf.Lerp(currentSpeed, 0, 2f * Time.deltaTime);

        if (Input.GetKey(KeyCode.Space))
            currentSpeed = Mathf.Lerp(currentSpeed, 0, brakeForce * Time.deltaTime);

        currentSpeed = Mathf.Clamp(currentSpeed, -maxSpeed / 2f, speedLimit);

        transform.Translate(Vector3.forward * currentSpeed * Time.deltaTime);

        if (Mathf.Abs(currentSpeed) > 0.1f)
        {
            float direction = currentSpeed > 0 ? 1 : -1;
            transform.Rotate(Vector3.up, turnInput * turnSpeed * direction * Time.deltaTime);
        }
    }

    // 🟢 INTERACTION SYSTEM
    void HandleInteraction()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            Collider[] hits = Physics.OverlapSphere(transform.position, collectRange);

            foreach (Collider hit in hits)
            {
                // 🟢 BUILDING → COLLECT
                Building building = hit.GetComponentInParent<Building>();

                if (building != null && state == TruckState.Idle)
                {
                    Debug.Log("Collected from: " + building.name);
                    targetBuilding = building;
                    CollectFromBuilding();
                    return;
                }

                // 🔵 DELIVER
                if (state == TruckState.CarryingWaste)
                {
                    if (hit.CompareTag("Landfill"))
                    {
                        Debug.Log("Dumped at Landfill 💀");
                        DeliverWaste();
                        return;
                    }

                    if (hit.CompareTag("Recycling"))
                    {
                        Debug.Log("Sent to Recycling ♻️");
                        DeliverWaste();
                        return;
                    }
                }
            }

            Debug.Log("Nothing to interact with!");
        }
    }

    // 🗑️ COLLECT
    void CollectFromBuilding()
    {
        if (targetBuilding == null) return;

        collectedWaste = targetBuilding.CollectWaste();
        collectedWasteType = targetBuilding.wasteType;

        if (garbageMesh != null)
            garbageMesh.SetActive(true);

        state = TruckState.CarryingWaste;
    }

    // 🚮 DELIVER
    void DeliverWaste()
    {
        if (GameManager.Instance != null)
        {
            if (collectedWasteType == WasteType.Hazardous)
            {
                GameManager.Instance.IncreasePollution(collectedWaste * 0.3f);
                Debug.Log("Sent to landfill");
            }
            else
            {
                GameManager.Instance.AddMoney(collectedWaste * 5f);
                GameManager.Instance.ReducePollution(collectedWaste * 0.5f);
                Debug.Log("Recycled");
            }
        }
        else
        {
            Debug.LogWarning("GameManager not found!");
        }

        if (garbageMesh != null)
            garbageMesh.SetActive(false);

        collectedWaste = 0f;
        state = TruckState.Idle;
    }

    // 🎵 RADIO SYSTEM
    void HandleRadio()
    {
        if (Input.GetKeyDown(radioKey))
        {
            if (radioSource == null)
            {
                Debug.LogWarning("No AudioSource attached!");
                return;
            }

            isRadioOn = !isRadioOn;

            if (isRadioOn)
            {
                radioSource.Play();
                Debug.Log("Radio ON 📻");
            }
            else
            {
                radioSource.Stop();
                Debug.Log("Radio OFF");
            }
        }
    }

    // 💥 COLLISION DAMAGE
    void OnCollisionEnter(Collision collision)
    {
        float impactForce = collision.relativeVelocity.magnitude;

        if (impactForce > 2f)
        {
            float damage = impactForce * 2f;

            VehicleHealth myHealth = GetComponent<VehicleHealth>();
            if (myHealth != null)
                myHealth.TakeDamage(damage);

            VehicleHealth otherHealth = collision.gameObject.GetComponent<VehicleHealth>();
            if (otherHealth != null)
                otherHealth.TakeDamage(damage);
        }

        if (impactForce > 5f)
        {
            Debug.Log("BIG CRASH 💥");
        }
    }
}