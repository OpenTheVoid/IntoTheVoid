// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityGetDynamicPosBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class EntityGetDynamicPosBase : EntityGetStartPosBase
{
  public DynSharedPVector3 startDynamicPos;

  public override void SafeSetReferenceID(int uid)
  {
    base.SafeSetReferenceID(uid);
    this.startDynamicPos?.SafeSetReferenceID(uid);
  }

  public override IEntityGetStartPos Copy()
  {
    EntityGetDynamicPosBase getDynamicPosBase = ReferencePool.Acquire<EntityGetDynamicPosBase>();
    getDynamicPosBase.startDynamicPos = this.startDynamicPos?.Copy();
    return (IEntityGetStartPos) getDynamicPosBase;
  }

  public override Vector3 GetPos()
  {
    if (this.startDynamicPos != null)
      return this.startDynamicPos.Value;
    LogManager.LogError($"@Id: {this._excelID} [创建实体组]->[获取起点位置]->[获取动态点] DynamicPos = Null");
    return new Vector3(0.0f, 9999f, 0.0f);
  }

  public override void Clear()
  {
    DynSharedPVector3 startDynamicPos = this.startDynamicPos;
    if (startDynamicPos == null)
      return;
    ((IReference) startDynamicPos).Release();
  }
}
