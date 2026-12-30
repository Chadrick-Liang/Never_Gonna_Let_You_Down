using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public sealed class VipController : MonoBehaviour
{
    [SerializeField] private IntGameEvent damageRequested;

    private Rigidbody2D body;
    private Vector2 startingPosition;
    private bool activeRound;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        startingPosition = body.position;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        //check if vip has fallen into miss zone, empty class attached to collider at bottom of screen
        if (!activeRound || !other.TryGetComponent<MissZone>(out _)) return;

        ResetVip();
        damageRequested.Raise(1);
    }

    public void BeginRound()
    {
        activeRound = true;
        body.simulated = true; //physics simulation begins
        ResetVip();
    }

    public void EndRound()
    {
        activeRound = false;
        body.linearVelocity = Vector2.zero;
        body.simulated = false;
    }

    public void ResetVip()
    {
        transform.position = startingPosition;
        body.linearVelocity = new Vector2(0f, -1f);
        body.angularVelocity = 0f;
    }
}
