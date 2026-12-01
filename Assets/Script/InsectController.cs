using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class InsectController : MonoBehaviour
{
    [Header("Flight")]
    [SerializeField, Min(0.1f)] private float flySpeed = 4f;
    [SerializeField, Min(0.1f)] private float riseHeight = 2f;
    [SerializeField, Min(0.1f)] private float loopRadius = 0.8f;

    [Header("Vertical Oscillation")]
    [SerializeField, Min(0f)] private float waveHeight = 1.8f;
    [SerializeField, Min(0.1f)] private float wavePeriod = 1.1f;

    [Header("Lifetime")]
    [Min(0f)] public float lifeTime = 3.5f;
    public GameObject dieEffect;

    private Rigidbody2D body;
    private Vector2 startPosition;
    private float loopDuration;
    private float riseDuration;
    private float elapsedTime;
    private float flightPhase;
    private float waveRate;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        startPosition = body.position;
        riseDuration = riseHeight / flySpeed;

        // Một nửa số côn trùng bay vòng trước khi bay lên.
        bool startsWithLoop = Random.Range(0, 2) == 0;
        loopDuration = startsWithLoop
            ? 2f * Mathf.PI * loopRadius / flySpeed
            : 0f;

        flightPhase = Random.Range(0f, 2f * Mathf.PI);
        waveRate = Random.Range(0.85f, 1.15f);

        StartCoroutine(Die());
    }

    private void FixedUpdate()
    {
        elapsedTime += Time.fixedDeltaTime;
        body.MovePosition(GetFlightPosition());
    }

    private Vector2 GetFlightPosition()
    {
        if (elapsedTime < loopDuration)
        {
            float angle = elapsedTime * flySpeed / loopRadius;
            float loopX = Mathf.Sin(angle) * loopRadius;
            float loopY = (1f - Mathf.Cos(angle)) * loopRadius;

            return startPosition + new Vector2(loopX, loopY);
        }

        float timeAfterLoop = elapsedTime - loopDuration;

        if (timeAfterLoop < riseDuration)
        {
            float riseDistance = flySpeed * timeAfterLoop;
            return startPosition + Vector2.up * riseDistance;
        }

        float rightTime = timeAfterLoop - riseDuration;
        Vector2 riseEnd = startPosition + Vector2.up * riseHeight;

        float offsetX = flySpeed * rightTime;

        float phase = 2f * Mathf.PI * rightTime * waveRate / wavePeriod;
        float mainWave = Mathf.Sin(phase + flightPhase);
        float secondaryWave = Mathf.Sin(phase * 1.7f - flightPhase);

        // Tăng biên độ dần để vị trí không bị nhảy khi bắt đầu bay phải.
        float waveBlend = Mathf.SmoothStep(0f, 1f, rightTime / 0.25f);
        float offsetY = (0.7f * mainWave + 0.3f * secondaryWave)
            * waveHeight * waveBlend;

        return riseEnd + new Vector2(offsetX, offsetY);
    }

    private IEnumerator Die()
    {
        yield return new WaitForSeconds(lifeTime);

        if (dieEffect != null)
        {
            Instantiate(dieEffect, transform.position, Quaternion.identity);
        }

        Destroy(gameObject, 0.1f);
    }
}