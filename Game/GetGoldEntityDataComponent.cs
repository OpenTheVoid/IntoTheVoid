// Decompiled with JetBrains decompiler
// Type: GetGoldEntityDataComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class GetGoldEntityDataComponent : EntityComponentBase
{
  public SharedPFloat Gold;

  public override void OnAwake(int uid) => this.Gold?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    GetGoldEntityDataComponent entityDataComponent = ReferencePool.Acquire<GetGoldEntityDataComponent>();
    entityDataComponent.Gold = this.Gold?.Copy();
    return (IComponent) entityDataComponent;
  }

  public override void Clear()
  {
    SharedPFloat gold = this.Gold;
    if (gold == null)
      return;
    ((IReference) gold).Release();
  }

  public override bool OnEnter()
  {
    this.Gold?.SetValue(this.m_Entity.GetAttrValue(EntityAttr.AttrType.Gold));
    return true;
  }

  public override bool OnExit() => true;
}
