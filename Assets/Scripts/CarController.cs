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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerInput = GetComponent<PlayerInput>();
    }

    // Update is called once per frame
    void Update()
    {
        aceleration = playerInput.actions["Acelerate"].ReadValue<float>();
        steer = playerInput.actions["Steer"].ReadValue<float>();
        brake = playerInput.actions["Brake"].ReadValue<float>();
        if(brake > 0)
        {
            
        }
    }

    private void FixedUpdate()
    {
        //Aceleración
        wheelBL.motorTorque = parMotor * aceleration;
        wheelBR.motorTorque = parMotor * aceleration;

        //Rotacion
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
        rotFL .transform.rotation = wheelRot;

        //Frenado
        wheelBL.brakeTorque = brakeForce * brake;
        wheelBR.brakeTorque = brakeForce * brake;
        wheelFL.brakeTorque = brakeForce * brake;
        wheelFR.brakeTorque = brakeForce * brake;
    }
}
