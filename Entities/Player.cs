using Raylib_cs;
using System.Numerics;
using VoxelWorld.World;

namespace VoxelWorld.Entities;

public sealed class Player
{
    private const float EyeHeight = 1.4f;
    private const float MouseSensitivity = 0.0035f;

    private float yaw;
    private float pitch = 0.55f;

    private Vector3 velocity;

    public Vector3 Position { get; private set; }

    public float Yaw => yaw;

    public float MoveBlend { get; private set; }

    public bool IsRunning { get; private set; }

    public bool IsGrounded { get; private set; }

    public Player(Vector3 startPosition)
    {
        Position = startPosition;
    }

    public void Update(
        float dt,
        WorldManager world,
        Vector2 mouseDelta
    )
    {
        yaw -= mouseDelta.X * MouseSensitivity;

        pitch = Math.Clamp(
            pitch - mouseDelta.Y * MouseSensitivity,
            0.20f,
            0.85f
        );

        Vector3 forward = new(
            MathF.Sin(yaw),
            0f,
            MathF.Cos(yaw)
        );

        Vector3 right = new(
            forward.Z,
            0f,
            -forward.X
        );

        Vector3 move = Vector3.Zero;

        if (Raylib.IsKeyDown(KeyboardKey.W))
            move += forward;

        if (Raylib.IsKeyDown(KeyboardKey.S))
            move -= forward;

        if (Raylib.IsKeyDown(KeyboardKey.D))
            move += right;

        if (Raylib.IsKeyDown(KeyboardKey.A))
            move -= right;

        IsRunning = Raylib.IsKeyDown(KeyboardKey.LeftShift);

        float topSpeed = IsRunning ? 8.5f : 5f;

        if (move.LengthSquared() > 0.0001f)
        {
            move = Vector3.Normalize(move);

            velocity.X = move.X * topSpeed;
            velocity.Z = move.Z * topSpeed;

            MoveBlend = 1f;
        }
        else
        {
            velocity.X *= 0.85f;
            velocity.Z *= 0.85f;

            MoveBlend *= 0.90f;
        }

        if (IsGrounded &&
            Raylib.IsKeyPressed(KeyboardKey.Space))
        {
            velocity.Y = 8.5f;
        }

        velocity.Y -= 24f * dt;

        Position += velocity * dt;

        float ground =
            world.GetGroundHeight(
                Position.X,
                Position.Z
            );

        if (Position.Y <= ground)
        {
            Position = new Vector3(
                Position.X,
                ground,
                Position.Z
            );

            velocity.Y = 0f;

            IsGrounded = true;
        }
        else
        {
            IsGrounded = false;
        }
    }

    public Camera3D BuildCamera()
    {
        Vector3 focus =
            Position + new Vector3(0f, EyeHeight, 0f);

        Vector3 offset = new(
            -MathF.Sin(yaw) * 6f,
            4f,
            -MathF.Cos(yaw) * 6f
        );

        return new Camera3D(
            focus + offset,
            focus,
            Vector3.UnitY,
            60f,
            CameraProjection.Perspective
        );
    }
}
