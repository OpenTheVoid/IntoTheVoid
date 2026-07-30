// Decompiled with JetBrains decompiler
// Type: ExitTransformationComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class ExitTransformationComponent : EntityComponentBase
{
  public SharedPBool isNotImmediateExit;
  public SharedPBool isStay;

  public override void OnAwake(int uid)
  {
    this.isNotImmediateExit?.SafeSetReferenceID(uid);
    this.isStay?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    ExitTransformationComponent transformationComponent = ReferencePool.Acquire<ExitTransformationComponent>();
    transformationComponent.isNotImmediateExit = this.isNotImmediateExit?.Copy();
    transformationComponent.isStay = this.isStay?.Copy();
    return (IComponent) transformationComponent;
  }

  public override void Clear()
  {
    SharedPBool notImmediateExit = this.isNotImmediateExit;
    if (notImmediateExit != null)
      ((IReference) notImmediateExit).Release();
    SharedPBool isStay = this.isStay;
    if (isStay == null)
      return;
    ((IReference) isStay).Release();
  }

  public override bool OnEnter()
  {
    if (Singleton<LevelManager>.instance.transformableCharacterShts == null)
    {
      LogManager.LogError($"此关卡:{Singleton<LevelManager>.instance.levelID} 没有找到可变身角色数据>>>>>>>>>>>");
      return false;
    }
    Singleton<TeamManager>.instance.ExitTempCharacter(!this.isNotImmediateExit.Value, this.isStay.Value);
    return base.OnEnter();
  }

  public override bool OnExit() => base.OnExit();
}
