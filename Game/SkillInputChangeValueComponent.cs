// Decompiled with JetBrains decompiler
// Type: SkillInputChangeValueComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.Battle;

#nullable disable
public class SkillInputChangeValueComponent : SkillComponentBase
{
  public InputType InputType;
  public SharedPInt TimeOut;
  public SharedPInt R_Value;
  public InputChangeValueType inputChangeValueType;
  public SharedPInt ValueModifier;

  public override void OnAwake(int uid)
  {
    this.TimeOut?.SafeSetReferenceID(uid);
    this.R_Value?.SafeSetReferenceID(uid);
    this.ValueModifier?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    SkillInputChangeValueComponent changeValueComponent = ReferencePool.Acquire<SkillInputChangeValueComponent>();
    changeValueComponent.InputType = this.InputType;
    changeValueComponent.TimeOut = this.TimeOut?.Copy();
    changeValueComponent.R_Value = this.R_Value?.Copy();
    changeValueComponent.inputChangeValueType = this.inputChangeValueType;
    changeValueComponent.ValueModifier = this.ValueModifier?.Copy();
    return (IComponent) changeValueComponent;
  }

  public override void Clear()
  {
    SharedPInt timeOut = this.TimeOut;
    if (timeOut != null)
      ((IReference) timeOut).Release();
    SharedPInt rValue = this.R_Value;
    if (rValue != null)
      ((IReference) rValue).Release();
    SharedPInt valueModifier = this.ValueModifier;
    if (valueModifier == null)
      return;
    ((IReference) valueModifier).Release();
  }

  public override bool OnEnter() => base.OnEnter();

  public override bool OnExit() => base.OnExit();
}
