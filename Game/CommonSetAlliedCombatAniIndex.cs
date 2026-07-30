// Decompiled with JetBrains decompiler
// Type: CommonSetAlliedCombatAniIndex
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class CommonSetAlliedCombatAniIndex : CommonComponentBase
{
  public SharedPInt CombatIndex;

  public override void OnAwake(int uid) => this.CombatIndex?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    CommonSetAlliedCombatAniIndex alliedCombatAniIndex = ReferencePool.Acquire<CommonSetAlliedCombatAniIndex>();
    alliedCombatAniIndex.CombatIndex = this.CombatIndex?.Copy();
    return (IComponent) alliedCombatAniIndex;
  }

  public override void Clear()
  {
    SharedPInt combatIndex = this.CombatIndex;
    if (combatIndex == null)
      return;
    ((IReference) combatIndex).Release();
  }

  public override bool OnEnter()
  {
    if (this.CombatIndex == null)
      return false;
    if (this.Caster is AlliedUnit caster)
    {
      caster.beObject.SetCombatAnimIndex(this.CombatIndex.Value);
      return true;
    }
    LogManager.LogError("Caster is not AlliedUnit ,Caster Is " + this.Caster.beObject.name);
    return false;
  }

  public override bool OnExit() => true;
}
