using Unity.Mathematics;
using UnityEngine;

public class KartIA : MonoBehaviour
{
    [SerializeField] PathCars path;
    [SerializeField] WheelCollider wheelFL, wheelFR, wheelBL, wheelBR;
    [SerializeField] Transform transFL, transFR, transBL, transBR;
    [SerializeField] float parMotor;
    [SerializeField] float brakeForce;
    [SerializeField] float steerAngle;
    [SerializeField] float distanceToNode;


    private MeshRenderer mesh;
    [SerializeField] private int currentNode;
    private BrakeZone brakeZone;
    private Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mesh = GetComponent<MeshRenderer>();
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        wheelBL.motorTorque = parMotor;
        wheelBR.motorTorque = parMotor;
        CheckSteerAngle();



        Vector3 wheelPos;
        Quaternion wheelRot;
        wheelBR.GetWorldPose(out wheelPos, out wheelRot);
        transBR.rotation = wheelRot;
        wheelBL.GetWorldPose(out wheelPos, out wheelRot);
        transBL.rotation = wheelRot;
        wheelFL.GetWorldPose(out wheelPos, out wheelRot);
        transFL.rotation = wheelRot;
        wheelFR.GetWorldPose(out wheelPos, out wheelRot);
        transFR.rotation = wheelRot;
    }

    void CheckSteerAngle()
    {
        if (currentNode + 1 >= path.nodes.Count)
        {
            currentNode = -1;
        }

        Vector3 direccion = path.nodes[currentNode + 1].position - transform.position;
        float distance = direccion.magnitude;
        Debug.Log("Bujarrada " + distance);
        if (distance < distanceToNode)
        {
            currentNode += 1;
            if (currentNode >= path.nodes.Count)
            {
                currentNode = 0;
            }

        }

        Quaternion rot = Quaternion.FromToRotation(transform.forward * -1, direccion.normalized);

        wheelFL.steerAngle = rot.eulerAngles.y;
        wheelFR.steerAngle = rot.eulerAngles.y;
    }

    private void OnTriggerEnter(Collider other)
    {

    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "BrakeZone")
        {
            brakeZone = other.GetComponent<BrakeZone>();
            if (brakeZone.maxSpeed < rb.linearVelocity.magnitude * 3.6f)
            {
                wheelFL.brakeTorque = brakeForce;
                wheelFR.brakeTorque = brakeForce;
                wheelBL.brakeTorque = brakeForce;
                wheelBR.brakeTorque = brakeForce;

            }
            else
            {
                if (other.gameObject.tag == "BrakeZone")
                {
                    wheelFL.brakeTorque = 0;
                    wheelFR.brakeTorque = 0;
                    wheelBL.brakeTorque = 0;
                    wheelBR.brakeTorque = 0;


                }
            }
        }

    }

    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "BrakeZone")
        {
            wheelFL.brakeTorque = 0;
            wheelFR.brakeTorque = 0;
            wheelBL.brakeTorque = 0;
            wheelBR.brakeTorque = 0;


        }
    }
}