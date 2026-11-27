using UnityEngine;
using System;

[RequireComponent(typeof(BoxCollider))]
public class PinballDetector : MonoBehaviour
{
    [SerializeField] private string targetTag = "Ball";
    [SerializeField] private bool disableAfterDetect = true;

    public event Action ActionOnDetect;
    public bool IsActive { get; private set; }

    private void Reset()
    {
        GetComponent<BoxCollider>().isTrigger = true;
    }

    public void SwitchDetector(bool active)
    {
        IsActive = active;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!IsActive)
            return;

        if (!string.IsNullOrEmpty(targetTag) && !other.CompareTag(targetTag))
            return;

        if (disableAfterDetect)
            IsActive = false;

        ActionOnDetect?.Invoke();
    }
}
