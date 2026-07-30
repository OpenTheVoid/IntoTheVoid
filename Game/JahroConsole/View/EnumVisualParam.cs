// Decompiled with JetBrains decompiler
// Type: JahroConsole.View.EnumVisualParam
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace JahroConsole.View;

internal class EnumVisualParam : BaseVisualParam
{
  public Dropdown Dropdown;
  public InputField InputField;
  private string[] _enumNames;
  private string[] _filterEnumNames;
  private System.Type _enumType;
  private object _defaultParam;
  private readonly Dictionary<string, string> _enumTextCache = new Dictionary<string, string>();

  public override void Init(string paramName, object defaultParam)
  {
    base.Init(paramName, defaultParam);
    this._defaultParam = defaultParam;
    if (this._defaultParam != null)
      this.Dropdown.value = Array.IndexOf<string>(this._enumNames, this._defaultParam.ToString());
    this._enumTextCache.Clear();
  }

  private void OnEnable()
  {
    this.InputField.onEndEdit.AddListener(new UnityAction<string>(this.OnInputFieldEndEdit));
  }

  private void OnDisable()
  {
    this.InputField.onEndEdit.RemoveListener(new UnityAction<string>(this.OnInputFieldEndEdit));
  }

  private void OnInputFieldEndEdit(string content)
  {
    if (!string.IsNullOrEmpty(content))
      this.SetEnumOptions(this._enumType, content);
    else
      this.SetEnumOptions(this._enumType);
  }

  public void SetEnumOptions(System.Type type)
  {
    this._enumType = type;
    this._enumNames = Enum.GetNames(type);
    if (Singleton<LanguageManager>.instance != null)
    {
      int length = this._enumNames.Length;
      List<string> options = new List<string>(length);
      List<string> stringList = new List<string>(length);
      for (int index = 0; index < length; ++index)
      {
        string enumName = this._enumNames[index];
        stringList.Add(enumName);
        string nameText;
        if (this.TryGetEnumText(enumName, out nameText))
          options.Add(nameText);
        else
          options.Add(enumName);
      }
      this._filterEnumNames = stringList.ToArray();
      this.Dropdown.ClearOptions();
      this.Dropdown.AddOptions(options);
    }
    else
    {
      this._filterEnumNames = this._enumNames;
      this.Dropdown.ClearOptions();
      this.Dropdown.AddOptions(new List<string>((IEnumerable<string>) this._enumNames));
    }
  }

  public void SetEnumOptions(System.Type type, string content)
  {
    this._enumType = type;
    this._enumNames = Enum.GetNames(type);
    int length = this._enumNames.Length;
    List<string> options = new List<string>(length);
    List<string> stringList = new List<string>(length);
    if (Singleton<LanguageManager>.instance != null)
    {
      for (int index = 0; index < length; ++index)
      {
        string enumName = this._enumNames[index];
        string nameText;
        string str = !this.TryGetEnumText(enumName, out nameText) ? enumName : nameText;
        if (str.Contains(content))
        {
          options.Add(str);
          stringList.Add(enumName);
        }
      }
    }
    else
    {
      for (int index = 0; index < this._enumNames.Length; ++index)
      {
        string enumName = this._enumNames[index];
        if (enumName.Contains(content))
        {
          options.Add(enumName);
          stringList.Add(enumName);
        }
      }
    }
    this._filterEnumNames = stringList.ToArray();
    this.Dropdown.ClearOptions();
    this.Dropdown.AddOptions(options);
  }

  public override object GetResult()
  {
    return Enum.Parse(this._enumType, this._filterEnumNames[this.Dropdown.value]);
  }

  private bool TryGetEnumText(string enumName, out string nameText)
  {
    if (this._enumTextCache.TryGetValue(enumName, out nameText))
      return !string.IsNullOrEmpty(nameText);
    nameText = LanguageManager.GetNameByKey(enumName);
    nameText = $"{nameText}_{enumName}";
    this._enumTextCache[enumName] = nameText;
    return !string.IsNullOrEmpty(nameText);
  }
}
