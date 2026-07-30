// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Empty4Raycast
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace UnityEngine.UI;

public class Empty4Raycast : MaskableGraphic
{
  protected Empty4Raycast() => this.useLegacyMeshGeneration = false;

  protected override void OnPopulateMesh(VertexHelper toFill) => toFill.Clear();
}
