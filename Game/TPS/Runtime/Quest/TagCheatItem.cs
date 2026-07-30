// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.TagCheatItem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TMPro;
using TPSData;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace TPS.RunTime.Quest;

public class TagCheatItem : MonoBehaviour
{
  [SerializeField]
  private TextMeshProUGUI TagValueText;
  [SerializeField]
  private TextMeshProUGUI TagNameText;
  [SerializeField]
  private TMP_InputField TagInputField;
  [SerializeField]
  private Button SetButton;
  private KeyValuePair<string, int> _tagPair;

  private void Awake() => this.SetButton.onClick.AddListener(new UnityAction(this.SetTagValue));

  public void Init(KeyValuePair<string, int> tagPair)
  {
    this._tagPair = tagPair;
    this.TagNameText.text = tagPair.Key;
    this.TagValueText.text = tagPair.Value.ToString();
  }

  protected virtual void RefreshUI()
  {
  }

  public virtual string GetTagName() => this._tagPair.Key;

  protected virtual void SetTagValue()
  {
    int result;
    if (!int.TryParse(this.TagInputField.text, out result))
      return;
    TagHandle.ChangeTag(this._tagPair.Key, result, ActionTag.UpdateSynchronizeTag);
    this.TagValueText.text = result.ToString();
  }
}
