// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.CreditsPreset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Michsky.UI.Hex;

[CreateAssetMenu(fileName = "New Credits Preset", menuName = "Hex UI/Credits/Credits Preset")]
public class CreditsPreset : ScriptableObject
{
  [Header("Settings")]
  public Sprite backgroundSprite;
  public int sectionSpacing = 70;
  public int headerSpacing = 30;
  public int nameListSpacing = 50;
  [Space(10f)]
  public List<CreditsPreset.CreditsSection> credits = new List<CreditsPreset.CreditsSection>();
  public List<CreditsPreset.MentionSection> mentions = new List<CreditsPreset.MentionSection>();

  [Serializable]
  public class CreditsSection
  {
    public string headerTitle = "Header";
    public string headerTitleKey = "Localization Key";
    public List<string> items = new List<string>();
  }

  [Serializable]
  public class MentionSection
  {
    public string ID = nameof (ID);
    public Sprite icon;
    [TextArea]
    public string description = "Description";
    public string descriptionKey = "Localization Key";
    [Range(0.0f, 100f)]
    public int descriptionSpacing = 30;
    [Range(0.0f, 400f)]
    public int layoutSpacing = 160 /*0xA0*/;
  }
}
