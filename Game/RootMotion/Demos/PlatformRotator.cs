// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.PlatformRotator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

public class PlatformRotator : MonoBehaviour
{
  public float maxAngle = 70f;
  public float switchRotationTime = 0.5f;
  public float random = 0.5f;
  public float rotationSpeed = 50f;
  public Vector3 movePosition;
  public float moveSpeed = 5f;
  public int characterLayer;
  private Quaternion defaultRotation;
  private Quaternion targetRotation;
  private Vector3 targetPosition;
  private Vector3 velocity;
  private Rigidbody r;

  private void Start()
  {
    this.defaultRotation = this.transform.rotation;
    this.targetPosition = this.transform.position + this.movePosition;
    this.r = this.GetComponent<Rigidbody>();
    this.StartCoroutine(this.SwitchRotation());
  }

  private void FixedUpdate()
  {
    this.r.MovePosition(Vector3.SmoothDamp(this.r.position, this.targetPosition, ref this.velocity, 1f, this.moveSpeed));
    if ((double) Vector3.Distance(this.GetComponent<Rigidbody>().position, this.targetPosition) < 0.10000000149011612)
    {
      this.movePosition = -this.movePosition;
      this.targetPosition += this.movePosition;
    }
    this.r.MoveRotation(Quaternion.RotateTowards(this.r.rotation, this.targetRotation, this.rotationSpeed * Time.deltaTime));
  }

  private IEnumerator SwitchRotation()
  {
    while (true)
    {
      this.targetRotation = Quaternion.AngleAxis(Random.Range(-this.maxAngle, this.maxAngle), Random.onUnitSphere) * this.defaultRotation;
      yield return (object) new WaitForSeconds(this.switchRotationTime + Random.value * this.random);
    }
  }

  private void OnCollisionEnter(Collision collision)
  {
    if (collision.gameObject.layer != this.characterLayer)
      return;
    CharacterThirdPerson component = collision.gameObject.GetComponent<CharacterThirdPerson>();
    if ((Object) component == (Object) null || !component.smoothPhysics)
      return;
    component.smoothPhysics = false;
  }

  private void OnCollisionExit(Collision collision)
  {
    if (collision.gameObject.layer != this.characterLayer)
      return;
    CharacterThirdPerson component = collision.gameObject.GetComponent<CharacterThirdPerson>();
    if ((Object) component == (Object) null)
      return;
    component.smoothPhysics = true;
  }
}
