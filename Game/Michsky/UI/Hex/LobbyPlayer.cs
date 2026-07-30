// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.LobbyPlayer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace Michsky.UI.Hex;

public class LobbyPlayer : MonoBehaviour
{
  public Sprite playerPicture;
  public string playerName = "Player";
  public string additionalText = "LVL. 50";
  public LobbyPlayer.ItemState currentState;
  [SerializeField]
  private GameObject emptyParent;
  [SerializeField]
  private GameObject readyParent;
  [SerializeField]
  private GameObject notReadyParent;
  [SerializeField]
  private GameObject playerIndicatorReady;
  [SerializeField]
  private GameObject playerIndicatorNotReady;
  [SerializeField]
  private Image pictureReadyImg;
  [SerializeField]
  private Image pictureNotReadyImg;
  [SerializeField]
  private TextMeshProUGUI nameReadyTMP;
  [SerializeField]
  private TextMeshProUGUI nameNotReadyTMP;
  [SerializeField]
  private TextMeshProUGUI adtReadyTMP;
  [SerializeField]
  private TextMeshProUGUI adtNotReadyTMP;
  public UnityEvent onEmpty;
  public UnityEvent onReady;
  public UnityEvent onUnready;

  private void OnEnable()
  {
    this.SetState(this.currentState);
    if (this.currentState == LobbyPlayer.ItemState.Empty)
      return;
    if (this.nameReadyTMP.text != this.playerName)
      this.SetPlayerName(this.playerName);
    if ((Object) this.pictureReadyImg.sprite != (Object) this.playerPicture)
      this.SetPlayerPicture(this.playerPicture);
    if (!(this.adtReadyTMP.text != this.additionalText))
      return;
    this.SetAdditionalText(this.additionalText);
  }

  public void SetPlayerName(string name)
  {
    this.playerName = name;
    if ((Object) this.nameReadyTMP != (Object) null)
      this.nameReadyTMP.text = this.playerName;
    if (!((Object) this.nameNotReadyTMP != (Object) null))
      return;
    this.nameNotReadyTMP.text = this.playerName;
  }

  public void SetPlayerPicture(Sprite pic)
  {
    this.playerPicture = pic;
    if ((Object) this.pictureReadyImg != (Object) null)
      this.pictureReadyImg.sprite = this.playerPicture;
    if (!((Object) this.pictureNotReadyImg != (Object) null))
      return;
    this.pictureNotReadyImg.sprite = this.playerPicture;
  }

  public void SetAdditionalText(string text)
  {
    this.additionalText = text;
    if (string.IsNullOrEmpty(this.additionalText))
      return;
    if ((Object) this.adtReadyTMP != (Object) null)
      this.adtReadyTMP.text = this.additionalText;
    if (!((Object) this.adtNotReadyTMP != (Object) null))
      return;
    this.adtNotReadyTMP.text = this.additionalText;
  }

  public void SetState(LobbyPlayer.ItemState state)
  {
    this.currentState = state;
    switch (state)
    {
      case LobbyPlayer.ItemState.Empty:
        this.emptyParent.SetActive(true);
        this.readyParent.SetActive(false);
        this.notReadyParent.SetActive(false);
        this.onEmpty.Invoke();
        break;
      case LobbyPlayer.ItemState.Ready:
        this.emptyParent.SetActive(false);
        this.readyParent.SetActive(true);
        this.notReadyParent.SetActive(false);
        this.onReady.Invoke();
        break;
      case LobbyPlayer.ItemState.NotReady:
        this.emptyParent.SetActive(false);
        this.readyParent.SetActive(false);
        this.notReadyParent.SetActive(true);
        this.onUnready.Invoke();
        break;
    }
  }

  public void SetEmpty() => this.SetState(LobbyPlayer.ItemState.Empty);

  public void SetReady() => this.SetState(LobbyPlayer.ItemState.Ready);

  public void SetNotReady() => this.SetState(LobbyPlayer.ItemState.NotReady);

  public enum ItemState
  {
    Empty,
    Ready,
    NotReady,
  }
}
