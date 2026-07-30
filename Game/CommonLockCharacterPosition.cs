// Decompiled with JetBrains decompiler
// Type: CommonLockCharacterPosition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class CommonLockCharacterPosition : CommonComponentBase
{
  public SharedPBool LockX;
  public SharedPBool LockY;
  public SharedPBool LockZ;

  public override void EditorInit()
  {
    this.LockX = SharedPBool.Acquire();
    this.LockY = SharedPBool.Acquire();
    this.LockZ = SharedPBool.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.LockX?.SafeSetReferenceID(uid);
    this.LockY?.SafeSetReferenceID(uid);
    this.LockZ?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonLockCharacterPosition characterPosition = ReferencePool.Acquire<CommonLockCharacterPosition>();
    characterPosition.LockX = this.LockX?.Copy();
    characterPosition.LockY = this.LockY?.Copy();
    characterPosition.LockZ = this.LockZ?.Copy();
    return (IComponent) characterPosition;
  }

  public override void Clear()
  {
    SharedPBool lockX = this.LockX;
    if (lockX != null)
      ((IReference) lockX).Release();
    SharedPBool lockY = this.LockY;
    if (lockY != null)
      ((IReference) lockY).Release();
    SharedPBool lockZ = this.LockZ;
    if (lockZ == null)
      return;
    ((IReference) lockZ).Release();
  }

  public override bool OnEnter()
  {
    if (!(this.Caster is CharacterUnit caster))
      return true;
    if (this.LockX != null)
      caster.LockX = this.LockX.Value;
    if (this.LockY != null)
      caster.LockY = this.LockY.Value;
    if (this.LockZ != null)
      caster.LockZ = this.LockZ.Value;
    return true;
  }

  public override bool OnExit() => true;
}
