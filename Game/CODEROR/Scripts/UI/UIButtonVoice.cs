// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.UI.UIButtonVoice
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

#nullable disable
namespace CODEROR.Scripts.UI;

[DisallowMultipleComponent]
public class UIButtonVoice : 
  MonoBehaviour,
  IPointerEnterHandler,
  IEventSystemHandler,
  IPointerExitHandler
{
  [FormerlySerializedAs("_soundResID")]
  [SerializeField]
  private int soundResID;
  [SerializeField]
  private int onHoveResID;
  [SerializeField]
  private int onLeaveResID;
  private Button _selfBtn;

  private void Start()
  {
    this._selfBtn = this.GetComponent<Button>();
    if (!((Object) this._selfBtn != (Object) null))
      return;
    this._selfBtn.onClick.AddListener(new UnityAction(this.PlayClickVoice));
  }

  public void PlayClickVoice() => this.PlaySoundByResID(this.soundResID);

  public void OnPointerEnter(PointerEventData eventData) => this.PlaySoundByResID(this.onHoveResID);

  public void OnPointerExit(PointerEventData eventData) => this.PlaySoundByResID(this.onLeaveResID);

  private void PlaySoundByResID(int resID)
  {
    if (resID <= 0 || !Singleton<AudioManager>.HasInstance())
      return;
    Singleton<AudioManager>.instance.PlayVoice(resID);
  }
}
