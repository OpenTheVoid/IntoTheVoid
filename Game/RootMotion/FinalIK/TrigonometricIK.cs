// Decompiled with JetBrains decompiler
// Type: RootMotion.FinalIK.TrigonometricIK
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace RootMotion.FinalIK;

[HelpURL("http://www.root-motion.com/finalikdox/html/page15.html")]
[AddComponentMenu("Scripts/RootMotion.FinalIK/IK/Trigonometric IK")]
public class TrigonometricIK : IK
{
  public IKSolverTrigonometric solver = new IKSolverTrigonometric();

  [ContextMenu("User Manual")]
  protected override void OpenUserManual()
  {
    Application.OpenURL("http://www.root-motion.com/finalikdox/html/page15.html");
  }

  [ContextMenu("Scrpt Reference")]
  protected override void OpenScriptReference()
  {
    Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_trigonometric_i_k.html");
  }

  [ContextMenu("Support Group")]
  private void SupportGroup()
  {
    Application.OpenURL("https://groups.google.com/forum/#!forum/final-ik");
  }

  [ContextMenu("Asset Store Thread")]
  private void ASThread()
  {
    Application.OpenURL("http://forum.unity3d.com/threads/final-ik-full-body-ik-aim-look-at-fabrik-ccd-ik-1-0-released.222685/");
  }

  public override IKSolver GetIKSolver() => (IKSolver) this.solver;
}
