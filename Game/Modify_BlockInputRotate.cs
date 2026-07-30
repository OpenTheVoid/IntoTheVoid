// Decompiled with JetBrains decompiler
// Type: Modify_BlockInputRotate
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class Modify_BlockInputRotate : IModifyState, IReference
{
  private CharacterUnit charaUnit;

  public void Init(CharacterUnit beUnit) => this.charaUnit = beUnit;

  public void ModifyState()
  {
    bool flag = this.charaUnit.HasState(StateFlag.BlockInputRotate);
    this.charaUnit.beObject.CharacterLocomotion.LockXAxis = flag;
    this.charaUnit.beObject.CharacterLocomotion.LockYAxis = flag;
    this.charaUnit.beObject.CharacterLocomotion.LockZAxis = flag;
  }

  public void Dispose() => ReferencePool.Release((IReference) this);

  public void Clear() => this.charaUnit = (CharacterUnit) null;
}
