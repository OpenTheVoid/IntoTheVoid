// Decompiled with JetBrains decompiler
// Type: MapIconShowComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;

#nullable disable
public class MapIconShowComponent : EntityComponentBase
{
  public SharedPBool showIconInMap;
  public SharedPFloat maxShowDistance;

  public override bool IsStateless => true;

  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy() => (IComponent) this;

  public override void Clear()
  {
  }

  public override bool OnEnter()
  {
    this.OnEnter((BaseUnit) this.m_Entity);
    return base.OnEnter();
  }

  public override void OnEnter(BaseUnit context)
  {
    if (!(context is EntityUnit entityUnit))
      return;
    int uid = entityUnit.UID;
    if (!(bool) (Object) entityUnit.beObject)
      return;
    EntityObject beObject1 = entityUnit.beObject;
    SharedPBool showIconInMap = this.showIconInMap;
    int num1 = showIconInMap != null ? (showIconInMap.GetValue(uid) ? 1 : 0) : 1;
    beObject1.showInMap = num1 != 0;
    EntityObject beObject2 = entityUnit.beObject;
    SharedPFloat maxShowDistance = this.maxShowDistance;
    double num2 = maxShowDistance != null ? (double) maxShowDistance.GetValue(uid) : 0.0;
    beObject2.maxShowDistance = (float) num2;
  }
}
