// Decompiled with JetBrains decompiler
// Type: PixelCrushers.TextTable
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace PixelCrushers;

public class TextTable : ScriptableObject, ISerializationCallbackReceiver
{
  private static int s_currentLanguageID = 0;
  private static bool m_useDefaultLanguageForBlankTranslations = true;
  private Dictionary<string, int> m_languages = new Dictionary<string, int>();
  private Dictionary<int, TextTableField> m_fields = new Dictionary<int, TextTableField>();
  [SerializeField]
  private List<string> m_languageKeys = new List<string>();
  [SerializeField]
  private List<int> m_languageValues = new List<int>();
  [SerializeField]
  private List<int> m_fieldKeys = new List<int>();
  [SerializeField]
  private List<TextTableField> m_fieldValues = new List<TextTableField>();
  [SerializeField]
  private int m_nextLanguageID;
  [SerializeField]
  private int m_nextFieldID = 1;

  public static bool useDefaultLanguageForBlankTranslations
  {
    get => TextTable.m_useDefaultLanguageForBlankTranslations;
    set => TextTable.m_useDefaultLanguageForBlankTranslations = value;
  }

  public static int currentLanguageID
  {
    get => TextTable.s_currentLanguageID;
    set => TextTable.s_currentLanguageID = value;
  }

  public Dictionary<string, int> languages
  {
    get => this.m_languages;
    set => this.m_languages = value;
  }

  public Dictionary<int, TextTableField> fields
  {
    get => this.m_fields;
    set => this.m_fields = value;
  }

  public int nextLanguageID => this.m_nextLanguageID;

  public int nextFieldID => this.m_nextFieldID;

  public void OnBeforeSerialize()
  {
    this.m_languageKeys.Clear();
    this.m_languageValues.Clear();
    foreach (KeyValuePair<string, int> language in this.languages)
    {
      this.m_languageKeys.Add(language.Key);
      this.m_languageValues.Add(language.Value);
    }
    this.m_fieldKeys.Clear();
    this.m_fieldValues.Clear();
    foreach (KeyValuePair<int, TextTableField> field in this.fields)
    {
      this.m_fieldKeys.Add(field.Key);
      this.m_fieldValues.Add(field.Value);
    }
  }

  public void OnAfterDeserialize()
  {
    this.languages = new Dictionary<string, int>();
    for (int index = 0; index != Math.Min(this.m_languageKeys.Count, this.m_languageValues.Count); ++index)
      this.languages.Add(this.m_languageKeys[index], this.m_languageValues[index]);
    this.fields = new Dictionary<int, TextTableField>();
    for (int index = 0; index != Math.Min(this.m_fieldKeys.Count, this.m_fieldValues.Count); ++index)
      this.fields.Add(this.m_fieldKeys[index], this.m_fieldValues[index]);
  }

  public bool HasLanguage(string languageName)
  {
    return string.IsNullOrEmpty(languageName) || this.languages.ContainsKey(languageName);
  }

  public bool HasLanguage(int languageID)
  {
    return languageID == 0 || this.languages.ContainsValue(languageID);
  }

  public string GetLanguageName(int languageID)
  {
    Dictionary<string, int>.Enumerator enumerator = this.languages.GetEnumerator();
    while (enumerator.MoveNext())
    {
      KeyValuePair<string, int> current = enumerator.Current;
      if (current.Value == languageID)
      {
        current = enumerator.Current;
        return current.Key;
      }
    }
    return string.Empty;
  }

  public int GetLanguageID(string languageName)
  {
    return !this.languages.ContainsKey(languageName) ? 0 : this.languages[languageName];
  }

  public string[] GetLanguageNames()
  {
    string[] array = new string[this.languages.Count];
    this.languages.Keys.CopyTo(array, 0);
    return array;
  }

  public int[] GetLanguageIDs()
  {
    int[] array = new int[this.languages.Count];
    this.languages.Values.CopyTo(array, 0);
    return array;
  }

  public void AddLanguage(string languageName)
  {
    if (this.languages.ContainsKey(languageName))
      return;
    this.languages.Add(languageName, this.m_nextLanguageID++);
  }

  public void RemoveLanguage(string languageName)
  {
    if (!this.languages.ContainsKey(languageName))
      return;
    this.RemoveLanguageFromFields(this.languages[languageName]);
    this.languages.Remove(languageName);
  }

  public void RemoveLanguage(int languageID)
  {
    this.RemoveLanguage(this.GetLanguageName(languageID));
  }

  public void RemoveAll()
  {
    this.fields.Clear();
    this.languages.Clear();
    this.languages.Add("Default", 0);
    this.m_nextLanguageID = 1;
    this.m_nextFieldID = 1;
    this.OnBeforeSerialize();
  }

  public void SortLanguages()
  {
    if (this.m_languageKeys.Count == 0)
      return;
    string languageKey = this.m_languageKeys[0];
    this.m_languageKeys.RemoveAt(0);
    int languageValue = this.m_languageValues[0];
    this.m_languageValues.RemoveAt(0);
    List<TextTable.LanguageKeyValuePair> languageKeyValuePairList = new List<TextTable.LanguageKeyValuePair>();
    for (int index = 0; index < this.m_languageKeys.Count; ++index)
      languageKeyValuePairList.Add(new TextTable.LanguageKeyValuePair(this.m_languageKeys[index], this.m_languageValues[index]));
    languageKeyValuePairList.Sort((Comparison<TextTable.LanguageKeyValuePair>) ((a, b) => a.key.CompareTo(b.key)));
    this.m_languageKeys.Clear();
    this.m_languageValues.Clear();
    this.m_languageKeys.Add(languageKey);
    this.m_languageValues.Add(languageValue);
    for (int index = 0; index < languageKeyValuePairList.Count; ++index)
    {
      this.m_languageKeys.Add(languageKeyValuePairList[index].key);
      this.m_languageValues.Add(languageKeyValuePairList[index].value);
    }
    this.OnAfterDeserialize();
  }

  public bool HasField(int fieldID) => this.fields.ContainsKey(fieldID);

  public bool HasField(string fieldName) => this.GetField(fieldName) != null;

  public TextTableField GetField(int fieldID)
  {
    return !this.fields.ContainsKey(fieldID) ? (TextTableField) null : this.fields[fieldID];
  }

  public TextTableField GetField(string fieldName) => this.GetField(this.GetFieldID(fieldName));

  public int GetFieldID(string fieldName)
  {
    Dictionary<int, TextTableField>.Enumerator enumerator = this.fields.GetEnumerator();
    while (enumerator.MoveNext())
    {
      KeyValuePair<int, TextTableField> current = enumerator.Current;
      if (current.Value != null)
      {
        current = enumerator.Current;
        if (string.Equals(current.Value.fieldName, fieldName))
        {
          current = enumerator.Current;
          return current.Key;
        }
      }
    }
    return 0;
  }

  public string GetFieldName(int fieldID)
  {
    return !this.fields.ContainsKey(fieldID) ? string.Empty : this.fields[fieldID].fieldName;
  }

  public bool HasFieldTextForLanguage(int fieldID, int languageID)
  {
    TextTableField field = this.GetField(fieldID);
    return field != null && field.HasTextForLanguage(languageID);
  }

  public bool HasFieldTextForLanguage(int fieldID, string languageName)
  {
    return this.HasFieldTextForLanguage(fieldID, this.GetLanguageID(languageName));
  }

  public bool HasFieldTextForLanguage(string fieldName, int languageID)
  {
    return this.HasFieldTextForLanguage(this.GetFieldID(fieldName), languageID);
  }

  public bool HasFieldTextForLanguage(string fieldName, string languageName)
  {
    return this.HasFieldTextForLanguage(this.GetFieldID(fieldName), this.GetLanguageID(languageName));
  }

  public string GetFieldTextForLanguage(int fieldID, int languageID)
  {
    TextTableField field = this.GetField(fieldID);
    if (field == null)
      return this.GetFieldName(fieldID);
    if (field.HasTextForLanguage(languageID))
    {
      string fieldTextForLanguage = field.GetTextForLanguage(languageID).Replace("\\n", "\n");
      if (!string.IsNullOrEmpty(fieldTextForLanguage))
        return fieldTextForLanguage;
    }
    string textForLanguage = field.GetTextForLanguage(0);
    return (string.IsNullOrEmpty(textForLanguage) || !TextTable.useDefaultLanguageForBlankTranslations ? this.GetFieldName(fieldID) : textForLanguage).Replace("\\n", "\n");
  }

  public string GetFieldTextForLanguage(int fieldID, string languageName)
  {
    return this.GetFieldTextForLanguage(fieldID, this.GetLanguageID(languageName));
  }

  public string GetFieldTextForLanguage(string fieldName, int languageID)
  {
    TextTableField field = this.GetField(fieldName);
    if (field == null)
      return fieldName;
    if (field.HasTextForLanguage(languageID))
    {
      string fieldTextForLanguage = field.GetTextForLanguage(languageID).Replace("\\n", "\n");
      if (!string.IsNullOrEmpty(fieldTextForLanguage))
        return fieldTextForLanguage;
    }
    string textForLanguage = field.GetTextForLanguage(0);
    return (string.IsNullOrEmpty(textForLanguage) || !TextTable.useDefaultLanguageForBlankTranslations ? fieldName : textForLanguage).Replace("\\n", "\n");
  }

  public string GetFieldTextForLanguage(string fieldName, string languageName)
  {
    return this.GetFieldTextForLanguage(fieldName, this.GetLanguageID(languageName));
  }

  public string GetFieldText(int fieldID)
  {
    return this.GetFieldTextForLanguage(fieldID, TextTable.currentLanguageID);
  }

  public string GetFieldText(string fieldName)
  {
    return this.GetFieldTextForLanguage(fieldName, TextTable.currentLanguageID);
  }

  public int[] GetFieldIDs()
  {
    int[] array = new int[this.fields.Count];
    this.fields.Keys.CopyTo(array, 0);
    return array;
  }

  public string[] GetFieldNames()
  {
    string[] fieldNames = new string[this.fields.Count];
    int num = 0;
    Dictionary<int, TextTableField>.Enumerator enumerator = this.fields.GetEnumerator();
    while (enumerator.MoveNext())
      fieldNames[num++] = enumerator.Current.Value != null ? enumerator.Current.Value.fieldName : string.Empty;
    return fieldNames;
  }

  public void AddField(string fieldName)
  {
    if (this.HasField(fieldName))
      return;
    this.fields.Add(this.m_nextFieldID++, new TextTableField(fieldName));
  }

  public void SetFieldTextForLanguage(int fieldID, int languageID, string text)
  {
    if (!this.HasLanguage(languageID))
    {
      if (!Debug.isDebugBuild)
        return;
      Debug.LogWarning((object) $"TextTable.SetLanguageText({fieldID.ToString()}, {languageID.ToString()}, \"{text}\") failed: Language doesn't exist. Use Text Table Editor or AddLanguage() to add the language first.", (UnityEngine.Object) this);
    }
    else
    {
      TextTableField field = this.GetField(fieldID);
      if (field == null)
      {
        if (!Debug.isDebugBuild)
          return;
        Debug.LogWarning((object) $"TextTable.SetLanguageText({fieldID.ToString()}, {languageID.ToString()}, \"{text}\") failed: Field doesn't exist. Use Text Table Editor or AddField() to add the field first.", (UnityEngine.Object) this);
      }
      else
        field.SetTextForLanguage(languageID, text);
    }
  }

  public void SetFieldTextForLanguage(string fieldName, int languageID, string text)
  {
    this.SetFieldTextForLanguage(this.GetFieldID(fieldName), languageID, text);
  }

  public void SetFieldTextForLanguage(int fieldID, string languageName, string text)
  {
    this.SetFieldTextForLanguage(fieldID, this.GetLanguageID(languageName), text);
  }

  public void SetFieldTextForLanguage(string fieldName, string languageName, string text)
  {
    this.SetFieldTextForLanguage(this.GetFieldID(fieldName), this.GetLanguageID(languageName), text);
  }

  public void RemoveField(int fieldID) => this.fields.Remove(fieldID);

  public void RemoveField(string fieldName) => this.fields.Remove(this.GetFieldID(fieldName));

  private void RemoveLanguageFromFields(int languageID)
  {
    Dictionary<int, TextTableField>.Enumerator enumerator = this.fields.GetEnumerator();
    while (enumerator.MoveNext())
    {
      KeyValuePair<int, TextTableField> current = enumerator.Current;
      if (current.Value != null)
      {
        current = enumerator.Current;
        current.Value.RemoveLanguage(languageID);
      }
    }
  }

  public void RemoveAllFields()
  {
    this.fields.Clear();
    this.m_nextFieldID = 1;
    this.OnBeforeSerialize();
  }

  public void InsertField(int index, string fieldName)
  {
    if (this.HasField(fieldName))
      return;
    this.OnBeforeSerialize();
    int num = this.m_nextFieldID++;
    this.m_fieldKeys.Insert(index, num);
    this.m_fieldValues.Insert(index, new TextTableField(fieldName)
    {
      texts = {
        {
          0,
          string.Empty
        }
      }
    });
    this.OnAfterDeserialize();
  }

  public void SortFields()
  {
    List<TextTable.FieldKeyValuePair> fieldKeyValuePairList = new List<TextTable.FieldKeyValuePair>();
    for (int index = 0; index < this.m_fieldKeys.Count; ++index)
      fieldKeyValuePairList.Add(new TextTable.FieldKeyValuePair(this.m_fieldKeys[index], this.m_fieldValues[index]));
    fieldKeyValuePairList.Sort((Comparison<TextTable.FieldKeyValuePair>) ((a, b) => a.value.fieldName.CompareTo(b.value.fieldName)));
    this.m_fieldKeys.Clear();
    this.m_fieldValues.Clear();
    for (int index = 0; index < fieldKeyValuePairList.Count; ++index)
    {
      this.m_fieldKeys.Add(fieldKeyValuePairList[index].key);
      this.m_fieldValues.Add(fieldKeyValuePairList[index].value);
    }
    this.OnAfterDeserialize();
  }

  public void ReorderFields(List<string> order)
  {
    if (order == null)
      return;
    this.OnBeforeSerialize();
    List<int> intList = new List<int>();
    List<TextTableField> textTableFieldList = new List<TextTableField>();
    for (int i = 0; i < order.Count; i++)
    {
      int index = this.m_fieldValues.FindIndex((Predicate<TextTableField>) (x => string.Equals(x.fieldName, order[i])));
      if (index != -1)
      {
        intList.Add(this.m_fieldKeys[index]);
        textTableFieldList.Add(this.m_fieldValues[index]);
        this.m_fieldKeys.RemoveAt(index);
        this.m_fieldValues.RemoveAt(index);
      }
    }
    intList.AddRange((IEnumerable<int>) this.m_fieldKeys);
    textTableFieldList.AddRange((IEnumerable<TextTableField>) this.m_fieldValues);
    this.m_fieldKeys = intList;
    this.m_fieldValues = textTableFieldList;
    this.OnAfterDeserialize();
  }

  protected struct LanguageKeyValuePair(string key, int value)
  {
    public string key = key;
    public int value = value;
  }

  protected struct FieldKeyValuePair(int key, TextTableField value)
  {
    public int key = key;
    public TextTableField value = value;
  }
}
