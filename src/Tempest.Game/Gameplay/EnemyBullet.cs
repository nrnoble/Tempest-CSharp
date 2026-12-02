namespace Tempest.Game.Gameplay;

/// <summary>
/// Shared enemy projectile. Travels up its lane at its configured speed (3 depth units per step
/// by default); a player shot below it destroys it (25 points). Tanker, Spiker, and Flipper shots
/// use this same type and movement path. Bullets are not enemies for level accounting and are
/// discarded on death/reset.
/// </summary>
public sealed class EnemyBullet : Enemy
{
    public const float DefaultMovementSpeed = 3f;

    private readonly float movementSpeed;

    public EnemyBullet(
        int edgeIndex, float height,
        float movementSpeed = DefaultMovementSpeed)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(movementSpeed);
        EdgeIndex = edgeIndex;
        Height = height;
        this.movementSpeed = movementSpeed;
    }

    public float MovementSpeed => movementSpeed;
    public float Rotation { get; private set; }
    public bool IsExpired => Height > Levels.Level.Depth;

    public void Advance()
    {
        Height += movementSpeed;
        Rotation = (Rotation + 15) % 360;
    }

    public bool IsHitBy(Shot shot) => shot.EdgeIndex == EdgeIndex && shot.Height < Height;

    public bool HitsPlayer(Player player) =>
        player.EdgeIndex == EdgeIndex && Levels.Level.Depth - Height < 8;

    public override void Update() { }
}
