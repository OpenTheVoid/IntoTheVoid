// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.EntityComposition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public struct EntityComposition : IEntityComposer
{
  public Quaternion Rotation;
  public Vector3 Scale;
  public BeUnit Target;
  public float DelayTimer;
  public Vector3 SpecialEndPos;
  public float[] ValArray;

  public Vector3 Position { get; set; }

  public static EntityComposition New()
  {
    return new EntityComposition()
    {
      Scale = Vector3.one,
      DelayTimer = 0.0f
    };
  }

  public void Compose(EntityUnit entity)
  {
    if (entity == null)
      return;
    entity.SetPositionAndRotation(this.Position, this.Rotation);
    entity.SetLocalScale(this.Scale);
    entity.specialEndPoint = this.SpecialEndPos;
    GameObject target = this.Target == null || this.Target.isDestroyed ? entity.targetGameObject : this.Target.beObject.gameObject;
    entity.SetTarget(target);
  }

  public float GetDelayerTimer() => this.DelayTimer;

  public float GetVal(int index)
  {
    if (this.ValArray == null)
      throw new GameFrameworkException("ValArray == null");
    if (index >= this.ValArray.Length)
      throw new GameFrameworkException($"index >= ValArray.Length length:{this.ValArray.Length}");
    return this.ValArray[index];
  }
}
