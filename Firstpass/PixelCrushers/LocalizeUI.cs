// Decompiled with JetBrains decompiler
// Type: PixelCrushers.LocalizeUI
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace PixelCrushers;

[AddComponentMenu("")]
public class LocalizeUI : MonoBehaviour
{
  [Tooltip("Overrides the global text table.")]
  [SerializeField]
  private TextTable m_textTable;
  [Tooltip("(Optional) If assigned, use this instead of the UI element's text's value as the field lookup value.")]
  [SerializeField]
  private string m_fieldName = string.Empty;
  private bool m_started;
  private List<string> m_fieldNames = new List<string>();
  private Text m_text;
  private Dropdown m_dropdown;

  public TextTable textTable
  {
    get
    {
      if ((UnityEngine.Object) this.m_textTable != (UnityEngine.Object) null)
        return this.m_textTable;
      return !((UnityEngine.Object) UILocalizationManager.instance.textTable != (UnityEngine.Object) null) ? GlobalTextTable.textTable : UILocalizationManager.instance.textTable;
    }
    set => this.m_textTable = value;
  }

  public string fieldName
  {
    get => !string.IsNullOrEmpty(this.m_fieldName) ? this.m_fieldName : (string) null;
    set => this.m_fieldName = value;
  }

  protected bool started
  {
    get => this.m_started;
    private set => this.m_started = value;
  }

  protected List<string> fieldNames
  {
    get => this.m_fieldNames;
    set => this.m_fieldNames = value;
  }

  public Text text
  {
    get => this.m_text;
    set => this.m_text = value;
  }

  public Dropdown dropdown
  {
    get => this.m_dropdown;
    set => this.m_dropdown = value;
  }

  protected virtual void Start()
  {
    this.started = true;
    this.UpdateText();
  }

  protected virtual void OnEnable() => this.UpdateText();

  public virtual void UpdateText()
  {
    if (!this.started)
      return;
    TextTable textTable = this.textTable;
    string currentLanguage = UILocalizationManager.instance.currentLanguage;
    if ((UnityEngine.Object) textTable == (UnityEngine.Object) null)
      Debug.LogWarning((object) $"No localized text table is assigned to {this.name} or a UI Localized Manager component.", (UnityEngine.Object) this);
    else if (!textTable.HasLanguage(currentLanguage))
    {
      Debug.LogWarning((object) $"Text table {textTable.name} does not have a language '{currentLanguage}'.", (UnityEngine.Object) textTable);
    }
    else
    {
      if ((UnityEngine.Object) this.text == (UnityEngine.Object) null && (UnityEngine.Object) this.dropdown == (UnityEngine.Object) null)
      {
        this.text = this.GetComponent<Text>();
        this.dropdown = this.GetComponent<Dropdown>();
      }
      if (((UnityEngine.Object) this.text != (UnityEngine.Object) null ? 1 : ((UnityEngine.Object) this.dropdown != (UnityEngine.Object) null ? 1 : 0)) == 0)
      {
        Debug.LogWarning((object) $"Localize UI didn't find a localizable UI component on {this.name}.", (UnityEngine.Object) this);
      }
      else
      {
        if (string.IsNullOrEmpty(this.fieldName))
          this.fieldName = (UnityEngine.Object) this.text != (UnityEngine.Object) null ? this.text.text : string.Empty;
        if (this.fieldNames.Count == 0 && (UnityEngine.Object) this.dropdown != (UnityEngine.Object) null)
          this.dropdown.options.ForEach((Action<Dropdown.OptionData>) (opt => this.fieldNames.Add(opt.text)));
        if ((UnityEngine.Object) this.text != (UnityEngine.Object) null)
        {
          if (!textTable.HasField(this.fieldName))
            Debug.LogWarning((object) $"Text table {textTable.name} does not have a field '{this.fieldName}'.", (UnityEngine.Object) textTable);
          else
            this.text.text = this.GetLocalizedText(this.fieldName);
        }
        if (!((UnityEngine.Object) this.dropdown != (UnityEngine.Object) null))
          return;
        for (int index = 0; index < this.dropdown.options.Count; ++index)
        {
          if (index < this.fieldNames.Count)
            this.dropdown.options[index].text = this.GetLocalizedText(this.fieldNames[index]);
        }
        this.dropdown.captionText.text = this.GetLocalizedText(this.fieldNames[this.dropdown.value]);
      }
    }
  }

  protected virtual string GetLocalizedText(string fieldName)
  {
    return !((UnityEngine.Object) this.textTable != (UnityEngine.Object) null) || !this.textTable.HasField(fieldName) ? GlobalTextTable.Lookup(fieldName) : this.textTable.GetFieldTextForLanguage(fieldName, GlobalTextTable.currentLanguage);
  }

  public virtual void SetFieldName(string newFieldName = "")
  {
    if ((UnityEngine.Object) this.text == (UnityEngine.Object) null)
      this.text = this.GetComponent<Text>();
    this.fieldName = !string.IsNullOrEmpty(newFieldName) || !((UnityEngine.Object) this.text != (UnityEngine.Object) null) ? newFieldName : this.text.text;
  }

  public virtual void UpdateDropdownOptions()
  {
    this.fieldNames.Clear();
    this.UpdateText();
  }
}
