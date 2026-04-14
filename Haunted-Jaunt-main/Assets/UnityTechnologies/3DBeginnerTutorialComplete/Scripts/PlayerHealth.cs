using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public Slider healthSlider;
    public Image fillImage;
    public float maxHealth = 100f;
    public float currentHealth;
    public float damagePerSecond = 20f;
    public Color healthyColor = Color.green;
    public Color damagedColor = Color.red;
    public float healthTransitionDuration = 0.5f;
    public ParticleSystem sweatEffect;

    private float m_DisplayedHealth;
    private float m_TransitionTimer;
    private bool m_IsTransitioning;
    private bool m_IsTakingDamage;

    void Start()
    {
        currentHealth = maxHealth;
        m_DisplayedHealth = maxHealth;
        UpdateHealthBarImmediate();
    }

    void Update()
    {
        if (m_IsTakingDamage && currentHealth > 0)
        {
            // Decrease health over time
            currentHealth -= damagePerSecond * Time.deltaTime;
            currentHealth = Mathf.Max(0, currentHealth);

            // Start smooth transition to new health value
            StartHealthTransition(currentHealth);
        }

        // Handle smooth health bar transitions
        if (m_IsTransitioning)
        {
            m_TransitionTimer += Time.deltaTime;
            float t = Mathf.Clamp01(m_TransitionTimer / healthTransitionDuration);

            // Linear interpolation for smooth health bar fill
            m_DisplayedHealth = Mathf.Lerp(m_DisplayedHealth, currentHealth, t);
            healthSlider.value = m_DisplayedHealth / maxHealth;

            // Update color based on current displayed health
            UpdateHealthColor();

            if (t >= 1f)
            {
                m_IsTransitioning = false;
            }
        }
        // Sweat effect triggers when health is below 50%
        if (sweatEffect != null)
        {
            if (currentHealth / maxHealth < 0.5f)
            {
                if (!sweatEffect.isPlaying)
                    sweatEffect.Play();
            }
            else
            {
                if (sweatEffect.isPlaying)
                    sweatEffect.Stop();
            }
        }
    }

    /// Starts taking damage when player is caught
    public void StartTakingDamage()
    {
        m_IsTakingDamage = true;
    }

    /// Stops taking damage when player escapes
    public void StopTakingDamage()
    {
        m_IsTakingDamage = false;
    }

    /// Instantly restores full health
    public void RestoreFullHealth()
    {
        currentHealth = maxHealth;
        UpdateHealthBarImmediate();
    }

    /// Checks if player is at zero health
    public bool IsDead()
    {
        return currentHealth <= 0;
    }

    /// Starts a smooth transition to a target health value
    private void StartHealthTransition(float targetHealth)
    {
        m_DisplayedHealth = healthSlider.value * maxHealth; // Convert from 0-1 to actual health
        m_TransitionTimer = 0f;
        m_IsTransitioning = true;
    }

    /// Instantly updates the health bar (no smooth transition)
    private void UpdateHealthBarImmediate()
    {
        healthSlider.value = currentHealth / maxHealth;
        UpdateHealthColor();
    }

    /// Updates the health bar color based on current health percentage
    private void UpdateHealthColor()
    {
        float healthRatio = m_DisplayedHealth / maxHealth;
        fillImage.color = Color.Lerp(damagedColor, healthyColor, healthRatio);
    }
}
