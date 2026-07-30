// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.PauseMenuManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

#nullable disable
namespace Michsky.UI.Hex;

public class PauseMenuManager : MonoBehaviour
{
  public GameObject pauseMenuCanvas;
  [SerializeField]
  private ButtonManager continueButton;
  [SerializeField]
  private PanelManager panelManager;
  [SerializeField]
  private ImageFading background;
  [SerializeField]
  private bool setTimeScale = true;
  [Range(0.0f, 1f)]
  public float inputBlockDuration = 0.2f;
  public CursorLockMode menuCursorState;
  public CursorLockMode gameCursorState = CursorLockMode.Locked;
  public PauseMenuManager.CursorVisibility menuCursorVisibility = PauseMenuManager.CursorVisibility.Visible;
  public PauseMenuManager.CursorVisibility gameCursorVisibility;
  [SerializeField]
  private InputAction hotkey;
  public UnityEvent onOpen = new UnityEvent();
  public UnityEvent onClose = new UnityEvent();
  private bool isOn;
  private bool allowClosing = true;
  private float disableAfter = 0.6f;

  private void Awake()
  {
    if ((Object) this.pauseMenuCanvas == (Object) null)
    {
      Debug.LogError((object) "<b>[Pause Menu Manager]</b> Pause Menu Canvas is missing!", (Object) this);
      this.enabled = false;
    }
    else
      this.pauseMenuCanvas.SetActive(true);
  }

  private void Start()
  {
    if ((Object) this.panelManager != (Object) null)
      this.disableAfter = HexUIInternalTools.GetAnimatorClipLength(this.panelManager.panels[this.panelManager.currentPanelIndex].panelObject, "MainPanel_OutBottom");
    if ((Object) this.continueButton != (Object) null)
      this.continueButton.onClick.AddListener(new UnityAction(this.ClosePauseMenu));
    this.pauseMenuCanvas.SetActive(false);
    this.hotkey.Enable();
  }

  private void Update()
  {
    if (!this.hotkey.triggered)
      return;
    this.AnimatePauseMenu();
  }

  public void AnimatePauseMenu()
  {
    if (!this.isOn)
      this.OpenPauseMenu();
    else
      this.ClosePauseMenu();
  }

  public void OpenPauseMenu()
  {
    if (this.isOn)
      return;
    if (this.setTimeScale)
      Time.timeScale = 0.0f;
    if ((double) this.inputBlockDuration > 0.0)
    {
      this.AllowClosing(false);
      this.StopCoroutine("InputBlockProcess");
      this.StartCoroutine("InputBlockProcess");
    }
    this.StopCoroutine("DisablePauseCanvas");
    this.isOn = true;
    this.onOpen.Invoke();
    this.pauseMenuCanvas.SetActive(false);
    this.pauseMenuCanvas.SetActive(true);
    this.FadeInBackground();
    Cursor.lockState = this.menuCursorState;
    if (this.menuCursorVisibility == PauseMenuManager.CursorVisibility.Visible)
      Cursor.visible = true;
    else if (this.menuCursorVisibility != PauseMenuManager.CursorVisibility.Default)
      Cursor.visible = false;
    if (!((Object) this.continueButton != (Object) null) || Gamepad.current == null)
      return;
    EventSystem.current.SetSelectedGameObject((GameObject) null);
    EventSystem.current.SetSelectedGameObject(this.continueButton.gameObject);
  }

  public void ClosePauseMenu()
  {
    if (!this.isOn || !this.allowClosing)
      return;
    if (this.setTimeScale)
      Time.timeScale = 1f;
    if ((Object) this.panelManager != (Object) null)
      this.panelManager.HideCurrentPanel();
    this.StopCoroutine("DisablePauseCanvas");
    this.StartCoroutine("DisablePauseCanvas");
    if (this.gameCursorVisibility == PauseMenuManager.CursorVisibility.Visible)
      Cursor.visible = true;
    else if (this.gameCursorVisibility != PauseMenuManager.CursorVisibility.Default)
      Cursor.visible = false;
    this.isOn = false;
    this.onClose.Invoke();
    this.FadeOutBackground();
    Cursor.lockState = this.gameCursorState;
  }

  public void FadeInBackground()
  {
    if ((Object) this.background == (Object) null)
      return;
    this.background.FadeIn();
  }

  public void FadeOutBackground()
  {
    if ((Object) this.background == (Object) null)
      return;
    this.background.FadeOut();
  }

  public void AllowClosing(bool value) => this.allowClosing = value;

  private IEnumerator DisablePauseCanvas()
  {
    yield return (object) new WaitForSecondsRealtime(this.disableAfter);
    this.pauseMenuCanvas.SetActive(false);
  }

  private IEnumerator InputBlockProcess()
  {
    yield return (object) new WaitForSecondsRealtime(this.inputBlockDuration);
    this.AllowClosing(true);
  }

  public enum CursorVisibility
  {
    Default,
    Invisible,
    Visible,
  }
}
