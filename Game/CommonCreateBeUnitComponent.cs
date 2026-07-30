// Decompiled with JetBrains decompiler
// Type: CommonCreateBeUnitComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.SpawnerBeUnit;

#nullable disable
public class CommonCreateBeUnitComponent : CommonComponentBase
{
  public ICreateBeUnit CreateBeUnitFunc;

  public override void OnAwake(int uid) => this.CreateBeUnitFunc?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    CommonCreateBeUnitComponent createBeUnitComponent = ReferencePool.Acquire<CommonCreateBeUnitComponent>();
    createBeUnitComponent.CreateBeUnitFunc = this.CreateBeUnitFunc?.Copy();
    return (IComponent) createBeUnitComponent;
  }

  public override void Clear()
  {
    ICreateBeUnit createBeUnitFunc = this.CreateBeUnitFunc;
    if (createBeUnitFunc == null)
      return;
    ((IReference) createBeUnitFunc).Release();
  }

  public override bool OnEnter()
  {
    this.CreateBeUnitFunc?.Create(this.Caster);
    return true;
  }

  public override bool OnExit() => true;
}
