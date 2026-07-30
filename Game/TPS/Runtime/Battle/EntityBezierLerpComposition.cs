// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.EntityBezierLerpComposition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public struct EntityBezierLerpComposition : IEntityComposer
{
  public Quaternion Rotation;
  public Vector3 Scale;
  public BeUnit Target;

  public float GetVal(int index) => 0.0f;

  public Vector3 Position { get; set; }

  public static EntityBezierLerpComposition New()
  {
    return new EntityBezierLerpComposition()
    {
      Scale = Vector3.one
    };
  }

  public void Compose(EntityUnit entity)
  {
    if (entity == null)
      return;
    entity.SetPositionAndRotation(this.Position, this.Rotation);
    entity.SetLocalScale(this.Scale);
    GameObject target = this.Target == null || this.Target.isDestroyed ? entity.targetGameObject : this.Target.beObject.gameObject;
    entity.SetTarget(target);
  }

  public float GetDelayerTimer() => 0.0f;
}
