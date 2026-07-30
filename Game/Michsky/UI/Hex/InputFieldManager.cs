// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.InputFieldManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

#nullable disable
namespace Michsky.UI.Hex;

[RequireComponent(typeof (TMP_InputField))]
public class InputFieldManager : MonoBehaviour
{
  [Header("Resources")]
  public TMP_InputField inputText;
  public Animator inputFieldAnimator;
  [Header("Settings")]
  public bool processSubmit;
  public bool clearOnSubmit;
  [Header("Events")]
  public UnityEvent onSubmit;
  private float cachedStateLength = 0.25f;

  private void Awake()
  {
    if ((Object) this.inputText == (Object) null)
      this.inputText = this.gameObject.GetComponent<TMP_InputField>();
    if (this.clearOnSubmit)
      this.onSubmit.AddListener((UnityAction) (() => this.inputText.text = ""));
    this.inputText.onValueChanged.AddListener((UnityAction<string>) (_param1 => this.UpdateState()));
    this.inputText.onSelect.AddListener((UnityAction<string>) (_param1 => this.AnimateIn()));
    this.inputText.onEndEdit.AddListener((UnityAction<string>) (_param1 => this.AnimateOut()));
  }

  private void OnEnable()
  {
    if ((Object) this.inputText == (Object) null)
      return;
    if ((Object) this.inputFieldAnimator != (Object) null && this.gameObject.activeInHierarchy)
      this.StartCoroutine("DisableAnimator");
    this.inputText.ForceLabelUpdate();
    this.UpdateState();
  }

  private void Update()
  {
    if (!this.processSubmit || string.IsNullOrEmpty(this.inputText.text) || (Object) EventSystem.current.currentSelectedGameObject != (Object) this.inputText.gameObject || !Keyboard.current.enterKey.wasPressedThisFrame)
      return;
    this.onSubmit.Invoke();
  }

  public void AnimateIn()
  {
    if (!((Object) this.inputFieldAnimator != (Object) null) || !this.inputFieldAnimator.gameObject.activeInHierarchy)
      return;
    this.inputFieldAnimator.enabled = true;
    this.inputFieldAnimator.Play("In");
    this.StopCoroutine("DisableAnimator");
    this.StartCoroutine("DisableAnimator");
  }

  public void AnimateOut()
  {
    if (!((Object) this.inputFieldAnimator != (Object) null) || !this.inputFieldAnimator.gameObject.activeInHierarchy)
      return;
    this.inputFieldAnimator.enabled = true;
    if (this.inputText.text.Length == 0)
      this.inputFieldAnimator.Play("Out");
    this.StopCoroutine("DisableAnimator");
    this.StartCoroutine("DisableAnimator");
  }

  public void UpdateState()
  {
    if (this.inputText.text.Length == 0)
      this.AnimateOut();
    else
      this.AnimateIn();
  }

  public void InvokeSubmit() => this.onSubmit.Invoke();

  private IEnumerator DisableAnimator()
  {
    yield return (object) new WaitForSeconds(this.cachedStateLength);
    this.inputFieldAnimator.enabled = false;
  }
}
