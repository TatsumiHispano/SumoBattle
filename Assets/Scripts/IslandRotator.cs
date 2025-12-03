using UnityEngine;

public class IslandRotator : MonoBehaviour
{

    [Header("Ángulo máximo de inclinación")]
    public float tiltAngle = 5f;

    [Header("Duración del movimiento (más alto = más lento)")]
    public float tiltDuration = 2f;    // tiempo que tarda en inclinarse
    public float returnDuration = 2f;  // tiempo que tarda en volver

    [Header("Tiempo antes del siguiente movimiento")]
    public float interval = 3f;

    [Header("Tiempo que permanece inclinada antes de volver")]
    public float holdTime = 1f;

    private bool tilting = false;

    private void Start()
    {
        InvokeRepeating("StartTilt", interval, interval);
    }

    void StartTilt()
    {
        if (!tilting)
            StartCoroutine(TiltCoroutine());
    }

    System.Collections.IEnumerator TiltCoroutine()
    {
        tilting = true;

        // Inclinarse lentamente
        float elapsed = 0f;
        while (elapsed < tiltDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / tiltDuration;
            float angle = Mathf.Lerp(0, tiltAngle, t);
            transform.localRotation = Quaternion.Euler(angle, 0, 0);
            yield return null;
        }

        // Mantener la inclinación un tiempo
        yield return new WaitForSeconds(holdTime);

        // Volver a la posición inicial lentamente
        elapsed = 0f;
        while (elapsed < returnDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / returnDuration;
            float angle = Mathf.Lerp(tiltAngle, 0, t);
            transform.localRotation = Quaternion.Euler(angle, 0, 0);
            yield return null;
        }
        
        tilting = false;
    }
}
