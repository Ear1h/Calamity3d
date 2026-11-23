using UnityEngine;

public class SpikeShooter : TriggerCore
{
    [field: SerializeField] public Vector3 Angles { get; set; }
    [HideInInspector] public Vector3 MoveDirection;
    [SerializeField] public float ShootRate = 1.0f;

    [SerializeField] private ProjectileMain ProjectilePrefab;

    private float ShootTimer;

    protected override void Awake()
    {
        base.Awake();

        Vector3 angles = Angles;
        Vector3 direction = Vector3.zero;

        VectorMathExtended.SetMoveDir(ref angles, ref direction);

        MoveDirection = direction;
    }

    protected void Update()
    {
        if (!TriggerEnabled)
            return;
        ShootTimer += Time.deltaTime;

        if (ShootTimer >= ShootRate)
        {
            ShootTimer = 0f;
            LaunchSpike(transform.position, MoveDirection);
        }
    }

    private void LaunchSpike(Vector3 origin, Vector3 movedir)
    {
        ProjectileMain missile = Instantiate(
            ProjectilePrefab,
            origin,
            Quaternion.LookRotation(movedir) * Quaternion.Euler(90f, 0f, 0f)
        );

        missile.Owner = this;

        missile.Launch(movedir);
    }
}