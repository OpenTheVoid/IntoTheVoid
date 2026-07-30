// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.PickUp2Handed
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using RootMotion.FinalIK;
using System;
using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

public abstract class PickUp2Handed : MonoBehaviour
{
  public int GUIspace;
  public InteractionSystem interactionSystem;
  public InteractionObject obj;
  public Transform pivot;
  public Transform holdPoint;
  public float pickUpTime = 0.3f;
  private float holdWeight;
  private float holdWeightVel;
  private Vector3 pickUpPosition;
  private Quaternion pickUpRotation;

  private void OnGUI()
  {
    GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
    GUILayout.Space((float) this.GUIspace);
    if (!this.holding)
    {
      if (GUILayout.Button("Pick Up " + this.obj.name, Array.Empty<GUILayoutOption>()))
      {
        this.interactionSystem.StartInteraction(FullBodyBipedEffector.LeftHand, this.obj, false);
        this.interactionSystem.StartInteraction(FullBodyBipedEffector.RightHand, this.obj, false);
      }
    }
    else if (GUILayout.Button("Drop " + this.obj.name, Array.Empty<GUILayoutOption>()))
      this.interactionSystem.ResumeAll();
    GUILayout.EndHorizontal();
  }

  protected abstract void RotatePivot();

  private void Start()
  {
    this.interactionSystem.OnInteractionStart += new InteractionSystem.InteractionDelegate(this.OnStart);
    this.interactionSystem.OnInteractionPause += new InteractionSystem.InteractionDelegate(this.OnPause);
    this.interactionSystem.OnInteractionResume += new InteractionSystem.InteractionDelegate(this.OnDrop);
  }

  private void OnPause(FullBodyBipedEffector effectorType, InteractionObject interactionObject)
  {
    if (effectorType != FullBodyBipedEffector.LeftHand || (UnityEngine.Object) interactionObject != (UnityEngine.Object) this.obj)
      return;
    this.obj.transform.parent = this.interactionSystem.transform;
    Rigidbody component = this.obj.GetComponent<Rigidbody>();
    if ((UnityEngine.Object) component != (UnityEngine.Object) null)
      component.isKinematic = true;
    this.pickUpPosition = this.obj.transform.position;
    this.pickUpRotation = this.obj.transform.rotation;
    this.holdWeight = 0.0f;
    this.holdWeightVel = 0.0f;
  }

  private void OnStart(FullBodyBipedEffector effectorType, InteractionObject interactionObject)
  {
    if (effectorType != FullBodyBipedEffector.LeftHand || (UnityEngine.Object) interactionObject != (UnityEngine.Object) this.obj)
      return;
    this.RotatePivot();
    this.holdPoint.rotation = this.obj.transform.rotation;
  }

  private void OnDrop(FullBodyBipedEffector effectorType, InteractionObject interactionObject)
  {
    if (effectorType != FullBodyBipedEffector.LeftHand || (UnityEngine.Object) interactionObject != (UnityEngine.Object) this.obj)
      return;
    this.obj.transform.parent = (Transform) null;
    if (!((UnityEngine.Object) this.obj.GetComponent<Rigidbody>() != (UnityEngine.Object) null))
      return;
    this.obj.GetComponent<Rigidbody>().isKinematic = false;
  }

  private void LateUpdate()
  {
    if (!this.holding)
      return;
    this.holdWeight = Mathf.SmoothDamp(this.holdWeight, 1f, ref this.holdWeightVel, this.pickUpTime);
    this.obj.transform.position = Vector3.Lerp(this.pickUpPosition, this.holdPoint.position, this.holdWeight);
    this.obj.transform.rotation = Quaternion.Lerp(this.pickUpRotation, this.holdPoint.rotation, this.holdWeight);
  }

  private bool holding => this.interactionSystem.IsPaused(FullBodyBipedEffector.LeftHand);

  private void OnDestroy()
  {
    if ((UnityEngine.Object) this.interactionSystem == (UnityEngine.Object) null)
      return;
    this.interactionSystem.OnInteractionStart -= new InteractionSystem.InteractionDelegate(this.OnStart);
    this.interactionSystem.OnInteractionPause -= new InteractionSystem.InteractionDelegate(this.OnPause);
    this.interactionSystem.OnInteractionResume -= new InteractionSystem.InteractionDelegate(this.OnDrop);
  }
}
