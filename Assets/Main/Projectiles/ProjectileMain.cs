using UnityEngine;
public class ProjectileMain: Actor
{
    [SerializeField] protected int Damage;
    [SerializeField] protected float Speed;

    protected Vector3 MoveDirection;

    [SerializeField] protected AudioClip HitSound;
    [SerializeField] protected AudioClip HitActorSound;
    [SerializeField] protected AudioClip LaunchSound;

    public void Launch(Vector3 direction)
    {
        ActorAudio.Instance.PlaySound(Source, LaunchSound);
        MoveDirection = direction.normalized;
        
        Rigidbody rb = GetComponent<Rigidbody>();

        if (rb != null)
            rb.linearVelocity = MoveDirection * Speed;
    }

    protected void OnCollisionEnter(Collision collision)
    {
        Thinker toucher = collision.gameObject.GetComponentInParent<Thinker>();
        Actor actor = collision.gameObject.GetComponentInParent<Actor>();

        if (toucher == Owner)
        {
            return;
        }

        if (actor != null)
        {
            ActorAudio.Instance.PlaySound(Source, HitActorSound);
            actor.DamageActor(Damage, Owner, null);
            Destroy(gameObject);
            return;
        }

        ActorAudio.Instance.PlaySound(Source, HitSound);
        Destroy(gameObject);
    }
}
