// Decompiled with JetBrains decompiler
// Type: CommonChangeMoveType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CommonChangeMoveType : CommonComponentBase
{
  public SharedPInt MoveIndex;

  public override void OnAwake(int uid) => this.MoveIndex?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    CommonChangeMoveType commonChangeMoveType = ReferencePool.Acquire<CommonChangeMoveType>();
    commonChangeMoveType.MoveIndex = this.MoveIndex?.Copy();
    return (IComponent) commonChangeMoveType;
  }

  public override void Clear()
  {
    SharedPInt moveIndex = this.MoveIndex;
    if (moveIndex == null)
      return;
    ((IReference) moveIndex).Release();
  }

  public override bool OnEnter()
  {
    if (this.MoveIndex == null)
    {
      LogManager.LogError($"配置{this.OwnerExcelID} 组件：【CommonChangeMoveType】 [MoveIndex] 不能为空");
      return false;
    }
    if (this.Caster == null || (Object) this.Caster.beObject == (Object) null || (Object) this.Caster.beObject.AnimatorMonitor == (Object) null)
      return false;
    this.Caster.beObject.AnimatorMonitor.MoveIndex = this.MoveIndex.Value;
    return true;
  }

  public override bool OnExit() => true;
}
