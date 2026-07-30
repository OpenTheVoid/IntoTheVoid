// Decompiled with JetBrains decompiler
// Type: SC_EffectControl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class SC_EffectControl : MonoBehaviour
{
  private Renderer rend;
  public Material mat;
  [Header("Influencer1")]
  public GameObject Target;
  private Vector3 TargetPosition;
  [Header("Influencer2")]
  public GameObject Target2;
  private Vector3 TargetPosition2;
  [Header("Influencer3")]
  public GameObject Target3;
  private Vector3 TargetPosition3;
  [Header("Influencer4")]
  public GameObject Target4;
  private Vector3 TargetPosition4;

  private void Start()
  {
    this.rend = this.GetComponent<Renderer>();
    this.mat = this.rend.material;
  }

  private void Update()
  {
    if ((bool) (Object) this.Target)
    {
      this.mat.SetFloat("_Activate_Target", 1f);
      this.TargetPosition = this.Target.transform.position;
      this.mat.SetVector("_target", (Vector4) this.TargetPosition);
    }
    if ((bool) (Object) this.Target2)
    {
      this.mat.SetFloat("_Activate_Target_2", 1f);
      this.TargetPosition2 = this.Target2.transform.position;
      this.mat.SetVector("_target2", (Vector4) this.TargetPosition2);
    }
    if ((bool) (Object) this.Target3)
    {
      this.mat.SetFloat("_Activate_Target_3", 1f);
      this.TargetPosition3 = this.Target3.transform.position;
      this.mat.SetVector("_target3", (Vector4) this.TargetPosition3);
    }
    if (!(bool) (Object) this.Target4)
      return;
    this.mat.SetFloat("_Activate_Target_4", 1f);
    this.TargetPosition4 = this.Target4.transform.position;
    this.mat.SetVector("_target4", (Vector4) this.TargetPosition4);
  }
}
