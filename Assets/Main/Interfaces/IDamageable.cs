using UnityEngine;

public interface IDamageable
{
    public int DamageActor(int damage, Thinker source, Thinker inflictor);
}
