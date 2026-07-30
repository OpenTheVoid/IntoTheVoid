// Decompiled with JetBrains decompiler
// Type: FrameCharacterDissolveConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
[Serializable]
public class FrameCharacterDissolveConfig : CharacterDissolveConfig
{
  private readonly int StencilID = Shader.PropertyToID("_StencilID");
  private readonly int StencilCompID = Shader.PropertyToID("_StencilComp");
  private readonly int StencilOpID = Shader.PropertyToID("_StencilOp");
  private readonly int ZWriteID = Shader.PropertyToID("_ZWrite");
  private int[] stencilOriDatas;

  public override void Initial(GameObject root) => base.Initial(root);
}
