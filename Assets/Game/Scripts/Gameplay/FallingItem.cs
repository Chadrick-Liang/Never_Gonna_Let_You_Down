using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D), typeof(SpriteRenderer))]
public sealed class FallingItem : MonoBehaviour
{
    [SerializeField] private FallingItemDefinition definition; //scriptable object of properties for falling item

    private Rigidbody2D body;
    private Collider2D itemCollider;
    private Animator animator;
    private bool impactHandled;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        itemCollider = GetComponent<Collider2D>();
        animator = GetComponent<Animator>();
        GetComponent<SpriteRenderer>().color = definition.placeholderColor;
    }

    private void OnEnable()
    {
        if (body == null) body = GetComponent<Rigidbody2D>();
        impactHandled = false;
        body.linearVelocity = Vector2.down * definition.fallSpeed;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (impactHandled) return;

        if (other.TryGetComponent<TrampolineCollector>(out _))
        {
            definition.RequestCollectSound();
            definition.Apply();
            Destroy(gameObject);
        }
        else if (other.TryGetComponent<ShatterZone>(out _))
        {
            HandleGroundImpact();
        }
        else if (other.TryGetComponent<MissZone>(out _))
        {
            Destroy(gameObject);
        }
    }

    private void HandleGroundImpact()
    {
        impactHandled = true;

        if (definition.shatterController == null || animator == null)
        {
            RequestImpactSound();
            Destroy(gameObject);
            return;
        }

        body.linearVelocity = Vector2.zero;
        body.angularVelocity = 0f;
        body.simulated = false;
        itemCollider.enabled = false;
        animator.SetTrigger("Shatter");
        Destroy(gameObject, definition.shatterDuration);
    }

    public void RequestImpactSound() => definition.RequestImpactSound();
}
