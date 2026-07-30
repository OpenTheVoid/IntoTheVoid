// Decompiled with JetBrains decompiler
// Type: AddCreditComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPSData;

#nullable disable
public class AddCreditComponent : EntityComponentBase
{
  public SpawnerFlag spawnerFlag;
  public SharedPInt creditAddNum;

  public override void OnAwake(int uid) => this.creditAddNum?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    AddCreditComponent addCreditComponent = ReferencePool.Acquire<AddCreditComponent>();
    addCreditComponent.creditAddNum = this.creditAddNum?.Copy();
    addCreditComponent.spawnerFlag = this.spawnerFlag;
    return (IComponent) addCreditComponent;
  }

  public override void Clear()
  {
    SharedPInt creditAddNum = this.creditAddNum;
    if (creditAddNum == null)
      return;
    ((IReference) creditAddNum).Release();
  }

  public override bool OnEnter()
  {
    if (this.spawnerFlag != SpawnerFlag.Null)
    {
      int num = this.creditAddNum.Value;
    }
    return true;
  }
}
