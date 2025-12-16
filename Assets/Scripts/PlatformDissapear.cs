using UnityEngine;
using System.Collections;

public class PlatformDisappear : MonoBehaviour
{
    public float delayBeforeAction = 1.0f;
    public bool shouldFall = true;

    private Collider platformCollider;
    private Rigidbody platformRb;
    private bool isTouched = false;

    void Awake()
    {
        platformCollider = GetComponent<Collider>();

        if (shouldFall && platformCollider != null)
        {
            platformRb = gameObject.AddComponent<Rigidbody>();
            platformRb.isKinematic = true;
        }
    }

    public void StartDisappearing()
    {
        
        if (gameObject.CompareTag("StartPlatform"))
        {
            return;
        }

        if (!isTouched)
        {
            isTouched = true;
            StartCoroutine(DisappearSequence());
        }
    }

    private IEnumerator DisappearSequence()
    {
        yield return new WaitForSeconds(delayBeforeAction);

        if (platformCollider != null)
        {
            platformCollider.enabled = false;
        }

        if (shouldFall && platformRb != null)
        {
            platformRb.isKinematic = false;
        }
        else
        {
            Renderer renderer = GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.enabled = false;
            }
        }

        yield return new WaitForSeconds(5f);

        gameObject.SetActive(false);
    }
}