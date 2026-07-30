// Decompiled with JetBrains decompiler
// Type: CommonSetCharacterCheckSlopeMove
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CommonSetCharacterCheckSlopeMove : CommonComponentBase
{
  public SharedPBeUnit Target;
  public SharedPBool Open;

  public override void OnAwake(int uid) => this.Target?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    CommonSetCharacterCheckSlopeMove characterCheckSlopeMove = ReferencePool.Acquire<CommonSetCharacterCheckSlopeMove>();
    characterCheckSlopeMove.Target = this.Target?.Copy();
    characterCheckSlopeMove.Open = this.Open?.Copy();
    return (IComponent) characterCheckSlopeMove;
  }

  public override void Clear()
  {
    SharedPBeUnit target = this.Target;
    if (target != null)
      ((IReference) target).Release();
    SharedPBool open = this.Open;
    if (open == null)
      return;
    ((IReference) open).Release();
  }

  public override bool OnEnter()
  {
    BeUnit owner = this.Owner;
    if (this.Target != null && this.Target.Value != null)
      owner = this.Target.Value;
    if (!(owner is CharacterUnit characterUnit))
    {
      LogManager.LogError(this.OwnerExcelID.ToString() + "[设置角色飞行检测斜坡] 只支持角色!");
      return false;
    }
    if ((Object) characterUnit.beObject == (Object) null || (Object) characterUnit.beObject.CharacterLocomotion == (Object) null)
      return false;
    SharedPBool open = this.Open;
    bool flag = open != null && open.Value;
    characterUnit.beObject.CharacterLocomotion.SynchronousRot = flag;
    characterUnit.beObject.CharacterLocomotion.SynchronousMove = flag;
    characterUnit.beObject.CharacterLocomotion.CheckSlopeMove = flag;
    return true;
  }

  public override bool OnExit() => true;
}
