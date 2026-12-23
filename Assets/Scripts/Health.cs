using System;
using UnityEngine;

// Hem oyuncu hem boss icin ortak can sistemi.
public class Health : MonoBehaviour
{
    public int maxHealth = 100;
    public int current;

    public event Action<int, int> OnChanged;   // (current, max)
    public event Action OnHurt;
    public event Action OnDied;

    public bool IsDead => current <= 0;

    void Awake() { current = maxHealth; }

    public void TakeDamage(int amount)
    {
        if (IsDead) return;
        current = Mathf.Max(0, current - amount);
        OnChanged?.Invoke(current, maxHealth);
        if (current == 0) OnDied?.Invoke();
        else OnHurt?.Invoke();
    }
}
