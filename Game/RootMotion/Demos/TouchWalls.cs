// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.TouchWalls
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using RootMotion.FinalIK;
using System;
using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

public class TouchWalls : MonoBehaviour
{
  public InteractionSystem interactionSystem;
  public TouchWalls.EffectorLink[] effectorLinks;

  private void Start()
  {
    foreach (TouchWalls.EffectorLink effectorLink in this.effectorLinks)
      effectorLink.Initiate(this.interactionSystem);
  }

  private void FixedUpdate()
  {
    for (int index = 0; index < this.effectorLinks.Length; ++index)
      this.effectorLinks[index].Update(this.interactionSystem);
  }

  private void OnDestroy()
  {
    if (!((UnityEngine.Object) this.interactionSystem != (UnityEngine.Object) null))
      return;
    for (int index = 0; index < this.effectorLinks.Length; ++index)
      this.effectorLinks[index].Destroy(this.interactionSystem);
  }

  [Serializable]
  public class EffectorLink
  {
    public bool enabled = true;
    public FullBodyBipedEffector effectorType;
    public InteractionObject interactionObject;
    public Transform spherecastFrom;
    public float spherecastRadius = 0.1f;
    public float minDistance = 0.3f;
    public LayerMask touchLayers;
    public float lerpSpeed = 10f;
    public float minSwitchTime = 0.2f;
    public float releaseDistance = 0.4f;
    public bool sliding;
    private Vector3 raycastDirectionLocal;
    private float raycastDistance;
    private bool inTouch;
    private RaycastHit hit;
    private Vector3 targetPosition;
    private Quaternion targetRotation;
    private bool initiated;
    private float nextSwitchTime;
    private float speedF;

    public void Initiate(InteractionSystem interactionSystem)
    {
      this.raycastDirectionLocal = this.spherecastFrom.InverseTransformDirection(this.interactionObject.transform.position - this.spherecastFrom.position);
      this.raycastDistance = Vector3.Distance(this.spherecastFrom.position, this.interactionObject.transform.position);
      interactionSystem.OnInteractionStart += new InteractionSystem.InteractionDelegate(this.OnInteractionStart);
      interactionSystem.OnInteractionResume += new InteractionSystem.InteractionDelegate(this.OnInteractionResume);
      interactionSystem.OnInteractionStop += new InteractionSystem.InteractionDelegate(this.OnInteractionStop);
      this.hit.normal = Vector3.forward;
      this.targetPosition = this.interactionObject.transform.position;
      this.targetRotation = this.interactionObject.transform.rotation;
      this.initiated = true;
    }

    private bool FindWalls(Vector3 direction)
    {
      if (!this.enabled)
        return false;
      bool walls = Physics.SphereCast(this.spherecastFrom.position, this.spherecastRadius, direction, out this.hit, this.raycastDistance, (int) this.touchLayers);
      if ((double) this.hit.distance < (double) this.minDistance)
        walls = false;
      return walls;
    }

    public void Update(InteractionSystem interactionSystem)
    {
      if (!this.initiated)
        return;
      Vector3 direction = this.spherecastFrom.TransformDirection(this.raycastDirectionLocal);
      this.hit.point = this.spherecastFrom.position + direction;
      bool walls = this.FindWalls(direction);
      if (!this.inTouch)
      {
        if (walls && (double) Time.time > (double) this.nextSwitchTime)
        {
          this.interactionObject.transform.parent = (Transform) null;
          interactionSystem.StartInteraction(this.effectorType, this.interactionObject, true);
          this.nextSwitchTime = Time.time + this.minSwitchTime / interactionSystem.speed;
          this.targetPosition = this.hit.point;
          this.targetRotation = Quaternion.LookRotation(-this.hit.normal);
          this.interactionObject.transform.position = this.targetPosition;
          this.interactionObject.transform.rotation = this.targetRotation;
        }
      }
      else
      {
        if (!walls)
          this.StopTouch(interactionSystem);
        else if (!interactionSystem.IsPaused(this.effectorType) || this.sliding)
        {
          this.targetPosition = this.hit.point;
          this.targetRotation = Quaternion.LookRotation(-this.hit.normal);
        }
        if ((double) Vector3.Distance(this.interactionObject.transform.position, this.hit.point) > (double) this.releaseDistance)
        {
          if (walls)
          {
            this.targetPosition = this.hit.point;
            this.targetRotation = Quaternion.LookRotation(-this.hit.normal);
          }
          else
            this.StopTouch(interactionSystem);
        }
      }
      this.speedF = Mathf.Lerp(this.speedF, !this.inTouch || interactionSystem.IsPaused(this.effectorType) && this.interactionObject.transform.position == this.targetPosition ? 0.0f : 1f, Time.deltaTime * 3f * interactionSystem.speed);
      float t = Time.deltaTime * this.lerpSpeed * this.speedF * interactionSystem.speed;
      this.interactionObject.transform.position = Vector3.Lerp(this.interactionObject.transform.position, this.targetPosition, t);
      this.interactionObject.transform.rotation = Quaternion.Slerp(this.interactionObject.transform.rotation, this.targetRotation, t);
    }

    private void StopTouch(InteractionSystem interactionSystem)
    {
      this.interactionObject.transform.parent = interactionSystem.transform;
      this.nextSwitchTime = Time.time + this.minSwitchTime / interactionSystem.speed;
      if (interactionSystem.IsPaused(this.effectorType))
      {
        interactionSystem.ResumeInteraction(this.effectorType);
      }
      else
      {
        this.speedF = 0.0f;
        this.targetPosition = this.hit.point;
        this.targetRotation = Quaternion.LookRotation(-this.hit.normal);
      }
    }

    private void OnInteractionStart(
      FullBodyBipedEffector effectorType,
      InteractionObject interactionObject)
    {
      if (effectorType != this.effectorType || (UnityEngine.Object) interactionObject != (UnityEngine.Object) this.interactionObject)
        return;
      this.inTouch = true;
    }

    private void OnInteractionResume(
      FullBodyBipedEffector effectorType,
      InteractionObject interactionObject)
    {
      if (effectorType != this.effectorType || (UnityEngine.Object) interactionObject != (UnityEngine.Object) this.interactionObject)
        return;
      this.inTouch = false;
    }

    private void OnInteractionStop(
      FullBodyBipedEffector effectorType,
      InteractionObject interactionObject)
    {
      if (effectorType != this.effectorType || (UnityEngine.Object) interactionObject != (UnityEngine.Object) this.interactionObject)
        return;
      this.inTouch = false;
    }

    public void Destroy(InteractionSystem interactionSystem)
    {
      if (!this.initiated)
        return;
      interactionSystem.OnInteractionStart -= new InteractionSystem.InteractionDelegate(this.OnInteractionStart);
      interactionSystem.OnInteractionResume -= new InteractionSystem.InteractionDelegate(this.OnInteractionResume);
      interactionSystem.OnInteractionStop -= new InteractionSystem.InteractionDelegate(this.OnInteractionStop);
    }
  }
}
