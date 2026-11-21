using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class OrbitAndLaunch : MonoBehaviour
{
    [Header("中心オブジェクト")]
    [SerializeField] private Transform centerObject;

    [Header("接続線")]
    [SerializeField] private ObjectConnector connector;

    [Header("発射設定")]
    [SerializeField] private float launchPower = 1.5f;
    [SerializeField] private float maxAngularSpeed = 3f;
    [SerializeField] private float radius = 4f;

    [Header("着地・停止")]
    [SerializeField] private float _groundStopSpeed = 15f;
    private bool hasLanded = false;

    private Rigidbody2D rb;
    private Camera mainCamera;

    private bool isDragging;
    private bool hasLaunched;

    private float angleOffset;
    private float previousAngle;
    private float angularVelocity;

    private float originalGravityScale;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        mainCamera = Camera.main;

        originalGravityScale = rb.gravityScale;
    }

    void Update()
    {
        if (!hasLanded) return;

        if (Mouse.current == null) return;

        // 左クリック開始
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            TryStartDrag();
        }

        // ドラッグ中
        if (isDragging)
        {
            UpdateDrag();

            // 左クリックを離した
            if (Mouse.current.leftButton.wasReleasedThisFrame)
            {
                Launch();
            }
        }
    }

    private void FixedUpdate()
    {
        if (!hasLanded) return;
        Vector2 velocity = rb.linearVelocity;
        // X方向の速度を徐々に0へ近づける
        velocity.x = Mathf.MoveTowards(velocity.x,
                                        0f,
                                        _groundStopSpeed * Time.fixedDeltaTime);

        // 速度を反映
        rb.linearVelocity = velocity;
    }

    void TryStartDrag()
    {
        Vector2 mousePosition =
            Mouse.current.position.ReadValue();

        Ray ray = mainCamera.ScreenPointToRay(mousePosition);

        RaycastHit2D hit = Physics2D.GetRayIntersection(ray);

        if (hit.collider == null) return;

        if (hit.collider.gameObject != gameObject) return;

        isDragging = true;

        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
        rb.linearVelocity = Vector2.zero;

        float objectAngle = GetObjectAngle();
        float mouseAngle = GetMouseAngle();

        angleOffset = Mathf.DeltaAngle(
            mouseAngle,
            objectAngle
        );

        previousAngle = objectAngle;
        angularVelocity = 0f;
    }

    void UpdateDrag()
    {
        float currentAngle = GetMouseAngle() + angleOffset;

        float deltaAngle = Mathf.DeltaAngle(
            previousAngle,
            currentAngle
        );

        if (Time.deltaTime > 0f)
        {
            angularVelocity =
                deltaAngle * Mathf.Deg2Rad / Time.deltaTime;
        }

        angularVelocity = Mathf.Clamp(
            angularVelocity,
            -maxAngularSpeed,
            maxAngularSpeed
        );

        previousAngle = currentAngle;

        float rad = currentAngle * Mathf.Deg2Rad;

        Vector2 newPosition =
            (Vector2)centerObject.position +
            new Vector2(
                Mathf.Cos(rad),
                Mathf.Sin(rad)
            ) * radius;

        rb.position = newPosition;

        // 共通の終了判定を開始
        GetComponent<FlightResultController>().BeginFlight();
    }

    void Launch()
    {
        isDragging = false;
        hasLaunched = true;

        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = originalGravityScale;

        float rad = previousAngle * Mathf.Deg2Rad;

        Vector2 tangentDirection = new Vector2(
            -Mathf.Sin(rad),
            Mathf.Cos(rad)
        );

        Vector2 launchVelocity =
            tangentDirection *
            angularVelocity *
            radius *
            launchPower;

        rb.linearVelocity = launchVelocity;

        if (connector != null)
        {
            connector.HideLine();
        }

    }

    float GetObjectAngle()
    {
        Vector2 direction =
            rb.position - (Vector2)centerObject.position;

        return Mathf.Atan2(
            direction.y,
            direction.x
        ) * Mathf.Rad2Deg;
    }

    float GetMouseAngle()
    {
        Vector2 mousePosition =
            Mouse.current.position.ReadValue();

        float cameraDistance =
            centerObject.position.z -
            mainCamera.transform.position.z;

        Vector3 screenPosition = new Vector3(
            mousePosition.x,
            mousePosition.y,
            cameraDistance
        );

        Vector3 worldPosition =
            mainCamera.ScreenToWorldPoint(screenPosition);

        Vector2 direction =
            (Vector2)worldPosition -
            (Vector2)centerObject.position;

        return Mathf.Atan2(
            direction.y,
            direction.x
        ) * Mathf.Rad2Deg;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (hasLanded) return;

        if (collision.gameObject.CompareTag("Ground"))
        {
            foreach (ContactPoint2D contact in collision.contacts)
            {
                if (contact.normal.y > .5f)
                {
                    hasLanded = true;
                }
            }
        }
    }
}
