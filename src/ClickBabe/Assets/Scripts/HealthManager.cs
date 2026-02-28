using UnityEngine;
using UnityEngine.UI;

public class HealthManager : MonoBehaviour
{
    [Header("Health Bar")]
    [SerializeField] private Slider healthBar;
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private int currentHealth;

    [Header("Quarter Fills")]
    [SerializeField] private Image[] quarterFills;
    [SerializeField] private bool isVertical = false;
    [SerializeField] private bool reverseDirection = false;

    [Header("Health Regeneration")]
    [SerializeField] private bool enableRegen = false;
    [SerializeField] private float regenDelay = 2f;
    [SerializeField] private int regenAmount = 1;
    [SerializeField] private float regenInterval = 0.5f;

    [Header("Health Drain (Optional)")]
    [SerializeField] private bool enableDrain = false;
    [SerializeField] private float drainDelay = 1f;
    [SerializeField] private int drainAmount = 1;
    [SerializeField] private float drainInterval = 1f;

    private float timeSinceLastDamage = 0f;
    private float regenTimer = 0f;
    private bool isRegenerating = false;

    private float timeSinceLastHeal = 0f;
    private float drainTimer = 0f;
    private bool isDraining = false;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public bool IsAlive => currentHealth > 0;
    public bool IsFullHealth => currentHealth >= maxHealth;

    public event System.Action OnDeath;
    public event System.Action OnDamageTaken;
    public event System.Action OnHealthRestored;

    private void Start()
    {
        currentHealth = maxHealth;
        
        healthBar.minValue = 0;
        healthBar.maxValue = maxHealth;
        healthBar.value = currentHealth;

        InitializeQuarterFills();
    }

    private void Update()
    {
        if (enableRegen && !IsFullHealth)
        {
            HandleHealthRegeneration();
        }

        if (enableDrain && IsAlive)
        {
            HandleHealthDrain();
        }
    }

    public void TakeDamage(int amount)
    {
        if (!IsAlive)
            return;

        currentHealth -= amount;

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            OnDeath?.Invoke();
            Debug.Log("Health depleted!");
        }

        UpdateHealthBar();
        OnDamageTaken?.Invoke();

        // Reset regeneration timer
        timeSinceLastDamage = 0f;
        isRegenerating = false;
        regenTimer = 0f;
    }

    public void Heal(int amount)
    {
        if (!IsAlive)
            return;

        currentHealth += amount;

        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }

        UpdateHealthBar();
        OnHealthRestored?.Invoke();

        // Reset drain timer
        timeSinceLastHeal = 0f;
        isDraining = false;
        drainTimer = 0f;
    }

    public void SetMaxHealth(int newMaxHealth)
    {
        maxHealth = newMaxHealth;
        healthBar.maxValue = maxHealth;

        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }

        UpdateHealthBar();
    }

    public void IncreaseMaxHealth(int amount)
    {
        SetMaxHealth(maxHealth + amount);
    }

    public void RestoreToFull()
    {
        currentHealth = maxHealth;
        UpdateHealthBar();
        OnHealthRestored?.Invoke();
    }

    public void SetHealthPercentage(float percentage)
    {
        currentHealth = Mathf.RoundToInt(maxHealth * Mathf.Clamp01(percentage));
        UpdateHealthBar();
    }

    public float GetHealthPercentage()
    {
        return (float)currentHealth / maxHealth;
    }

    private void InitializeQuarterFills()
    {
        if (quarterFills == null || quarterFills.Length == 0)
            return;

        foreach (var fill in quarterFills)
        {
            if (fill != null)
            {
                fill.fillAmount = 1f; // Start full for health
                fill.type = Image.Type.Filled;

                if (isVertical)
                {
                    fill.fillMethod = Image.FillMethod.Vertical;
                    fill.fillOrigin = reverseDirection ? (int)Image.OriginVertical.Top : (int)Image.OriginVertical.Bottom;
                }
                else
                {
                    fill.fillMethod = Image.FillMethod.Horizontal;
                    fill.fillOrigin = reverseDirection ? (int)Image.OriginHorizontal.Right : (int)Image.OriginHorizontal.Left;
                }
            }
        }
    }

    private void UpdateHealthBar()
    {
        healthBar.value = currentHealth;
        UpdateQuarterFills();
    }

    private void UpdateQuarterFills()
    {
        if (quarterFills == null || quarterFills.Length == 0)
            return;

        float quarterSize = maxHealth / 4f;

        for (int i = 0; i < quarterFills.Length; i++)
        {
            if (quarterFills[i] != null)
            {
                float quarterStartValue = i * quarterSize;
                float quarterEndValue = (i + 1) * quarterSize;

                if (currentHealth <= quarterStartValue)
                {
                    // This quarter is empty
                    quarterFills[i].fillAmount = 0f;
                }
                else if (currentHealth >= quarterEndValue)
                {
                    // This quarter is full
                    quarterFills[i].fillAmount = 1f;
                }
                else
                {
                    // This quarter is partially filled
                    float healthInQuarter = currentHealth - quarterStartValue;
                    quarterFills[i].fillAmount = healthInQuarter / quarterSize;
                }
            }
        }
    }

    private void HandleHealthRegeneration()
    {
        timeSinceLastDamage += Time.deltaTime;

        if (timeSinceLastDamage >= regenDelay)
        {
            if (!isRegenerating)
            {
                isRegenerating = true;
                regenTimer = 0f;
            }

            regenTimer += Time.deltaTime;
            if (regenTimer >= regenInterval)
            {
                regenTimer = 0f;

                if (currentHealth < maxHealth)
                {
                    currentHealth += regenAmount;
                    if (currentHealth > maxHealth)
                    {
                        currentHealth = maxHealth;
                    }
                    UpdateHealthBar();
                }
            }
        }
    }

    private void HandleHealthDrain()
    {
        timeSinceLastHeal += Time.deltaTime;

        if (timeSinceLastHeal >= drainDelay)
        {
            if (!isDraining)
            {
                isDraining = true;
                drainTimer = 0f;
            }

            drainTimer += Time.deltaTime;
            if (drainTimer >= drainInterval)
            {
                drainTimer = 0f;

                if (currentHealth > 0)
                {
                    currentHealth -= drainAmount;
                    if (currentHealth < 0)
                    {
                        currentHealth = 0;
                        OnDeath?.Invoke();
                    }
                    UpdateHealthBar();
                }
            }
        }
    }
}
