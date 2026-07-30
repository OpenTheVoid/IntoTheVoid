// Decompiled with JetBrains decompiler
// Type: RootMotion.FinalIK.IK
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace RootMotion.FinalIK;

public abstract class IK : SolverManager
{
  public abstract IKSolver GetIKSolver();

  protected override void UpdateSolver()
  {
    if (!this.GetIKSolver().initiated)
      this.InitiateSolver();
    if (!this.GetIKSolver().initiated)
      return;
    this.GetIKSolver().Update();
  }

  protected override void InitiateSolver()
  {
    if (this.GetIKSolver().initiated)
      return;
    this.GetIKSolver().Initiate(this.transform);
  }

  protected override void FixTransforms()
  {
    if (!this.GetIKSolver().initiated)
      return;
    this.GetIKSolver().FixTransforms();
  }

  protected abstract void OpenUserManual();

  protected abstract void OpenScriptReference();
}
