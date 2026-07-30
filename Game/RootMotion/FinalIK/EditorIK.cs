// Decompiled with JetBrains decompiler
// Type: RootMotion.FinalIK.EditorIK
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace RootMotion.FinalIK;

[ExecuteInEditMode]
public class EditorIK : MonoBehaviour
{
  private IK ik;

  private void Start()
  {
    this.ik = this.GetComponent<IK>();
    this.ik.GetIKSolver().Initiate(this.ik.transform);
  }

  private void Update()
  {
    if ((Object) this.ik == (Object) null)
      return;
    if (this.ik.fixTransforms)
      this.ik.GetIKSolver().FixTransforms();
    this.ik.GetIKSolver().Update();
  }
}
