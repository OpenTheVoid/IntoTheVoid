// Decompiled with JetBrains decompiler
// Type: UIInteractVoice
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TMPro;
using TPS.RunTime;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
[DisallowMultipleComponent]
public class UIInteractVoice : 
  MonoBehaviour,
  IPointerEnterHandler,
  IEventSystemHandler,
  IPointerExitHandler
{
  [SerializeField]
  private int soundResID;
  [SerializeField]
  private int onHoveResID;
  [SerializeField]
  private int onLeaveResID;
  [SerializeField]
  private bool requireInteractable = true;
  [SerializeField]
  private UIInteractVoice.UIInteractType interactType;
  [SerializeField]
  private Button buttonRef;
  [SerializeField]
  private Toggle toggleRef;
  [SerializeField]
  private InputField inputRef;
  [SerializeField]
  private TMP_InputField tmpInputRef;
  [SerializeField]
  private Dropdown dropdownRef;
  [SerializeField]
  private TMP_Dropdown tmpDropdownRef;
  private Button _btn;
  private Toggle _toggle;
  private InputField _input;
  private TMP_InputField _tmpInput;
  private Dropdown _dropdown;
  private TMP_Dropdown _tmpDropdown;

  private void Start() => this.CacheRefs();

  private void OnEnable() => this.RegisterUIEvents();

  private void OnDisable() => this.UnregisterUIEvents();

  public void OnPointerEnter(PointerEventData eventData) => this.PlaySoundByResID(this.onHoveResID);

  public void OnPointerExit(PointerEventData eventData) => this.PlaySoundByResID(this.onLeaveResID);

  public void PlayClickVoice()
  {
    if (this.requireInteractable && !this.IsInteractable())
      return;
    this.PlaySoundByResID(this.soundResID);
  }

  private void CacheRefs()
  {
    if (this.ShouldHandle(UIInteractVoice.UIInteractType.Button))
      this._btn = (Object) this.buttonRef != (Object) null ? this.buttonRef : this.GetComponent<Button>();
    if (this.ShouldHandle(UIInteractVoice.UIInteractType.Toggle))
      this._toggle = (Object) this.toggleRef != (Object) null ? this.toggleRef : this.GetComponent<Toggle>();
    if (this.ShouldHandle(UIInteractVoice.UIInteractType.InputField))
      this._input = (Object) this.inputRef != (Object) null ? this.inputRef : this.GetComponent<InputField>();
    if (this.ShouldHandle(UIInteractVoice.UIInteractType.TMP_InputField))
      this._tmpInput = (Object) this._tmpInput != (Object) null ? this._tmpInput : this.GetComponent<TMP_InputField>();
    if (this.ShouldHandle(UIInteractVoice.UIInteractType.Dropdown))
      this._dropdown = (Object) this.dropdownRef != (Object) null ? this.dropdownRef : this.GetComponent<Dropdown>();
    if (!this.ShouldHandle(UIInteractVoice.UIInteractType.TMP_Dropdown))
      return;
    this._tmpDropdown = (Object) this._tmpDropdown != (Object) null ? this._tmpDropdown : this.GetComponent<TMP_Dropdown>();
  }

  private void RegisterUIEvents()
  {
    if ((Object) this._btn != (Object) null && this.ShouldHandle(UIInteractVoice.UIInteractType.Button))
      this._btn.onClick.AddListener(new UnityAction(this.OnButtonClick));
    if ((Object) this._toggle != (Object) null && this.ShouldHandle(UIInteractVoice.UIInteractType.Toggle))
      this._toggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnToggleValueChanged));
    if ((Object) this._dropdown != (Object) null && this.ShouldHandle(UIInteractVoice.UIInteractType.Dropdown))
      this._dropdown.onValueChanged.AddListener(new UnityAction<int>(this.OnDropdownValueChanged));
    if ((Object) this._input != (Object) null && this.ShouldHandle(UIInteractVoice.UIInteractType.InputField))
      this._input.onEndEdit.AddListener(new UnityAction<string>(this.OnInputEndEdit));
    if ((Object) this._tmpInput != (Object) null && this.ShouldHandle(UIInteractVoice.UIInteractType.TMP_InputField))
    {
      this._tmpInput.onSelect.AddListener(new UnityAction<string>(this.OnTmpInputSelect));
      this._tmpInput.onSubmit.AddListener(new UnityAction<string>(this.OnTmpInputSubmit));
      this._tmpInput.onDeselect.AddListener(new UnityAction<string>(this.OnTmpInputDeselect));
    }
    if (!((Object) this._dropdown != (Object) null) || !this.ShouldHandle(UIInteractVoice.UIInteractType.TMP_Dropdown))
      return;
    this._dropdown.onValueChanged.AddListener(new UnityAction<int>(this.OnDropdownValueChanged));
  }

  private void UnregisterUIEvents()
  {
    if ((Object) this._btn != (Object) null)
      this._btn.onClick.RemoveListener(new UnityAction(this.OnButtonClick));
    if ((Object) this._toggle != (Object) null)
      this._toggle.onValueChanged.RemoveListener(new UnityAction<bool>(this.OnToggleValueChanged));
    if ((Object) this._dropdown != (Object) null)
      this._dropdown.onValueChanged.RemoveListener(new UnityAction<int>(this.OnDropdownValueChanged));
    if ((Object) this._tmpDropdown != (Object) null)
      this._tmpDropdown.onValueChanged.RemoveListener(new UnityAction<int>(this.OnDropdownValueChanged));
    if ((Object) this._input != (Object) null)
      this._input.onEndEdit.RemoveListener(new UnityAction<string>(this.OnInputEndEdit));
    if (!((Object) this._tmpInput != (Object) null))
      return;
    this._tmpInput.onSelect.RemoveListener(new UnityAction<string>(this.OnTmpInputSelect));
    this._tmpInput.onSubmit.RemoveListener(new UnityAction<string>(this.OnTmpInputSubmit));
    this._tmpInput.onDeselect.RemoveListener(new UnityAction<string>(this.OnTmpInputDeselect));
  }

  private void OnButtonClick() => this.PlayClickVoice();

  private void OnToggleValueChanged(bool _) => this.PlayClickVoice();

  private void OnDropdownValueChanged(int _) => this.PlayClickVoice();

  private void OnInputEndEdit(string _) => this.PlayClickVoice();

  private void OnTmpInputSelect(string _) => this.PlayClickVoice();

  private void OnTmpInputSubmit(string _) => this.PlayClickVoice();

  private void OnTmpInputDeselect(string _) => this.PlaySoundByResID(this.onLeaveResID);

  private bool IsInteractable()
  {
    if ((Object) this._btn != (Object) null)
      return this._btn.interactable;
    if ((Object) this._toggle != (Object) null)
      return this._toggle.interactable;
    if ((Object) this._dropdown != (Object) null)
      return this._dropdown.interactable;
    if ((Object) this._input != (Object) null)
      return this._input.interactable;
    return !((Object) this._tmpInput != (Object) null) || this._tmpInput.interactable;
  }

  private void PlaySoundByResID(int resID)
  {
    if (resID <= 0 || !Singleton<AudioManager>.HasInstance())
      return;
    Singleton<AudioManager>.instance.PlayVoice(resID);
  }

  private bool ShouldHandle(UIInteractVoice.UIInteractType type) => this.interactType == type;

  private enum UIInteractType
  {
    Button,
    Toggle,
    Dropdown,
    TMP_Dropdown,
    InputField,
    TMP_InputField,
  }
}
