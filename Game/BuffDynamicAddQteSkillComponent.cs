// Decompiled with JetBrains decompiler
// Type: BuffDynamicAddQteSkillComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class BuffDynamicAddQteSkillComponent : BuffComponentBase
{
  public SharedPInt SkillID;

  public override void OnAwake(int uid) => this.SkillID?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    BuffDynamicAddQteSkillComponent qteSkillComponent = ReferencePool.Acquire<BuffDynamicAddQteSkillComponent>();
    qteSkillComponent.SkillID = this.SkillID?.Copy();
    return (IComponent) qteSkillComponent;
  }

  public override void Clear()
  {
    SharedPInt skillId = this.SkillID;
    if (skillId == null)
      return;
    ((IReference) skillId).Release();
  }

  public override bool OnEnter() => this.SkillID != null && this.SkillID.Value != 0;

  public override bool OnExit() => true;
}
