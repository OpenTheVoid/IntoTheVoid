// Decompiled with JetBrains decompiler
// Type: FaceDirection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class FaceDirection : MonoBehaviour
{
  public GameObject headBone;
  public GameObject faceFront;
  public GameObject faceLeft;
  private Vector3 frontNormal;
  private Vector3 leftNormal;
  private Renderer rend;

  private void Start() => this.rend = this.GetComponent<Renderer>();

  private void Update()
  {
    this.frontNormal = this.faceFront.transform.position - this.headBone.transform.position;
    this.leftNormal = this.faceLeft.transform.position - this.headBone.transform.position;
    this.rend.material.SetVector("_FaceDir", new Vector4(this.frontNormal.x, this.frontNormal.y, this.frontNormal.z, 0.0f));
    this.rend.material.SetVector("_FaceDirL", new Vector4(this.leftNormal.x, this.leftNormal.y, this.leftNormal.z, 0.0f));
  }
}
