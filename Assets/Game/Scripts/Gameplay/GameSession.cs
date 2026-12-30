using UnityEngine;

public sealed class GameSession : MonoBehaviour
{
    [Header("Configuration")]
    [SerializeField] private GameBalanceConfig balance;
    [SerializeField] private GamePhaseDefinition playingPhase;
    [SerializeField] private GamePhaseDefinition victoryPhase;
    [SerializeField] private GamePhaseDefinition defeatPhase;

    [Header("Shared variables")]
    [SerializeField] private IntVariable score;
    [SerializeField] private IntVariable hearts;

    [Header("Output event channels")]
    [SerializeField] private IntGameEvent scoreChanged;
    [SerializeField] private IntGameEvent heartsChanged;
    [SerializeField] private FloatGameEvent timeChanged;
    [SerializeField] private GamePhaseEvent phaseChanged;
    [SerializeField] private VoidGameEvent roundStarted;
    [SerializeField] private VoidGameEvent roundEnded;
    [SerializeField] private VoidGameEvent champagneEffectRequested;
    [SerializeField] private VoidGameEvent playerDamaged;

    private GamePhaseDefinition currentPhase;
    private GamePhaseDefinition previousPhase;
    private RoundOutcome currentOutcome;
    private float remainingTime;

    public GamePhaseDefinition CurrentPhase => currentPhase;
    public GamePhaseDefinition PreviousPhase => previousPhase;
    public RoundOutcome CurrentOutcome => currentOutcome;

    private void Start() => ResetRound();

    private void Update()
    {
        if (currentPhase != playingPhase) return;

        remainingTime = Mathf.Max(0f, remainingTime - Time.deltaTime);
        timeChanged.Raise(remainingTime); //listener is on HUD component to update

        if (remainingTime <= 0f)
        {
            bool reachedTarget = score.Value >= balance.targetScore;
            currentOutcome = reachedTarget ? RoundOutcome.Success : RoundOutcome.InsufficientAssets;
            TransitionTo(reachedTarget ? victoryPhase : defeatPhase);
        }
    }

    public void AddScore(int amount)
    {
        if (currentPhase != playingPhase) return;
        score.ApplyChange(amount);
        scoreChanged.Raise(score.Value); //listener on HUD component
    }

    public void TakeEmployerFallDamage(int amount)
    {
        ApplyDamage(amount, RoundOutcome.EmployerInjured, false);
    }

    public void TakeBrickDamage(int amount)
    {
        ApplyDamage(amount, RoundOutcome.BodyguardInjured, true);
    }

    private void ApplyDamage(int amount, RoundOutcome lethalOutcome, bool notifyPlayerDamaged)
    {
        if (currentPhase != playingPhase) return;
        hearts.SetValue(Mathf.Max(0, hearts.Value - amount));
        heartsChanged.Raise(hearts.Value); //listener on HUD component

        if (hearts.Value == 0)
        {
            currentOutcome = lethalOutcome;
            TransitionTo(defeatPhase);
        }

        if (notifyPlayerDamaged) playerDamaged.Raise();
    }

    public void CollectChampagne(int scoreAmount)
    {
        if (currentPhase != playingPhase) return;
        AddScore(scoreAmount);
        champagneEffectRequested.Raise();
    }

    public void ResetRound()
    {
        Time.timeScale = 1f; //how fast time passes, 1 normal, 0 paused, 2 double
        score.SetValue(0);
        hearts.SetValue(balance.startingHearts);
        remainingTime = balance.roundDuration;
        currentOutcome = RoundOutcome.None;

        scoreChanged.Raise(score.Value); //listener is on HUD component
        heartsChanged.Raise(hearts.Value); //listener is on HUD component
        timeChanged.Raise(remainingTime); //listener is on HUD component
        TransitionTo(playingPhase);
        roundStarted.Raise(); //listener on VIP component
    }

    private void TransitionTo(GamePhaseDefinition nextPhase)
    {
        if (currentPhase == nextPhase) return;
        previousPhase = currentPhase;
        currentPhase = nextPhase;
        phaseChanged.Raise(currentPhase); //listener on HUD component

        if (currentPhase.isFinal)
        {
            roundEnded.Raise(); //listner on VIP component.
            if (currentPhase.pauseTime) Time.timeScale = 0f;
        }
    }
}
