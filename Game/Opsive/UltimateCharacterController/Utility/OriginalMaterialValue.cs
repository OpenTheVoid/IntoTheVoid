// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Utility.OriginalMaterialValue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Utility;

public struct OriginalMaterialValue
{
  [Tooltip("The color of the material.")]
  private Color m_Color;
  [Tooltip("Does the material have a mode property?")]
  private bool m_ContainsMode;
  [Tooltip("The render mode of the material.")]
  private float m_Mode;
  [Tooltip("The SourceBlend BlendMode of the material.")]
  private int m_SrcBlend;
  [Tooltip("The DestinationBlend BlendMode of the material.")]
  private int m_DstBlend;
  [Tooltip("Is alpha blend enabled?")]
  private bool m_AlphaBlend;
  [Tooltip("The render queue of the material.")]
  private int m_RenderQueue;
  private static int s_ModeID;
  private static int s_SrcBlendID;
  private static int s_DstBlendID;
  private static string s_AlphaBlendString = "_ALPHABLEND_ON";

  public Color Color
  {
    get => this.m_Color;
    set => this.m_Color = value;
  }

  public bool ContainsMode
  {
    get => this.m_ContainsMode;
    set => this.m_ContainsMode = value;
  }

  public float Mode
  {
    get => this.m_Mode;
    set => this.m_Mode = value;
  }

  public int SrcBlend
  {
    get => this.m_SrcBlend;
    set => this.m_SrcBlend = value;
  }

  public int DstBlend
  {
    get => this.m_DstBlend;
    set => this.m_DstBlend = value;
  }

  public bool AlphaBlend
  {
    get => this.m_AlphaBlend;
    set => this.m_AlphaBlend = value;
  }

  public int RenderQueue
  {
    get => this.m_RenderQueue;
    set => this.m_RenderQueue = value;
  }

  public static int ModeID => OriginalMaterialValue.s_ModeID;

  public static int SrcBlendID => OriginalMaterialValue.s_SrcBlendID;

  public static int DstBlendID => OriginalMaterialValue.s_DstBlendID;

  public static string AlphaBlendString => OriginalMaterialValue.s_AlphaBlendString;

  [RuntimeInitializeOnLoadMethod]
  private static void Initialize()
  {
    OriginalMaterialValue.s_ModeID = Shader.PropertyToID("_Mode");
    OriginalMaterialValue.s_SrcBlendID = Shader.PropertyToID("_SrcBlend");
    OriginalMaterialValue.s_DstBlendID = Shader.PropertyToID("_DstBlend");
  }

  public void Initialize(Material material, int colorID, bool containsMode)
  {
    this.m_Color = material.GetColor(colorID);
    this.m_AlphaBlend = material.IsKeywordEnabled(OriginalMaterialValue.s_AlphaBlendString);
    this.m_RenderQueue = material.renderQueue;
    this.m_ContainsMode = containsMode;
    if (!containsMode)
      return;
    this.m_Mode = material.GetFloat(OriginalMaterialValue.s_ModeID);
    this.m_SrcBlend = material.GetInt(OriginalMaterialValue.s_SrcBlendID);
    this.m_DstBlend = material.GetInt(OriginalMaterialValue.s_DstBlendID);
  }
}
