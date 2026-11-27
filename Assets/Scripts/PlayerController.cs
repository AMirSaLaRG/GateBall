using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private PinBallInputActions inputActions;

    public Transform ballResetPOs;
    public GameObject ball;

    [Header("TestBtns")]
    [SerializeField] private TouchHoldButton leftFlipperBtn;
    [SerializeField] private TouchHoldButton rightFlipperBtn;
    [SerializeField] private TouchHoldButton ResetBtn;
    [SerializeField] private TouchHoldButton pullBtn;

    [Header("Plunger Setup")]
    [SerializeField] private PinballPlunger plunger;
    [SerializeField] private ShooterLaneGate shooterLaneGate;

    [Header ("Flipper Setup")]
    [SerializeField] private HingeJoint leftFlipperJoint;
    [SerializeField] private HingeJoint rightFlipperJoint;
    [SerializeField] private float flipperStrenght = 1800f;
    private float flipperStrength = 1f;

    private void Awake()
    {
        inputActions = new PinBallInputActions();
    }
    void Start()
    {
        ResetBall();
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void ResetBall()
    {
        Debug.Log("Reseting");

        ball.transform.position = ballResetPOs.transform.position;
        shooterLaneGate.OpenGate();
    }

    private void RightPress(bool isPressed)
    {
        Debug.Log("right Pressed");

        JointMotor motor = rightFlipperJoint.motor;

        motor.targetVelocity = isPressed ? flipperStrenght : -flipperStrenght;
        motor.force = flipperStrength   ;


        rightFlipperJoint.motor = motor;
        rightFlipperJoint.useMotor = isPressed;
    }

    private void LeftPress(bool isPressed)
    {
        Debug.Log("Left Pressed");

        JointMotor motor = leftFlipperJoint.motor;

        motor.targetVelocity = isPressed ? flipperStrenght : -flipperStrenght;
        motor.force = flipperStrength;


        leftFlipperJoint.motor = motor;
        leftFlipperJoint.useMotor = isPressed;
    }

    private void OnEnable()
    {
        inputActions.GamePlay.Enable();

        inputActions.GamePlay.Test.performed += ctx => ResetBall();

        inputActions.GamePlay.LeftFlipper.performed += ctx => LeftPress(true);
        inputActions.GamePlay.LeftFlipper.canceled += ctx => LeftPress(false);

        inputActions.GamePlay.RightFlipper.performed += ctx => RightPress(true);
        inputActions.GamePlay.RightFlipper.canceled += ctx => RightPress(false);

        inputActions.GamePlay.Plunger.performed += ctx => plunger.Charging(true);
        inputActions.GamePlay.Plunger.canceled += ctx => plunger.Charging(false);

        leftFlipperBtn.OnPress += () => LeftPress(true);
        leftFlipperBtn.OnRelease += () => LeftPress(false);
        rightFlipperBtn.OnPress += () => RightPress(true);
        rightFlipperBtn.OnRelease += () => RightPress(false);
        ResetBtn.OnPress += () => ResetBall();
        pullBtn.OnPress += () => plunger.Charging(true);
        pullBtn.OnRelease += () => plunger.Charging(false);
    }

    void OnDisable()
    {
        inputActions.GamePlay.Disable();


    }
}
