using System;
using System.Collections.Generic;
using UnityEngine;

public class Actor: Thinker, IDamageable
{
    private int _health;
    protected AudioSource Source;
    [SerializeField] protected AudioClip DeathSound;
    [SerializeField] protected AudioClip HurtSound;
    public int Health
    {
        get => _health;
        private set => _health = Mathf.Max(value, 0);
    }

    protected int MaxHealth = 100;

    public event Action<int> OnHealthChanged;

    private readonly List<MonoBehaviour> inventory = new List<MonoBehaviour>();
    protected virtual void Awake() 
    {
        Source = GetComponent<AudioSource>();
        Health = MaxHealth;
    }

    public int GetMaxHealth()
    {
        return MaxHealth;
    }

    public int GetHealth()
    {
        return Health;
    }

    public bool GiveBody(int num, int max = 0)
    {
        num = Mathf.Clamp(num, -65535, 65535);

        if (max == 0)
            max = MaxHealth;

        if (num > 0)
        {
            if (Health >= max)
                return false;

            Health += num;
            if (num < 1) num = 1;

            if (Health > max)
            {
                Health = max;
            }

            OnHealthChanged?.Invoke(Health);
            return true;
        }

        else if (num < 0)
        {
            num *= max * -num / 100;
            if (Health < num)
            {
                Health = num;
                OnHealthChanged?.Invoke(Health);
                return true;
            }
        }
        
        return false;
    }

    public virtual void KillActor(Thinker inflictor, Thinker source)
    {

    }

    public virtual int DamageActor(int damage, Thinker source, Thinker inflictor)
    {
        if (Health > 0)
            ActorAudio.Instance.PlaySound(Source, HurtSound);
        Health -= damage;
        if (Health <= 0)
        {
            Health = 0;
            KillActor(inflictor, source);
        }

        OnHealthChanged?.Invoke(Health);
        return damage;
    }

    public MainInventory FindInventory()
    {
        return GetComponent<MainInventory>();
    }
}
