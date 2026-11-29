using UnityEngine;

public class SnowManager : MonoBehaviour
{
    [Header("Snow amount")]
    [SerializeField] private float emissionRate = 40f;
    [SerializeField] private int maxParticles = 500;

    [Header("Snowflake lifetime")]
    [SerializeField] private float minLifetime = 5f;
    [SerializeField] private float maxLifetime = 8f;

    [Header("Snowflake size")]
    [SerializeField] private float minSize = 0.05f;
    [SerializeField] private float maxSize = 0.15f;

    [Header("Falling movement")]
    [SerializeField] private float minFallSpeed = 1f;
    [SerializeField] private float maxFallSpeed = 2.5f;
    [SerializeField] private float horizontalWind = 0.3f;

    [Header("Spawn area")]
    [SerializeField] private float spawnWidth = 18f;
    [SerializeField] private float spawnHeight = 1f;

    private ParticleSystem snowParticle;

    private void Awake()
    {
        snowParticle = GetComponent<ParticleSystem>();
        ConfigureSnow();
    }

    private void ConfigureSnow()
    {
        // Main
        ParticleSystem.MainModule main = snowParticle.main;

        main.loop = true;
        main.playOnAwake = true;
        main.maxParticles = maxParticles;

        main.startLifetime = new ParticleSystem.MinMaxCurve(
            minLifetime,
            maxLifetime
        );

        main.startSize = new ParticleSystem.MinMaxCurve(
            minSize,
            maxSize
        );

        // Không cho hạt bay theo hướng mặc định của Particle System.
        main.startSpeed = 0f;

        // Tuyết tiếp tục tồn tại trong không gian thế giới
        // khi GameObject hoặc Camera di chuyển.
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        main.startColor = Color.white;

        // Emission
        ParticleSystem.EmissionModule emission = snowParticle.emission;
        emission.enabled = true;
        emission.rateOverTime = emissionRate;

        // Shape
        ParticleSystem.ShapeModule shape = snowParticle.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(spawnWidth, spawnHeight, 0.1f);

        // Velocity over Lifetime
        ParticleSystem.VelocityOverLifetimeModule velocity =
            snowParticle.velocityOverLifetime;

        velocity.enabled = true;
        velocity.space = ParticleSystemSimulationSpace.World;

        // Gió ngang
        velocity.x = new ParticleSystem.MinMaxCurve(
            -horizontalWind,
            horizontalWind
        );

        // Giá trị âm làm tuyết rơi xuống
        velocity.y = new ParticleSystem.MinMaxCurve(
            -maxFallSpeed,
            -minFallSpeed
        );

        velocity.z = 0f;

        // Rotation over Lifetime
        ParticleSystem.RotationOverLifetimeModule rotation =
            snowParticle.rotationOverLifetime;

        rotation.enabled = true;
        rotation.z = new ParticleSystem.MinMaxCurve(-1f, 1f);

        // Noise giúp tuyết lắc nhẹ
        ParticleSystem.NoiseModule noise = snowParticle.noise;
        noise.enabled = true;
        noise.strength = 0.25f;
        noise.frequency = 0.3f;
        noise.scrollSpeed = 0.2f;
        noise.damping = true;

        snowParticle.Clear();
        snowParticle.Play();
    }
}
