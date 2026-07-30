// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.ResetInteractionObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using RootMotion.FinalIK;
using System.Collections;
using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

public class ResetInteractionObject : MonoBehaviour
{
  public float resetDelay = 1f;
  private Vector3 defaultPosition;
  private Quaternion defaultRotation;
  private Transform defaultParent;
  private Rigidbody r;

  private void Start()
  {
    this.defaultPosition = this.transform.position;
    this.defaultRotation = this.transform.rotation;
    this.defaultParent = this.transform.parent;
    this.r = this.GetComponent<Rigidbody>();
  }

  private void OnPickUp(Transform t)
  {
    this.StopAllCoroutines();
    this.StartCoroutine(this.ResetObject(Time.time + this.resetDelay));
  }

  private IEnumerator ResetObject(float resetTime)
  {
    ResetInteractionObject interactionObject = this;
    while ((double) Time.time < (double) resetTime)
      yield return (object) null;
    Poser component = interactionObject.transform.parent.GetComponent<Poser>();
    if ((Object) component != (Object) null)
    {
      component.poseRoot = (Transform) null;
      component.weight = 0.0f;
    }
    interactionObject.transform.parent = interactionObject.defaultParent;
    interactionObject.transform.position = interactionObject.defaultPosition;
    interactionObject.transform.rotation = interactionObject.defaultRotation;
    if ((Object) interactionObject.r != (Object) null)
      interactionObject.r.isKinematic = false;
  }
}
