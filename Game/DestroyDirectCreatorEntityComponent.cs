// Decompiled with JetBrains decompiler
// Type: DestroyDirectCreatorEntityComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class DestroyDirectCreatorEntityComponent : EntityComponentBase
{
  public override IComponent Copy()
  {
    return (IComponent) ReferencePool.Acquire<DestroyDirectCreatorEntityComponent>();
  }

  public override bool OnEnter()
  {
    BaseUnit creator = this.m_Entity.EntityMetaInfo.Creator;
    if (creator == null || creator.isDestroyed)
      Debug.LogError((object) ("销毁直接创建者实体组件，找不到直接创建者！" + this.m_Entity.beObject.gameObject.name));
    else
      (creator as EntityUnit).SetDestroyed();
    return true;
  }
}
