using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerCarController : MonoBehaviour
{
[Header("Wheels Collider")]
public WheelCollider frontLeftWheelCollider;
public WheelCollider frontRightWheelCollider;
public WheelCollider backLeftWheelCollider;
public WheelCollider backRightWheelCollider;
[Header("Wheel Transform (Meshes)")]
public Transform frontLeftWheelTransform;
public Transform frontRightWheelTransform;
public Transform backLeftWheelTransform;
public Transform backRightWheelTransform;
[Header("Car Engine")]
public float accelerationForce = 300f;
public float brakingForce = 3000f;
private float currentAcceleration = 0f;
private float currentBrakeForce = 0f;
[Header("Car Steering")]
public float steeringAngle = 35f;
private float currentSteerAngle = 0f;
private void FixedUpdate() 
{
HandleMotor();
HandleSteering();
UpdateWheels();
}
private void HandleMotor()
{
float verticalInput = 0f;
if (Keyboard.current != null)
{
if (Keyboard.current.wKey.isPressed)
verticalInput = 1f;
else if (Keyboard.current.sKey.isPressed)
verticalInput = -1f;
}
currentAcceleration = accelerationForce * verticalInput;

backLeftWheelCollider.motorTorque = currentAcceleration;
backRightWheelCollider.motorTorque = currentAcceleration;

if (Keyboard.current != null &&
Keyboard.current.spaceKey.isPressed)
currentBrakeForce = brakingForce;
else
currentBrakeForce = 0f;
ApplyBraking();
}
private void ApplyBraking()
{
frontLeftWheelCollider.brakeTorque = currentBrakeForce;
frontRightWheelCollider.brakeTorque = currentBrakeForce;
backLeftWheelCollider.brakeTorque = currentBrakeForce;
backRightWheelCollider.brakeTorque = currentBrakeForce;
}
private void HandleSteering()
{
float horizontalInput = 0f;
if (Keyboard.current != null)
{
if (Keyboard.current.aKey.isPressed)
horizontalInput = -1f;
else if (Keyboard.current.dKey.isPressed)
horizontalInput = 1f;
}
currentSteerAngle = steeringAngle * horizontalInput;

frontLeftWheelCollider.steerAngle = currentSteerAngle;
frontRightWheelCollider.steerAngle = currentSteerAngle;
}
private void UpdateWheels()
{
UpdateSingleWheel(frontLeftWheelCollider,
frontLeftWheelTransform);
UpdateSingleWheel(frontRightWheelCollider,
frontRightWheelTransform);
UpdateSingleWheel(backLeftWheelCollider, backLeftWheelTransform);
UpdateSingleWheel(backRightWheelCollider,
backRightWheelTransform);
}
private void UpdateSingleWheel(WheelCollider wheelCollider, Transform
wheelTransform)
{
Vector3 pos;
Quaternion rot;
wheelCollider.GetWorldPose(out pos, out rot);
wheelTransform.position = pos;
wheelTransform.rotation = rot;
}
}