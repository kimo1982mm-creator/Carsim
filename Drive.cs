using UnityEngine;
public class Drive : MonoBehaviour {
 public float gas, brake, steer; public bool handbrake; public float speed;
 float heading; CharacterController controller;
 void Start(){controller=GetComponent<CharacterController>();}
 void Update(){
  float target=gas*22f-brake*9f;
  if(handbrake) target=0;
  speed=Mathf.MoveTowards(speed,target,Time.deltaTime*(handbrake?20f:8f));
  heading=steer*65f*Time.deltaTime*Mathf.Clamp01(Mathf.Abs(speed)/5f)*Mathf.Sign(speed);
  transform.Rotate(0,heading,0);
  controller.SimpleMove(transform.forward*speed);
 }
}
