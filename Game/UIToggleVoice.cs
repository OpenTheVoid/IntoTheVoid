// Decompiled with JetBrains decompiler
// Type: UIToggleVoice
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using TPS.UI;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
public class UIToggleVoice : MonoBehaviour
{
  private UIToggleSwitch _mToggle;
  [SerializeField]
  private int _resID;

  private void Start()
  {
    this._mToggle = this.transform.GetComponent<UIToggleSwitch>();
    if (!((Object) this._mToggle != (Object) null))
      return;
    this._mToggle.onValueChanged.AddListener(new UnityAction<bool>(this.PlayToggleVoice));
  }

  private void PlayToggleVoice(bool isActive)
  {
    if (!isActive || Singleton<AudioManager>.instance == null)
      return;
    Singleton<AudioManager>.instance.PlayVoice(this._resID);
  }
}
