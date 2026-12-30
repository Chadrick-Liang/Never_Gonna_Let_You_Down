using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public sealed class TrampolineBounce : MonoBehaviour
{
    [SerializeField] private GameBalanceConfig balance;
    [SerializeField] private Animator trampolineAnimator;
    [SerializeField] private VoidGameEvent bounceSoundRequested;

    private BoxCollider2D bounceCollider;

    private void Awake()
    {
        bounceCollider = GetComponent<BoxCollider2D>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.TryGetComponent<VipController>(out _)) return; //not vip, ignore

        Rigidbody2D vipBody = collision.rigidbody;
        if (vipBody == null) return;

        float contactX = collision.GetContact(0).point.x; //coordinates to vip collision point on trampoline
        float normalizedX = Mathf.Clamp((contactX - bounceCollider.bounds.center.x) /
            bounceCollider.bounds.extents.x, -1f, 1f); //noramalize to -1 left edge, 0 center, 1 right edge of trampoline

        float horizontalSpeed = Mathf.Abs(normalizedX) <= balance.centerBounceZone
            ? 0f
            : Mathf.Sign(normalizedX) * balance.sidewaysBounceSpeed; //set horizontal speed component to 0 if center, left/right otherwise

        vipBody.linearVelocity = new Vector2(horizontalSpeed, balance.upwardBounceSpeed);
        if (trampolineAnimator != null) trampolineAnimator.SetTrigger("Bounce");
        bounceSoundRequested.Raise();
    }
}
