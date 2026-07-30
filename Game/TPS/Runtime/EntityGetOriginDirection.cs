// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityGetOriginDirection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class EntityGetOriginDirection : EntityGetStartRotFunc
{
  public override IEntityGetStartRotation Copy()
  {
    return (IEntityGetStartRotation) ReferencePool.Acquire<EntityGetOriginDirection>();
  }

  public override Quaternion GetRot()
  {
    if ((Object) this._caster?.beObject != (Object) null)
      return Quaternion.Euler(this._caster.beObject.transform.localEulerAngles);
    LogManager.LogError("@Id: {excelID} [创建实体组]->[获取起点旋转]->[施法者当前身体朝向] => origin = Null");
    return Quaternion.identity;
  }
}
