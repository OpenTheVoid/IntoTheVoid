// Decompiled with JetBrains decompiler
// Type: PixelCrushers.StringField
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using UnityEngine;

#nullable disable
namespace PixelCrushers;

[Serializable]
public class StringField
{
  [Tooltip("The string that holds the value of this string field. Unused if String Asset or Text Table is assigned.")]
  [SerializeField]
  private string m_text;
  [Tooltip("The String Asset that holds the value of this string field. Unused if Text or Text Table is assigned.")]
  [SerializeField]
  private StringAsset m_stringAsset;
  [Tooltip("The Text Table that holds the value of this string field. Unused if Text or String Asset is assigned.")]
  [SerializeField]
  private TextTable m_textTable;
  [Tooltip("The field ID in the Text Table.")]
  [SerializeField]
  private int m_textTableFieldID;
  public static StringField empty = new StringField();

  public string text
  {
    get => this.m_text;
    set => this.m_text = value;
  }

  public StringAsset stringAsset
  {
    get => this.m_stringAsset;
    set => this.m_stringAsset = value;
  }

  public TextTable textTable
  {
    get => this.m_textTable;
    set => this.m_textTable = value;
  }

  public int textTableFieldID
  {
    get => this.m_textTableFieldID;
    set => this.m_textTableFieldID = value;
  }

  public string value
  {
    get
    {
      if ((UnityEngine.Object) this.textTable != (UnityEngine.Object) null)
        return this.textTable.GetFieldTextForLanguage(this.textTableFieldID, UILocalizationManager.instance.currentLanguage);
      return (UnityEngine.Object) this.stringAsset != (UnityEngine.Object) null ? this.stringAsset.text : this.text;
    }
    set
    {
      if ((UnityEngine.Object) this.textTable != (UnityEngine.Object) null || (UnityEngine.Object) this.stringAsset != (UnityEngine.Object) null)
        return;
      this.text = value;
    }
  }

  public override string ToString() => this.value;

  public StringField()
  {
    this.text = string.Empty;
    this.stringAsset = (StringAsset) null;
    this.textTable = (TextTable) null;
    this.textTableFieldID = 0;
  }

  public StringField(string text)
  {
    this.text = text;
    this.stringAsset = (StringAsset) null;
    this.textTable = (TextTable) null;
    this.textTableFieldID = 0;
  }

  public StringField(StringAsset stringAsset)
  {
    this.text = string.Empty;
    this.stringAsset = stringAsset;
    this.textTable = (TextTable) null;
    this.textTableFieldID = 0;
  }

  public StringField(TextTable textTable, int fieldID)
  {
    this.text = string.Empty;
    this.stringAsset = (StringAsset) null;
    this.textTable = textTable;
    this.textTableFieldID = fieldID;
  }

  public StringField(StringField source)
  {
    this.text = string.Empty;
    this.stringAsset = (StringAsset) null;
    this.textTable = (TextTable) null;
    this.textTableFieldID = 0;
    if (source == null)
      return;
    if (!string.IsNullOrEmpty(source.text))
      this.text = source.text;
    else if ((UnityEngine.Object) source.stringAsset != (UnityEngine.Object) null)
    {
      this.stringAsset = source.stringAsset;
    }
    else
    {
      if (!((UnityEngine.Object) source.textTable != (UnityEngine.Object) null))
        return;
      this.textTable = source.textTable;
      this.textTableFieldID = source.textTableFieldID;
    }
  }

  public override bool Equals(object obj)
  {
    switch (obj)
    {
      case StringField _:
        return string.Equals(this.value, (obj as StringField).value);
      case StringAsset _:
        return string.Equals(this.value, (obj as StringAsset).text);
      case string _:
        return string.Equals(this.value, obj as string);
      default:
        return base.Equals(obj);
    }
  }

  public override int GetHashCode() => this.value.GetHashCode();

  public static bool IsNullOrEmpty(StringField stringField)
  {
    return stringField == null || string.IsNullOrEmpty(stringField.value);
  }

  public static string GetStringValue(StringField stringField)
  {
    return stringField != null ? stringField.value : string.Empty;
  }
}
