// Decompiled with JetBrains decompiler
// Type: DynamicBoneColliderBase
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
public class DynamicBoneColliderBase : MonoBehaviour
{
  [Tooltip("The axis of the capsule's height.")]
  public DynamicBoneColliderBase.Direction m_Direction = DynamicBoneColliderBase.Direction.Y;
  [Tooltip("The center of the sphere or capsule, in the object's local space.")]
  public Vector3 m_Center = Vector3.zero;
  [Tooltip("Constrain bones to outside bound or inside bound.")]
  public DynamicBoneColliderBase.Bound m_Bound;

  public int PrepareFrame { set; get; }

  public virtual void Start()
  {
  }

  public virtual void Prepare()
  {
  }

  public virtual bool Collide(ref Vector3 particlePosition, float particleRadius) => false;

  public enum Direction
  {
    X,
    Y,
    Z,
  }

  public enum Bound
  {
    Outside,
    Inside,
  }
}
