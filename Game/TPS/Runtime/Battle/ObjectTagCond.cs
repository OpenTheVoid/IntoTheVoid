// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.ObjectTagCond
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public class ObjectTagCond : IGameObjectPredict
{
  public EntityTag tag;

  public override void SafeSetReferenceID(int uid)
  {
  }

  public override IGameObjectPredict Copy()
  {
    ObjectTagCond objectTagCond = ReferencePool.Acquire<ObjectTagCond>();
    objectTagCond.m_Reverse = this.m_Reverse;
    objectTagCond.tag = this.tag;
    return (IGameObjectPredict) objectTagCond;
  }

  protected override bool _invoke(GameObject obj)
  {
    if ((Object) obj == (Object) null)
      return false;
    EntityObject component = obj.GetComponent<EntityObject>();
    return !((Object) component == (Object) null) && component.beUnit != null && !component.beUnit.isDestroyed && component.beUnit.HasEntityTag(this.tag);
  }

  public override void Clear()
  {
  }
}
