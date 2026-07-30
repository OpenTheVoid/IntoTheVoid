// Decompiled with JetBrains decompiler
// Type: PixelCrushers.TextTableField
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace PixelCrushers;

[Serializable]
public class TextTableField : ISerializationCallbackReceiver
{
  [SerializeField]
  private string m_fieldName;
  private Dictionary<int, string> m_texts = new Dictionary<int, string>();
  [SerializeField]
  private List<int> m_keys = new List<int>();
  [SerializeField]
  private List<string> m_values = new List<string>();

  public string fieldName
  {
    get => this.m_fieldName;
    set => this.m_fieldName = value;
  }

  public Dictionary<int, string> texts
  {
    get => this.m_texts;
    set => this.m_texts = value;
  }

  public TextTableField()
  {
  }

  public TextTableField(string fieldName) => this.m_fieldName = fieldName;

  public void OnBeforeSerialize()
  {
    this.m_keys.Clear();
    this.m_values.Clear();
    foreach (KeyValuePair<int, string> text in this.texts)
    {
      this.m_keys.Add(text.Key);
      this.m_values.Add(text.Value);
    }
  }

  public void OnAfterDeserialize()
  {
    this.texts = new Dictionary<int, string>();
    for (int index = 0; index != Math.Min(this.m_keys.Count, this.m_values.Count); ++index)
      this.texts.Add(this.m_keys[index], this.m_values[index]);
  }

  public bool HasTextForLanguage(int languageID) => this.texts.ContainsKey(languageID);

  public string GetTextForLanguage(int languageID)
  {
    return !this.texts.ContainsKey(languageID) ? string.Empty : this.texts[languageID];
  }

  public void SetTextForLanguage(int languageID, string text)
  {
    if (this.texts.ContainsKey(languageID))
      this.texts[languageID] = text;
    else
      this.texts.Add(languageID, text);
  }

  public void RemoveLanguage(int languageID) => this.texts.Remove(languageID);
}
