using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public sealed class TrampolineController : MonoBehaviour
{
    [SerializeField] private InputActionAsset inputActions;
    [SerializeField] private GameBalanceConfig balance; //scriptable object for game balance values
    [SerializeField] private SpriteRenderer carrierRenderer;
    [SerializeField] private Animator bodyguardAnimator;
    [SerializeField] private GameObject drunkBubblesVisual;

    private Rigidbody2D body;
    private InputAction moveAction;
    private float moveInput; //horizontal input value from player, -1 left, 0 stay, 1 right
    private bool acceptsInput; //can trampoline accept movement input from player
    private Vector2 startingPosition;
    private Color normalCarrierColor;
    private float movementSpeedMultiplier = 1f;
    private Coroutine champagneSlowRoutine;
    private Coroutine damageFlashRoutine;

    public bool IsChampagneSlowed => movementSpeedMultiplier < 1f;
    public float MovementSpeedMultiplier => movementSpeedMultiplier;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        startingPosition = body.position;
        moveAction = inputActions.FindActionMap("Player", true).FindAction("Move", true); //get handle to move action
        if (carrierRenderer != null) normalCarrierColor = carrierRenderer.color;
        if (drunkBubblesVisual != null) drunkBubblesVisual.SetActive(false);
    }

    //function to get movement input value
    private void ReadMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>().x;
    }

    private void OnEnable()
    {
        moveAction.performed += ReadMove; //suscribe ReadMove to .performed event
        moveAction.canceled += ReadMove;
        moveAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.performed -= ReadMove;
        moveAction.canceled -= ReadMove;
        moveAction.Disable();
    }

    private void FixedUpdate()
    {
        float input = acceptsInput ? moveInput : 0f;
        if (bodyguardAnimator != null) bodyguardAnimator.SetFloat("Speed", Mathf.Abs(input));
        float nextX = Mathf.Clamp(body.position.x + input * balance.moveSpeed * movementSpeedMultiplier * Time.fixedDeltaTime,
            balance.minimumX, balance.maximumX); //input provides direction, clamp to keep within screen boundary
        body.MovePosition(new Vector2(nextX, startingPosition.y));
    }

    public void BeginRound()
    {
        ClearDamageFlash();
        ClearChampagneEffect();
        acceptsInput = true;
        moveInput = 0f;
        if (bodyguardAnimator != null) bodyguardAnimator.SetFloat("Speed", 0f);
        body.position = startingPosition;
    }

    public void EndRound()
    {
        acceptsInput = false;
        moveInput = 0f;
        if (bodyguardAnimator != null) bodyguardAnimator.SetFloat("Speed", 0f);
        ClearChampagneEffect();
    }

    public void ApplyChampagneSlowdown()
    {
        if (!acceptsInput) return;
        if (champagneSlowRoutine != null) StopCoroutine(champagneSlowRoutine);
        champagneSlowRoutine = StartCoroutine(ChampagneSlowdown());
    }

    private IEnumerator ChampagneSlowdown()
    {
        movementSpeedMultiplier = balance.champagneMoveSpeedMultiplier;
        if (carrierRenderer != null && damageFlashRoutine == null) carrierRenderer.color = balance.champagneTint;
        if (drunkBubblesVisual != null) drunkBubblesVisual.SetActive(true);

        yield return new WaitForSeconds(balance.champagneSlowDuration);

        movementSpeedMultiplier = 1f;
        if (carrierRenderer != null && damageFlashRoutine == null) carrierRenderer.color = normalCarrierColor;
        if (drunkBubblesVisual != null) drunkBubblesVisual.SetActive(false);
        champagneSlowRoutine = null;
    }

    public void FlashDamage()
    {
        if (carrierRenderer == null) return;
        if (damageFlashRoutine != null) StopCoroutine(damageFlashRoutine);
        damageFlashRoutine = StartCoroutine(DamageFlash());
    }

    private IEnumerator DamageFlash()
    {
        carrierRenderer.color = balance.damageFlashColor;
        yield return new WaitForSecondsRealtime(balance.damageFlashDuration);
        damageFlashRoutine = null;
        carrierRenderer.color = IsChampagneSlowed ? balance.champagneTint : normalCarrierColor;
    }

    private void ClearChampagneEffect()
    {
        if (champagneSlowRoutine != null)
        {
            StopCoroutine(champagneSlowRoutine);
            champagneSlowRoutine = null;
        }

        movementSpeedMultiplier = 1f;
        if (carrierRenderer != null && damageFlashRoutine == null) carrierRenderer.color = normalCarrierColor;
        if (drunkBubblesVisual != null) drunkBubblesVisual.SetActive(false);
    }

    private void ClearDamageFlash()
    {
        if (damageFlashRoutine != null)
        {
            StopCoroutine(damageFlashRoutine);
            damageFlashRoutine = null;
        }

        if (carrierRenderer != null)
            carrierRenderer.color = IsChampagneSlowed ? balance.champagneTint : normalCarrierColor;
    }
}
