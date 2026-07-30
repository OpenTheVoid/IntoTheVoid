// Decompiled with JetBrains decompiler
// Type: CommonFormulaEditorComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPSData;

#nullable disable
public class CommonFormulaEditorComponent : CommonComponentBase
{
  public IFormulaSupportEditor formula;
  public SharedPFloat R_Result;

  public override void OnAwake(int uid)
  {
    this.formula?.SafeSetReferenceID(uid);
    this.R_Result?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonFormulaEditorComponent formulaEditorComponent = ReferencePool.Acquire<CommonFormulaEditorComponent>();
    formulaEditorComponent.formula = this.formula?.Copy();
    formulaEditorComponent.R_Result = this.R_Result?.Copy();
    return (IComponent) formulaEditorComponent;
  }

  public override void Clear()
  {
    IFormulaSupportEditor formula = this.formula;
    if (formula != null)
      ((IReference) formula).Release();
    SharedPFloat rResult = this.R_Result;
    if (rResult == null)
      return;
    ((IReference) rResult).Release();
  }

  public override bool OnEnter()
  {
    SharedPFloat rResult = this.R_Result;
    if (rResult != null)
    {
      IFormulaSupportEditor formula = this.formula;
      rResult.SetValue(formula != null ? (float) formula.CalValue() : 0.0f);
    }
    return true;
  }

  public override bool OnExit() => true;
}
