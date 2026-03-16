using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class CarController : MonoBehaviour
{
    [SerializeField] private WheelCollider wheelFR, wheelFL, wheelBR, wheelBL;
    [SerializeField] private float parMotor;
    [SerializeField] private float maxRot;
    [SerializeField] Transform rotFR, rotFL, rotBR, rotBL;
    [SerializeField] float brakeForce;
    [SerializeField] private MeshRenderer meshRenderer;

    private PlayerInput playerInput;
    private float aceleration;
    private float steer;
    private float brake;
    private float reverse;

    public Rigidbody rb;
    public float maxSpeed;

    void Start()
    {
        playerInput = GetComponent<PlayerInput>();
        meshRenderer = GetComponent<MeshRenderer>();
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        aceleration = playerInput.actions["Acelerate"].ReadValue<float>();
        steer = playerInput.actions["Steer"].ReadValue<float>();
        brake = playerInput.actions["Brake"].ReadValue<float>();

        reverse = Keyboard.current.sKey.isPressed ? 1f : 0f;
    }

    private void FixedUpdate()
    {
        float speedAlongForward = Vector3.Dot(rb.linearVelocity, transform.forward);
        bool withinSpeedLimit = Mathf.Abs(speedAlongForward) < maxSpeed;

        // motorInput positivo = adelante, negativo = atras
        float motorInput = aceleration - reverse;

        // Aceleracion y Marcha atras

        if (withinSpeedLimit
            || (motorInput > 0f && speedAlongForward < 0f)
            || (motorInput < 0f && speedAlongForward > 0f))
        {
            wheelBL.motorTorque = parMotor * motorInput;
            wheelBR.motorTorque = parMotor * motorInput;
        }
        else
        {
            wheelBL.motorTorque = 0f;
            wheelBR.motorTorque = 0f;
        }

        // Rotacion
        wheelFR.steerAngle = maxRot * steer;
        wheelFL.steerAngle = maxRot * steer;

        Vector3 wheelPos;
        Quaternion wheelRot;

        wheelBR.GetWorldPose(out wheelPos, out wheelRot);
        rotBR.transform.rotation = wheelRot;

        wheelBL.GetWorldPose(out wheelPos, out wheelRot);
        rotBL.transform.rotation = wheelRot;

        wheelFR.GetWorldPose(out wheelPos, out wheelRot);
        rotFR.transform.rotation = wheelRot;

        wheelFL.GetWorldPose(out wheelPos, out wheelRot);
        rotFL.transform.rotation = wheelRot;

        // Frenado
    
        if (reverse > 0f)
        {
            wheelBL.brakeTorque = 0f;
            wheelBR.brakeTorque = 0f;
            wheelFL.brakeTorque = 0f;
            wheelFR.brakeTorque = 0f;
        }
        else
        {
            wheelBL.brakeTorque = brakeForce * brake;
            wheelBR.brakeTorque = brakeForce * brake;
            wheelFL.brakeTorque = brakeForce * brake;
            wheelFR.brakeTorque = brakeForce * brake;
        }
    }
}