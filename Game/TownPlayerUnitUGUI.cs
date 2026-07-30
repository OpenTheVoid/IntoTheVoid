// Decompiled with JetBrains decompiler
// Type: TownPlayerUnitUGUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TMPro;
using TPS.Lua;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class TownPlayerUnitUGUI : MonoBehaviour
{
  private CharacterUnit m_PlayerUnit;
  private RectTransform _rectTransform;
  private CanvasGroup _canvasGroup;
  private TextMeshProUGUI _textGuild;
  private TextMeshProUGUI _textName;

  public void Init(CharacterUnit mPlayerUnit)
  {
    this.m_PlayerUnit = mPlayerUnit;
    this._rectTransform = this.transform.Find("Root").GetComponent<RectTransform>();
    this._canvasGroup = this.transform.Find("Root").GetComponent<CanvasGroup>();
    this._textGuild = this.transform.Find("Root/textGuild").GetComponent<TextMeshProUGUI>();
    this._textName = this.transform.Find("Root/textName").GetComponent<TextMeshProUGUI>();
    this.ChangeInfo();
    this.SetShowAlpha(0.0f, 1f);
  }

  public void OnDestroy()
  {
  }

  public void SetShowAlpha(float alpha, float scale)
  {
    this._canvasGroup.alpha = alpha;
    if ((double) alpha == 0.0)
      return;
    this._rectTransform.localScale = Vector3.one * scale;
  }

  public void ChangeInfo()
  {
    ItemData itemDataByCharacter = Singleton<LevelManager>.instance.GetCharaItemDataByCharacter((BeUnit) this.m_PlayerUnit);
    if (itemDataByCharacter == null)
      return;
    this._textGuild.text = itemDataByCharacter.GuildName.StringIsNull() ? "" : $"[{itemDataByCharacter.GuildName}]";
    string friendNote = GameEntry.Lua.GetFriendNote(itemDataByCharacter.NetworkedId);
    if (friendNote != null)
      this._textName.text = friendNote;
    else
      this._textName.text = itemDataByCharacter.PlayerName.StringIsNull() ? "玩家名字不存在" : itemDataByCharacter.PlayerName;
  }
}
