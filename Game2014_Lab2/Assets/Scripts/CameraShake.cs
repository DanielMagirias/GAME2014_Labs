
using System.Collections;
using UnityEngine;
using Unity.Cinemachine;

public class CameraShake : MonoBehaviour
{
    [SerializeField] private CinemachineBasicMultiChannelPerlin noise;
    [SerializeField] private float shakeAmplitude = 2f;
    [SerializeField] private float shakeDuration = 0.3f;

    private Coroutine shakeCoroutine;

    public void ShakeCamera()
    {
        if (shakeCoroutine != null)
        {
            StopCoroutine(shakeCoroutine);
        }
            
        shakeCoroutine = StartCoroutine(Shake());
    }

    private IEnumerator Shake()
    {
        float elapsedTime = 0f;

        noise.AmplitudeGain = shakeAmplitude;

        while (elapsedTime < shakeDuration)
        {
            elapsedTime += Time.deltaTime;

            noise.AmplitudeGain = Mathf.Lerp(shakeAmplitude, 0f, elapsedTime / shakeDuration);

            yield return null;
        }

        noise.AmplitudeGain = 0f;
        shakeCoroutine = null;
    }
}
