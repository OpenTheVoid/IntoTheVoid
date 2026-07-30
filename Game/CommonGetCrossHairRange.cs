// Decompiled with JetBrains decompiler
// Type: CommonGetCrossHairRange
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.Skill;

#nullable disable
public class CommonGetCrossHairRange : CommonComponentBase
{
  public SharedPFloat R_Radius;

  public override void EditorInit() => this.R_Radius = SharedPFloat.Acquire();

  public override void OnAwake(int uid) => this.R_Radius?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    CommonGetCrossHairRange getCrossHairRange = ReferencePool.Acquire<CommonGetCrossHairRange>();
    getCrossHairRange.R_Radius = this.R_Radius?.Copy();
    return (IComponent) getCrossHairRange;
  }

  public override void Clear()
  {
    SharedPFloat rRadius = this.R_Radius;
    if (rRadius == null)
      return;
    ((IReference) rRadius).Release();
  }

  public override bool OnEnter()
  {
    this.R_Radius?.SetValue(Singleton<SkillUIManager>.GetInstance().GetCrossHairAimRadius());
    return true;
  }

  public override bool OnExit() => true;
}
