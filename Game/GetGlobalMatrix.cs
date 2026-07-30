// Decompiled with JetBrains decompiler
// Type: GetGlobalMatrix
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
[ExecuteAlways]
public class GetGlobalMatrix : MonoBehaviour
{
  private void Update()
  {
    Shader.SetGlobalMatrix("_LightMatrix", Matrix4x4.Rotate(this.transform.rotation));
  }
}
