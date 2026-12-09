using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetFX : MonoBehaviour
{
    public GameObject burstPrefab;
    public Animator animator;
    public AudioClip fallClip;
    public float fallDelay = 0.8f;
    public float flashTime = 0.3f;

    readonly List<Material> materials = new List<Material>();

    void Awake()
    {
        if (!animator) animator = GetComponentInChildren<Animator>();
        foreach (var r in GetComponentsInChildren<Renderer>()) materials.AddRange(r.materials);
    }

    void OnKilled(bool stealth)
    {
        if (burstPrefab) Instantiate(burstPrefab, transform.position + Vector3.up, Quaternion.identity);
        animator.SetTrigger(stealth ? "DieStealth" : Random.value < 0.5f ? "DieForward" : "DieRight");
        StartCoroutine(Flash());
        Invoke(nameof(PlayFall), fallDelay);
    }

    IEnumerator Flash()
    {
        for (float t = 0f; t < 1f; t += Time.deltaTime / flashTime)
        {
            SetFlash(1f - t);
            yield return null;
        }
        SetFlash(0f);
    }

    void SetFlash(float amount)
    {
        foreach (var m in materials) m.SetFloat("_FlashAmount", amount);
    }

    void PlayFall()
    {
        if (fallClip) AudioSource.PlayClipAtPoint(fallClip, Camera.main.transform.position, Random.Range(0.6f, 0.9f));
    }
}