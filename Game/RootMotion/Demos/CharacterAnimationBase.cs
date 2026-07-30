// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.CharacterAnimationBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

public abstract class CharacterAnimationBase : MonoBehaviour
{
  public bool smoothFollow = true;
  public float smoothFollowSpeed = 20f;
  protected bool animatePhysics;
  private Vector3 lastPosition;
  private Vector3 localPosition;
  private Quaternion localRotation;
  private Quaternion lastRotation;

  public virtual Vector3 GetPivotPoint() => this.transform.position;

  public virtual bool animationGrounded => true;

  public float GetAngleFromForward(Vector3 worldDirection)
  {
    Vector3 vector3 = this.transform.InverseTransformDirection(worldDirection);
    return Mathf.Atan2(vector3.x, vector3.z) * 57.29578f;
  }

  protected virtual void Start()
  {
    if ((Object) this.transform.parent.GetComponent<CharacterBase>() == (Object) null)
      Debug.LogWarning((object) "Animation controllers should be parented to character controllers!", (Object) this.transform);
    this.lastPosition = this.transform.position;
    this.localPosition = this.transform.localPosition;
    this.lastRotation = this.transform.rotation;
    this.localRotation = this.transform.localRotation;
  }

  protected virtual void LateUpdate()
  {
    if (this.animatePhysics)
      return;
    this.SmoothFollow();
  }

  protected virtual void FixedUpdate()
  {
    if (!this.animatePhysics)
      return;
    this.SmoothFollow();
  }

  private void SmoothFollow()
  {
    if (this.smoothFollow)
    {
      this.transform.position = Vector3.Lerp(this.lastPosition, this.transform.parent.TransformPoint(this.localPosition), Time.deltaTime * this.smoothFollowSpeed);
      this.transform.rotation = Quaternion.Lerp(this.lastRotation, this.transform.parent.rotation * this.localRotation, Time.deltaTime * this.smoothFollowSpeed);
    }
    else
    {
      this.transform.localPosition = this.localPosition;
      this.transform.localRotation = this.localRotation;
    }
    this.lastPosition = this.transform.position;
    this.lastRotation = this.transform.rotation;
  }
}
