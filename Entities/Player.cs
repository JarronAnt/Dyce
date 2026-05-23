using Raylib_cs;
using System.Numerics;
using VoxelWorld.World;

namespace VoxelWorld.Entities;

public sealed class Player
{
    private const float MouseSensitivity = 0.003f;
    private const float MinPitch = 0.15f;
    private const float MaxPitch = 0.85f;

    private float cameraYaw;
    private float cameraPitch = 0.55f;
    private float facingYaw;

    private Vector3 velocity;

    public Vector3 Position { get; private set; }

    public float FacingYaw => facingYaw;
    public float CameraYaw => cameraYaw;
    public float CameraPitch => cameraPitch;

    public float MoveBlend { get; private set; }
    public bool IsRunning { get; private set; }
    public bool IsGrounded { get; private set; }
    public bool IsMoving { get; private set; }

    public Player(Vector3 startPosition)
    {
        Position = startPosition;
        facingYaw = 0f;
    }

    public void Update(float dt, WorldManager world, Vector2 mouseDelta)
    {
        cameraYaw -= mouseDelta.X * MouseSensitivity;
        cameraPitch = Math.Clamp(cameraPitch - mouseDelta.Y * MouseSensitivity, MinPitch, MaxPitch);

        Vector3 cameraForward = new(MathF.Sin(cameraYaw), 0f, MathF.Cos(cameraYaw));
        Vector3 cameraRight = new(cameraForward.Z, 0f, -cameraForward.X);

        Vector3 moveInput = Vector3.Zero;

        if (Raylib.IsKeyDown(KeyboardKey.W)) moveInput += cameraForward;
        if (Raylib.IsKeyDown(KeyboardKey.S)) moveInput -= cameraForward;
        if (Raylib.IsKeyDown(KeyboardKey.D)) moveInput += cameraRight;
        if (Raylib.IsKeyDown(KeyboardKey.A)) moveInput -= cameraRight;

        IsRunning = Raylib.IsKeyDown(KeyboardKey.LeftShift);

        float maxSpeed = IsRunning ? 9f : 5f;

        Vector3 horizontalVelocity = new(velocity.X, 0f, velocity.Z);

        if (moveInput.LengthSquared() > 0.0001f)
        {
            moveInput = Vector3.Normalize(moveInput);

            Vector3 desiredVelocity = moveInput * maxSpeed;
            horizontalVelocity = Vector3.Lerp(
                horizontalVelocity,
                desiredVelocity,
                1f - MathF.Exp(-14f * dt)
            );

            IsMoving = true;
            MoveBlend = Math.Clamp(MoveBlend + dt * 8f, 0f, 1f);

            float desiredFacing = MathF.Atan2(cameraForward.X, cameraForward.Z);
            facingYaw = ApproachAngle(facingYaw, desiredFacing, dt * 12f);
        }
        else
        {
            horizontalVelocity = Vector3.Lerp(
                horizontalVelocity,
                Vector3.Zero,
                1f - MathF.Exp(-10f * dt)
            );

            IsMoving = false;
            MoveBlend = Math.Clamp(MoveBlend - dt * 8f, 0f, 1f);

            facingYaw = ApproachAngle(facingYaw, cameraYaw, dt * 8f);
        }

        velocity.X = horizontalVelocity.X;
        velocity.Z = horizontalVelocity.Z;

        if (IsGrounded && Raylib.IsKeyPressed(KeyboardKey.Space))
        {
            velocity.Y = 8.5f;
            IsGrounded = false;
        }

        velocity.Y -= 24f * dt;
        Position += velocity * dt;

        float ground = world.GetSmoothedGroundHeight(Position.X, Position.Z);

        if (Position.Y <= ground)
        {
            Position = new Vector3(Position.X, ground, Position.Z);
            velocity.Y = 0f;
            IsGrounded = true;
        }
        else
        {
            IsGrounded = false;
        }
    }

    public Camera3D BuildCamera(WorldManager world)
    {
        Vector3 target = Position + new Vector3(0f, 1.8f, 0f);

        float distance = 6.5f;

       Vector3 offset = new Vector3(-MathF.Sin(cameraYaw) * MathF.Cos(cameraPitch),MathF.Sin(cameraPitch),-MathF.Cos(cameraYaw) * MathF.Cos(cameraPitch));

offset *= distance; 
        Vector3 desiredCameraPos = target + offset;

        Vector3 cameraPos = ResolveCameraCollision(target, desiredCameraPos, world);

        return new Camera3D(
            cameraPos,
            target,
            Vector3.UnitY,
            60f,
            CameraProjection.Perspective
        );
    }

    private static Vector3 ResolveCameraCollision(Vector3 target, Vector3 desired, WorldManager world)
    {
        const int steps = 24;
        const float cameraClearance = 1.35f;
        Vector3 lastSafe = desired;

        for (int i = 1; i <= steps; i++)
        {
            float t = i / (float)steps;
            Vector3 p = Vector3.Lerp(target, desired, t);

            float terrain = world.GetSmoothedGroundHeight(p.X, p.Z) + cameraClearance;

            if (p.Y < terrain)
                return lastSafe;

            lastSafe = p;
        }

        return desired;
    }

    private static float ApproachAngle(float current, float target, float maxStep)
    {
        float delta = WrapAngle(target - current);
        delta = Math.Clamp(delta, -maxStep, maxStep);
        return current + delta;
    }

    private static float WrapAngle(float angle)
    {
        while (angle > MathF.PI) angle -= MathF.Tau;
        while (angle < -MathF.PI) angle += MathF.Tau;
        return angle;
    }
}
