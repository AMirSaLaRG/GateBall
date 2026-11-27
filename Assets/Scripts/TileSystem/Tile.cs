using DG.Tweening;
using UnityEngine;

public class Tile : MonoBehaviour
{
    [Header("Movement & Scale")]
    [SerializeField] private float yOffsetOnActive = 0.01f;
    [SerializeField] private float activateDuration = 0.1f;
    [SerializeField] private float deactivateDuration = 0.3f;
    [SerializeField] private float scaleMultiplier = 0.2f;
    [SerializeField] private LayerMask whatIsBall;

    [Header("Subtle Shake")]
    [SerializeField] private bool shakeOnActivate = true;
    [SerializeField] private Vector3 shakeRotationStrength = new Vector3(1.5f, 0f, 1.5f);
    [SerializeField] private int shakeVibrato = 12;

    [Header("Color Shift")]
    [SerializeField] private bool changeColorOnActivate = true;
    [SerializeField] private Color activeColor = Color.yellow;
    [SerializeField] private string colorPropertyName = "_BaseColor";

    private Vector3 startingPos;
    private Vector3 startingRot;
    private Vector3 startingScale;
    private Color startingColor;
    private Material runtimeMaterial;
    private bool hasColorProperty;
    private bool isActive;

    public bool IsActive => isActive;

    public void Configure(float activeYOffset, float upDuration, float downDuration, LayerMask ballLayer)
    {
        yOffsetOnActive = activeYOffset;
        activateDuration = upDuration;
        deactivateDuration = downDuration;
        whatIsBall = ballLayer;
    }

    private void Awake()
    {
        Renderer rend = GetComponentInChildren<Renderer>();
        if (rend != null)
        {
            runtimeMaterial = rend.material;
            if (runtimeMaterial.HasProperty(colorPropertyName))
            {
                hasColorProperty = true;
                startingColor = runtimeMaterial.GetColor(colorPropertyName);
            }
            else if (runtimeMaterial.HasProperty("_Color"))
            {
                colorPropertyName = "_Color";
                hasColorProperty = true;
                startingColor = runtimeMaterial.GetColor("_Color");
            }
        }
    }

    private void Start()
    {
        startingPos = transform.position;
        startingRot = transform.eulerAngles;
        startingScale = transform.localScale;
    }

    public void Activate()
    {
        if (isActive) return;

        isActive = true;
        KillAllTweens();

        transform.DOMoveY(startingPos.y + yOffsetOnActive, activateDuration)
            .SetEase(Ease.OutQuad);

        transform.DOScale(startingScale * (1f + scaleMultiplier), activateDuration)
            .SetEase(Ease.OutQuad);

        if (shakeOnActivate)
        {
            transform.eulerAngles = startingRot;
            transform.DOShakeRotation(activateDuration, shakeRotationStrength, shakeVibrato, 90f, false)
                .SetEase(Ease.OutQuad);
        }

        if (changeColorOnActivate && hasColorProperty && runtimeMaterial != null)
        {
            runtimeMaterial.DOColor(activeColor, colorPropertyName, activateDuration)
                .SetEase(Ease.OutQuad);
        }
    }

    public void Deactivate()
    {
        if (!isActive) return;

        isActive = false;
        KillAllTweens();

        transform.DOMoveY(startingPos.y, deactivateDuration)
            .SetEase(Ease.InQuad);

        transform.DOScale(startingScale, deactivateDuration)
            .SetEase(Ease.InQuad);

        transform.DORotate(startingRot, deactivateDuration)
            .SetEase(Ease.InQuad);

        if (changeColorOnActivate && hasColorProperty && runtimeMaterial != null)
        {
            runtimeMaterial.DOColor(startingColor, colorPropertyName, deactivateDuration)
                .SetEase(Ease.InQuad);
        }
    }

    private void KillAllTweens()
    {
        transform.DOKill();
        if (runtimeMaterial != null)
        {
            runtimeMaterial.DOKill();
        }
    }

    public void Configure(
    float activeYOffset,
    float upDuration,
    float downDuration,
    float scaleMult,
    LayerMask ballLayer,
    bool doShake,
    Vector3 shakeStrength,
    int vibrato,
    bool doColorChange,
    Color targetActiveColor,
    string shaderColorProperty)
    {
        yOffsetOnActive = activeYOffset;
        activateDuration = upDuration;
        deactivateDuration = downDuration;
        scaleMultiplier = scaleMult;
        whatIsBall = ballLayer;
        shakeOnActivate = doShake;
        shakeRotationStrength = shakeStrength;
        shakeVibrato = vibrato;
        changeColorOnActivate = doColorChange;
        activeColor = targetActiveColor;
        colorPropertyName = shaderColorProperty;
    }

    private void OnDestroy()
    {
        KillAllTweens();
        if (runtimeMaterial != null)
        {
            Destroy(runtimeMaterial);
        }
    }
}
