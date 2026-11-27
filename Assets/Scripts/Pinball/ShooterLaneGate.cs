using DG.Tweening;
using UnityEngine;

public class ShooterLaneGate : MonoBehaviour
{
    [SerializeField] private PinballDetector detector;
    [SerializeField] private bool isOpen;
    private Vector3 openScale;
    private Vector3 closeScale;


    public bool isGateOpen { private set; get; } = false;

    

    private void Awake()
    {
        closeScale = transform.localScale;
        openScale = Vector3.zero;
    }

    private void Start()
    {
        detector.ActionOnDetect += CloseGate;


        if (isOpen)
        {
            isGateOpen = true;
            OpenGate();

        } else
        {
            isGateOpen = false;
            CloseGate();
        }


    }

    public void CloseGate()
    {
        isGateOpen = false;
        detector.SwitchDetector(false);
        transform.DOKill();
        transform.DOScale(closeScale, 0.25f);
    }

    public void OpenGate()
    {
        isGateOpen = true;
        detector.SwitchDetector(true);
        transform.DOKill();
        transform.DOScale(openScale, 0.25f);
    }

    private void OnDisable()
    {
        detector.ActionOnDetect -= CloseGate;
    }

    private void OnDestroy()
    {
        detector.ActionOnDetect -= CloseGate;
    }
}


