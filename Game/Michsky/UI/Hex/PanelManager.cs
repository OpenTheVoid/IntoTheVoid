// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.PanelManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

#nullable disable
namespace Michsky.UI.Hex;

public class PanelManager : MonoBehaviour
{
  public List<PanelManager.PanelItem> panels = new List<PanelManager.PanelItem>();
  [SerializeField]
  private RectTransform indicator;
  [SerializeField]
  private HeaderTransition header;
  public int currentPanelIndex;
  private int currentButtonIndex;
  private int newPanelIndex;
  public bool cullPanels = true;
  [SerializeField]
  private bool initializeButtons = true;
  [SerializeField]
  private bool checkForPanelOrder = true;
  [SerializeField]
  private bool useCooldownForHotkeys;
  [SerializeField]
  private bool bypassAnimationOnEnable;
  [SerializeField]
  private PanelManager.UpdateMode updateMode = PanelManager.UpdateMode.UnscaledTime;
  [SerializeField]
  private PanelManager.PanelMode panelMode;
  [Range(0.75f, 2f)]
  public float animationSpeed = 1f;
  [SerializeField]
  private AnimationCurve indicatorCurve = new AnimationCurve(new Keyframe[2]
  {
    new Keyframe(0.0f, 0.0f),
    new Keyframe(1f, 1f)
  });
  [SerializeField]
  [Range(0.1f, 5f)]
  private float indicatorDuration = 0.5f;
  [SerializeField]
  private PanelManager.IndicatorMode indicatorMode;
  public PanelManager.PanelChangeCallback onPanelChanged;
  private Animator currentPanel;
  private Animator nextPanel;
  private PanelButton currentButton;
  private PanelButton nextButton;
  private string animSpeedKey = "AnimSpeed";
  private string panelFadeInScale = "In Scale";
  private string panelFadeOutScale = "Out Scale";
  private string panelFadeInBottom = "In Bottom";
  private string panelFadeOutBottom = "Out Bottom";
  private string panelFadeInTop = "In Top";
  private string panelFadeOutTop = "Out Top";
  private string verPanelFadeInLeft = "In Left";
  private string verPanelFadeOutLeft = "Out Left";
  private string verPanelFadeInRight = "In Right";
  private string verPanelFadeOutRight = "Out Right";
  private bool isInitialized;
  [HideInInspector]
  public float cachedStateLength = 1f;
  [HideInInspector]
  public int managerIndex;

  private void Awake()
  {
    if (this.panels.Count == 0)
      return;
    this.cachedStateLength = HexUIInternalTools.GetAnimatorClipLength(this.panels[this.currentPanelIndex].panelObject, "MainPanel_InLeft");
  }

  private void Start()
  {
    if (!((UnityEngine.Object) ControllerManager.instance != (UnityEngine.Object) null))
      return;
    this.managerIndex = ControllerManager.instance.panels.Count;
    ControllerManager.instance.panels.Add(this);
  }

  private void OnEnable()
  {
    if (!this.isInitialized)
      this.InitializePanels();
    if ((UnityEngine.Object) ControllerManager.instance != (UnityEngine.Object) null)
      ControllerManager.instance.currentManagerIndex = this.managerIndex;
    if (this.bypassAnimationOnEnable)
    {
      for (int index = 0; index < this.panels.Count; ++index)
      {
        if (!((UnityEngine.Object) this.panels[index].panelObject == (UnityEngine.Object) null))
        {
          if (this.currentPanelIndex == index)
          {
            this.panels[index].panelObject.gameObject.UIScaleActive(true);
            this.panels[index].panelObject.enabled = true;
            this.panels[index].panelObject.Play("Instant In");
          }
          else
            this.panels[index].panelObject.gameObject.UIScaleActive(false);
        }
      }
    }
    else if (this.isInitialized && !this.bypassAnimationOnEnable && (UnityEngine.Object) this.nextPanel == (UnityEngine.Object) null)
    {
      this.currentPanel.enabled = true;
      this.currentPanel.SetFloat(this.animSpeedKey, this.animationSpeed);
      if (this.panelMode == PanelManager.PanelMode.Horizontal)
        this.currentPanel.Play(this.verPanelFadeInRight);
      else if (this.panelMode == PanelManager.PanelMode.Vertical)
        this.currentPanel.Play(this.panelFadeInBottom);
      else if (this.panelMode == PanelManager.PanelMode.Scale)
        this.currentPanel.Play(this.panelFadeInScale);
      if ((UnityEngine.Object) this.currentButton != (UnityEngine.Object) null)
        this.currentButton.SetSelected(true);
    }
    else if (this.isInitialized && !this.bypassAnimationOnEnable && (UnityEngine.Object) this.nextPanel != (UnityEngine.Object) null)
    {
      this.nextPanel.enabled = true;
      this.nextPanel.SetFloat(this.animSpeedKey, this.animationSpeed);
      if (this.panelMode == PanelManager.PanelMode.Horizontal)
        this.nextPanel.Play(this.verPanelFadeInRight);
      else if (this.panelMode == PanelManager.PanelMode.Vertical)
        this.nextPanel.Play(this.panelFadeInBottom);
      else if (this.panelMode == PanelManager.PanelMode.Scale)
        this.nextPanel.Play(this.panelFadeInScale);
      if ((UnityEngine.Object) this.nextButton != (UnityEngine.Object) null)
        this.nextButton.SetSelected(true);
    }
    this.StopCoroutine("DisablePreviousPanel");
    this.StopCoroutine("DisableAnimators");
    this.StartCoroutine("DisableAnimators");
    this.StartCoroutine("InitIndicator");
  }

  public void InitializePanels()
  {
    if ((UnityEngine.Object) this.panels[this.currentPanelIndex].panelButton != (UnityEngine.Object) null)
    {
      this.currentButton = this.panels[this.currentPanelIndex].panelButton;
      this.currentButton.SetSelected(true);
    }
    this.currentPanel = this.panels[this.currentPanelIndex].panelObject;
    this.currentPanel.enabled = true;
    this.currentPanel.gameObject.UIScaleActive(true);
    this.currentPanel.SetFloat(this.animSpeedKey, this.animationSpeed);
    if (this.panelMode == PanelManager.PanelMode.Horizontal)
      this.currentPanel.Play(this.verPanelFadeInRight);
    else if (this.panelMode == PanelManager.PanelMode.Vertical)
      this.currentPanel.Play(this.panelFadeInBottom);
    else if (this.panelMode == PanelManager.PanelMode.Scale)
      this.currentPanel.Play(this.panelFadeInScale);
    this.onPanelChanged.Invoke(this.currentPanelIndex);
    for (int index = 0; index < this.panels.Count; ++index)
    {
      if (!((UnityEngine.Object) this.panels[index].panelObject == (UnityEngine.Object) null))
      {
        if (index != this.currentPanelIndex && this.cullPanels)
          this.panels[index].panelObject.gameObject.UIScaleActive(false);
        if (this.initializeButtons)
        {
          string tempName = this.panels[index].panelName;
          if ((UnityEngine.Object) this.panels[index].panelButton != (UnityEngine.Object) null)
            this.panels[index].panelButton.onClick.AddListener((UnityAction) (() => this.OpenPanel(tempName)));
          if ((UnityEngine.Object) this.panels[index].altPanelButton != (UnityEngine.Object) null)
            this.panels[index].altPanelButton.onClick.AddListener((UnityAction) (() => this.OpenPanel(tempName)));
        }
        if ((UnityEngine.Object) this.panels[index].hotkeyParent != (UnityEngine.Object) null)
        {
          this.panels[index].hotkeys = this.panels[index].hotkeyParent.GetComponentsInChildren<HotkeyEvent>();
          if (this.useCooldownForHotkeys)
          {
            foreach (HotkeyEvent hotkey in this.panels[index].hotkeys)
              hotkey.useCooldown = true;
          }
        }
      }
    }
    if ((UnityEngine.Object) this.indicator != (UnityEngine.Object) null && (UnityEngine.Object) this.panels[this.currentPanelIndex].panelButton == (UnityEngine.Object) null)
      this.indicator.sizeDelta = new Vector2(this.indicator.rect.width, 0.0f);
    else if ((UnityEngine.Object) this.indicator != (UnityEngine.Object) null)
    {
      this.indicator.transform.SetParent(this.panels[this.currentPanelIndex].panelButton.transform, true);
      this.indicator.anchoredPosition = new Vector2(0.0f, 0.0f);
      this.indicator.SetAsFirstSibling();
      if (this.indicatorMode == PanelManager.IndicatorMode.Horizontal)
      {
        this.indicator.pivot = new Vector2(0.5f, this.indicator.pivot.y);
        this.indicator.sizeDelta = new Vector2(this.panels[this.currentPanelIndex].panelButton.GetComponent<RectTransform>().sizeDelta.x, this.indicator.sizeDelta.y);
        this.indicator.anchorMin = new Vector2(0.5f, 0.0f);
        this.indicator.anchorMax = new Vector2(0.5f, 0.0f);
        this.indicator.anchoredPosition = new Vector2(0.0f, this.indicator.anchoredPosition.y);
      }
      else if (this.indicatorMode == PanelManager.IndicatorMode.Vertical)
      {
        this.indicator.sizeDelta = new Vector2(this.indicator.sizeDelta.x, this.panels[this.currentPanelIndex].panelButton.GetComponent<RectTransform>().sizeDelta.y);
        this.indicator.anchoredPosition = new Vector2(this.indicator.anchoredPosition.x, 0.0f);
      }
    }
    if ((UnityEngine.Object) this.header != (UnityEngine.Object) null)
    {
      if ((UnityEngine.Object) this.panels[this.currentPanelIndex].panelButton == (UnityEngine.Object) null)
        this.header.DoTransition(this.panels[this.currentPanelIndex].panelName);
      else
        this.header.DoTransition(this.panels[this.currentPanelIndex].panelButton.buttonText);
    }
    this.StopCoroutine("DisableAnimators");
    this.StartCoroutine("DisableAnimators");
    this.isInitialized = true;
  }

  public void OpenFirstPanel() => this.OpenPanelByIndex(0);

  public void OpenPanel(string newPanel)
  {
    bool flag = false;
    for (int index = 0; index < this.panels.Count; ++index)
    {
      if (this.panels[index].panelName == newPanel)
      {
        this.newPanelIndex = index;
        flag = true;
        break;
      }
    }
    if (!flag)
    {
      Debug.LogWarning((object) $"There is no panel named '{newPanel}' in the panel list.", (UnityEngine.Object) this);
    }
    else
    {
      if (this.newPanelIndex == this.currentPanelIndex)
        return;
      int currentPanelIndex = this.currentPanelIndex;
      if (this.cullPanels)
        this.StopCoroutine("DisablePreviousPanel");
      if ((UnityEngine.Object) ControllerManager.instance != (UnityEngine.Object) null)
        ControllerManager.instance.currentManagerIndex = this.managerIndex;
      this.currentPanel = this.panels[this.currentPanelIndex].panelObject;
      if ((UnityEngine.Object) this.panels[this.currentPanelIndex].hotkeyParent != (UnityEngine.Object) null)
      {
        foreach (Behaviour hotkey in this.panels[this.currentPanelIndex].hotkeys)
          hotkey.enabled = false;
      }
      if ((UnityEngine.Object) this.panels[this.currentPanelIndex].panelButton != (UnityEngine.Object) null)
        this.currentButton = this.panels[this.currentPanelIndex].panelButton;
      if ((UnityEngine.Object) ControllerManager.instance != (UnityEngine.Object) null && (UnityEngine.Object) EventSystem.current.currentSelectedGameObject != (UnityEngine.Object) null)
        this.panels[this.currentPanelIndex].latestSelected = EventSystem.current.currentSelectedGameObject;
      this.currentPanelIndex = this.newPanelIndex;
      this.nextPanel = this.panels[this.currentPanelIndex].panelObject;
      this.nextPanel.gameObject.UIScaleActive(true);
      this.currentPanel.enabled = true;
      this.nextPanel.enabled = true;
      this.currentPanel.SetFloat(this.animSpeedKey, this.animationSpeed);
      this.nextPanel.SetFloat(this.animSpeedKey, this.animationSpeed);
      if (this.panelMode == PanelManager.PanelMode.Horizontal)
      {
        if (this.checkForPanelOrder && this.newPanelIndex > currentPanelIndex)
        {
          this.currentPanel.Play(this.verPanelFadeOutLeft);
          this.nextPanel.Play(this.verPanelFadeInLeft);
        }
        else
        {
          this.currentPanel.Play(this.verPanelFadeOutRight);
          this.nextPanel.Play(this.verPanelFadeInRight);
        }
      }
      else if (this.panelMode == PanelManager.PanelMode.Vertical)
      {
        if (this.checkForPanelOrder && this.newPanelIndex > currentPanelIndex)
        {
          this.currentPanel.Play(this.panelFadeOutTop);
          this.nextPanel.Play(this.panelFadeInTop);
        }
        else
        {
          this.currentPanel.Play(this.panelFadeOutBottom);
          this.nextPanel.Play(this.panelFadeInBottom);
        }
      }
      else if (this.panelMode == PanelManager.PanelMode.Scale)
      {
        this.currentPanel.Play(this.panelFadeOutScale);
        this.nextPanel.Play(this.panelFadeInScale);
      }
      if (this.cullPanels)
        this.StartCoroutine("DisablePreviousPanel");
      if ((UnityEngine.Object) this.panels[this.currentPanelIndex].hotkeyParent != (UnityEngine.Object) null)
      {
        foreach (Behaviour hotkey in this.panels[this.currentPanelIndex].hotkeys)
          hotkey.enabled = true;
      }
      this.currentButtonIndex = this.newPanelIndex;
      if ((UnityEngine.Object) ControllerManager.instance != (UnityEngine.Object) null && (UnityEngine.Object) this.panels[this.currentPanelIndex].latestSelected != (UnityEngine.Object) null)
        ControllerManager.instance.SelectUIObject(this.panels[this.currentPanelIndex].latestSelected);
      else if ((UnityEngine.Object) ControllerManager.instance != (UnityEngine.Object) null && (UnityEngine.Object) this.panels[this.currentPanelIndex].latestSelected == (UnityEngine.Object) null)
        ControllerManager.instance.SelectUIObject(this.panels[this.currentPanelIndex].firstSelected);
      if ((UnityEngine.Object) this.currentButton != (UnityEngine.Object) null)
        this.currentButton.SetSelected(false);
      if ((UnityEngine.Object) this.panels[this.currentButtonIndex].panelButton != (UnityEngine.Object) null)
      {
        this.nextButton = this.panels[this.currentButtonIndex].panelButton;
        this.nextButton.SetSelected(true);
      }
      this.StopCoroutine("MoveIndicatorToParent");
      if ((UnityEngine.Object) this.indicator != (UnityEngine.Object) null && (UnityEngine.Object) this.panels[this.currentButtonIndex].panelButton != (UnityEngine.Object) null)
        this.StartCoroutine("MoveIndicatorToParent", (object) this.panels[this.currentButtonIndex].panelButton.transform);
      else if ((UnityEngine.Object) this.indicator != (UnityEngine.Object) null && (UnityEngine.Object) this.panels[this.currentButtonIndex].panelButton == (UnityEngine.Object) null && this.indicatorMode == PanelManager.IndicatorMode.Horizontal)
        this.StartCoroutine("SetIndicatorWidth", (object) 0);
      else if ((UnityEngine.Object) this.indicator != (UnityEngine.Object) null && (UnityEngine.Object) this.panels[this.currentButtonIndex].panelButton == (UnityEngine.Object) null && this.indicatorMode == PanelManager.IndicatorMode.Vertical)
        this.StartCoroutine("SetIndicatorHeight", (object) 0);
      if ((UnityEngine.Object) this.header != (UnityEngine.Object) null)
      {
        if ((UnityEngine.Object) this.panels[this.currentPanelIndex].panelButton == (UnityEngine.Object) null)
          this.header.DoTransition(this.panels[this.currentPanelIndex].panelName);
        else
          this.header.DoTransition(this.panels[this.currentPanelIndex].panelButton.buttonText);
      }
      this.onPanelChanged.Invoke(this.currentPanelIndex);
      this.StopCoroutine("DisableAnimators");
      this.StartCoroutine("DisableAnimators");
    }
  }

  public void OpenPanelByIndex(int panelIndex)
  {
    if (panelIndex > this.panels.Count || panelIndex < 0)
    {
      Debug.LogWarning((object) $"Index '{panelIndex.ToString()}' not found.", (UnityEngine.Object) this);
    }
    else
    {
      for (int index = 0; index < this.panels.Count; ++index)
      {
        if (this.panels[index].panelName == this.panels[panelIndex].panelName)
        {
          this.OpenPanel(this.panels[panelIndex].panelName);
          break;
        }
      }
    }
  }

  public void NextPanel()
  {
    if (this.currentPanelIndex > this.panels.Count - 2 || this.panels[this.currentPanelIndex + 1].disableNavigation)
      return;
    this.OpenPanelByIndex(this.currentPanelIndex + 1);
  }

  public void PreviousPanel()
  {
    if (this.currentPanelIndex < 1 || this.panels[this.currentPanelIndex - 1].disableNavigation)
      return;
    this.OpenPanelByIndex(this.currentPanelIndex - 1);
  }

  public void ShowCurrentPanel()
  {
    if ((UnityEngine.Object) this.nextPanel == (UnityEngine.Object) null)
    {
      this.StopCoroutine("DisableAnimators");
      this.StartCoroutine("DisableAnimators");
      this.currentPanel.enabled = true;
      this.currentPanel.SetFloat(this.animSpeedKey, this.animationSpeed);
      if (this.panelMode == PanelManager.PanelMode.Horizontal)
        this.currentPanel.Play(this.verPanelFadeInRight);
      else if (this.panelMode == PanelManager.PanelMode.Vertical)
      {
        this.currentPanel.Play(this.panelFadeInBottom);
      }
      else
      {
        if (this.panelMode != PanelManager.PanelMode.Scale)
          return;
        this.currentPanel.Play(this.panelFadeInScale);
      }
    }
    else
    {
      this.StopCoroutine("DisableAnimators");
      this.StartCoroutine("DisableAnimators");
      this.nextPanel.enabled = true;
      this.nextPanel.SetFloat(this.animSpeedKey, this.animationSpeed);
      if (this.panelMode == PanelManager.PanelMode.Horizontal)
        this.nextPanel.Play(this.verPanelFadeInRight);
      else if (this.panelMode == PanelManager.PanelMode.Vertical)
      {
        this.nextPanel.Play(this.panelFadeInBottom);
      }
      else
      {
        if (this.panelMode != PanelManager.PanelMode.Scale)
          return;
        this.nextPanel.Play(this.panelFadeInScale);
      }
    }
  }

  public void HideCurrentPanel()
  {
    if ((UnityEngine.Object) this.nextPanel == (UnityEngine.Object) null)
    {
      this.StopCoroutine("DisableAnimators");
      this.StartCoroutine("DisableAnimators");
      this.currentPanel.enabled = true;
      this.currentPanel.SetFloat(this.animSpeedKey, this.animationSpeed);
      if (this.panelMode == PanelManager.PanelMode.Horizontal)
        this.currentPanel.Play(this.verPanelFadeOutRight);
      else if (this.panelMode == PanelManager.PanelMode.Vertical)
      {
        this.currentPanel.Play(this.panelFadeOutBottom);
      }
      else
      {
        if (this.panelMode != PanelManager.PanelMode.Scale)
          return;
        this.currentPanel.Play(this.panelFadeOutScale);
      }
    }
    else
    {
      this.StopCoroutine("DisableAnimators");
      this.StartCoroutine("DisableAnimators");
      this.nextPanel.enabled = true;
      this.nextPanel.SetFloat(this.animSpeedKey, this.animationSpeed);
      if (this.panelMode == PanelManager.PanelMode.Horizontal)
        this.nextPanel.Play(this.verPanelFadeOutRight);
      else if (this.panelMode == PanelManager.PanelMode.Vertical)
      {
        this.nextPanel.Play(this.panelFadeOutBottom);
      }
      else
      {
        if (this.panelMode != PanelManager.PanelMode.Scale)
          return;
        this.nextPanel.Play(this.panelFadeOutScale);
      }
    }
  }

  public void ShowCurrentButton()
  {
    if ((UnityEngine.Object) this.nextButton == (UnityEngine.Object) null)
      this.currentButton.SetSelected(true);
    else
      this.nextButton.SetSelected(true);
  }

  public void HideCurrentButton()
  {
    if ((UnityEngine.Object) this.nextButton == (UnityEngine.Object) null)
      this.currentButton.SetSelected(false);
    else
      this.nextButton.SetSelected(false);
  }

  public void AddNewItem()
  {
    PanelManager.PanelItem panelItem = new PanelManager.PanelItem();
    if (this.panels.Count != 0 && (UnityEngine.Object) this.panels[this.panels.Count - 1].panelObject != (UnityEngine.Object) null)
    {
      int index = this.panels.Count - 1;
      GameObject gameObject1 = UnityEngine.Object.Instantiate<GameObject>(this.panels[index].panelObject.transform.parent.GetChild(index).gameObject, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity);
      gameObject1.transform.SetParent(this.panels[index].panelObject.transform.parent, false);
      gameObject1.gameObject.name = "New Panel " + index.ToString();
      panelItem.panelName = "New Panel " + index.ToString();
      panelItem.panelObject = gameObject1.GetComponent<Animator>();
      if ((UnityEngine.Object) this.panels[index].panelButton != (UnityEngine.Object) null)
      {
        GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(this.panels[index].panelButton.transform.parent.GetChild(index).gameObject, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity);
        gameObject2.transform.SetParent(this.panels[index].panelButton.transform.parent, false);
        gameObject2.gameObject.name = "New Panel " + index.ToString();
        panelItem.panelButton = gameObject2.GetComponent<PanelButton>();
      }
      else if ((UnityEngine.Object) this.panels[index].altPanelButton != (UnityEngine.Object) null)
      {
        GameObject gameObject3 = UnityEngine.Object.Instantiate<GameObject>(this.panels[index].altPanelButton.transform.parent.GetChild(index).gameObject, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity);
        gameObject3.transform.SetParent(this.panels[index].panelButton.transform.parent, false);
        gameObject3.gameObject.name = "New Panel " + index.ToString();
        panelItem.altPanelButton = gameObject3.GetComponent<ButtonManager>();
      }
    }
    this.panels.Add(panelItem);
  }

  private IEnumerator DisablePreviousPanel()
  {
    if (this.updateMode == PanelManager.UpdateMode.UnscaledTime)
      yield return (object) new WaitForSecondsRealtime(this.cachedStateLength * this.animationSpeed);
    else
      yield return (object) new WaitForSeconds(this.cachedStateLength * this.animationSpeed);
    for (int index = 0; index < this.panels.Count; ++index)
    {
      if (index != this.currentPanelIndex)
        this.panels[index].panelObject.gameObject.UIScaleActive(false);
    }
  }

  private IEnumerator DisableAnimators()
  {
    if (this.updateMode == PanelManager.UpdateMode.UnscaledTime)
      yield return (object) new WaitForSecondsRealtime(this.cachedStateLength * this.animationSpeed);
    else
      yield return (object) new WaitForSeconds(this.cachedStateLength * this.animationSpeed);
    if ((UnityEngine.Object) this.currentPanel != (UnityEngine.Object) null)
      this.currentPanel.enabled = false;
    if ((UnityEngine.Object) this.nextPanel != (UnityEngine.Object) null)
      this.nextPanel.enabled = false;
  }

  private IEnumerator MoveIndicatorToParent(Transform parent)
  {
    PanelManager panelManager = this;
    float elapsedTime = 0.0f;
    if (panelManager.indicatorMode == PanelManager.IndicatorMode.Horizontal)
    {
      panelManager.StopCoroutine("SetIndicatorWidth");
      if ((UnityEngine.Object) parent != (UnityEngine.Object) null)
      {
        panelManager.indicator.transform.SetParent(parent, true);
        panelManager.indicator.SetAsFirstSibling();
        panelManager.StartCoroutine("SetIndicatorWidth", (object) parent.GetComponent<RectTransform>().sizeDelta.x);
      }
      else
      {
        panelManager.StartCoroutine("SetIndicatorWidth", (object) 0);
        panelManager.StopCoroutine(nameof (MoveIndicatorToParent));
      }
      while ((double) elapsedTime < (double) panelManager.indicatorDuration)
      {
        if (panelManager.updateMode == PanelManager.UpdateMode.UnscaledTime)
          elapsedTime += Time.unscaledDeltaTime / panelManager.indicatorDuration;
        else
          elapsedTime += Time.deltaTime / panelManager.indicatorDuration;
        panelManager.indicator.anchoredPosition = new Vector2(Mathf.Lerp(panelManager.indicator.anchoredPosition.x, 0.0f, panelManager.indicatorCurve.Evaluate(elapsedTime)), panelManager.indicator.anchoredPosition.y);
        yield return (object) null;
      }
      panelManager.indicator.anchoredPosition = new Vector2(0.0f, panelManager.indicator.anchoredPosition.y);
    }
    else if (panelManager.indicatorMode == PanelManager.IndicatorMode.Vertical)
    {
      panelManager.StopCoroutine("SetIndicatorHeight");
      if ((UnityEngine.Object) parent != (UnityEngine.Object) null)
      {
        panelManager.indicator.transform.SetParent(parent, true);
        panelManager.indicator.SetAsFirstSibling();
        panelManager.StartCoroutine("SetIndicatorHeight", (object) parent.GetComponent<RectTransform>().sizeDelta.y);
      }
      else
      {
        panelManager.StartCoroutine("SetIndicatorHeight", (object) 0);
        panelManager.StopCoroutine(nameof (MoveIndicatorToParent));
      }
      while ((double) elapsedTime < (double) panelManager.indicatorDuration)
      {
        if (panelManager.updateMode == PanelManager.UpdateMode.UnscaledTime)
          elapsedTime += Time.unscaledDeltaTime / panelManager.indicatorDuration;
        else
          elapsedTime += Time.deltaTime / panelManager.indicatorDuration;
        panelManager.indicator.anchoredPosition = new Vector2(panelManager.indicator.anchoredPosition.x, Mathf.Lerp(panelManager.indicator.anchoredPosition.y, 0.0f, panelManager.indicatorCurve.Evaluate(elapsedTime)));
        yield return (object) null;
      }
      panelManager.indicator.anchoredPosition = new Vector2(panelManager.indicator.anchoredPosition.x, 0.0f);
    }
  }

  private IEnumerator SetIndicatorHeight(float targetHeight = 0.0f)
  {
    float elapsedTime = 0.0f;
    Vector2 startPos = new Vector2(this.indicator.sizeDelta.x, this.indicator.sizeDelta.y);
    Vector2 endPos = new Vector2(this.indicator.sizeDelta.x, targetHeight);
    while ((double) elapsedTime < (double) this.indicatorDuration)
    {
      if (this.updateMode == PanelManager.UpdateMode.UnscaledTime)
        elapsedTime += Time.unscaledDeltaTime / this.indicatorDuration;
      else
        elapsedTime += Time.deltaTime / this.indicatorDuration;
      this.indicator.sizeDelta = Vector2.Lerp(startPos, endPos, this.indicatorCurve.Evaluate(elapsedTime * 4f));
      yield return (object) null;
    }
    this.indicator.sizeDelta = endPos;
  }

  private IEnumerator SetIndicatorWidth(float targetWidth = 0.0f)
  {
    float elapsedTime = 0.0f;
    Vector2 startPos = new Vector2(this.indicator.sizeDelta.x, this.indicator.sizeDelta.y);
    Vector2 endPos = new Vector2(targetWidth, this.indicator.sizeDelta.y);
    while ((double) elapsedTime < (double) this.indicatorDuration)
    {
      if (this.updateMode == PanelManager.UpdateMode.UnscaledTime)
        elapsedTime += Time.unscaledDeltaTime / this.indicatorDuration;
      else
        elapsedTime += Time.deltaTime / this.indicatorDuration;
      this.indicator.sizeDelta = Vector2.Lerp(startPos, endPos, this.indicatorCurve.Evaluate(elapsedTime * 4f));
      yield return (object) null;
    }
    this.indicator.sizeDelta = endPos;
  }

  private IEnumerator InitIndicator()
  {
    yield return (object) new WaitForSecondsRealtime(0.05f);
    if ((UnityEngine.Object) this.indicator != (UnityEngine.Object) null && (UnityEngine.Object) this.panels[this.currentPanelIndex].panelButton == (UnityEngine.Object) null)
      this.indicator.sizeDelta = new Vector2(this.indicator.rect.width, 0.0f);
    else if ((UnityEngine.Object) this.indicator != (UnityEngine.Object) null)
    {
      this.indicator.transform.SetParent(this.panels[this.currentPanelIndex].panelButton.transform, true);
      this.indicator.anchoredPosition = new Vector2(0.0f, 0.0f);
      this.indicator.SetAsFirstSibling();
      if (this.indicatorMode == PanelManager.IndicatorMode.Horizontal)
      {
        this.indicator.pivot = new Vector2(0.5f, this.indicator.pivot.y);
        this.indicator.sizeDelta = new Vector2(this.panels[this.currentPanelIndex].panelButton.GetComponent<RectTransform>().sizeDelta.x, this.indicator.sizeDelta.y);
        this.indicator.anchorMin = new Vector2(0.5f, 0.0f);
        this.indicator.anchorMax = new Vector2(0.5f, 0.0f);
        this.indicator.anchoredPosition = new Vector2(0.0f, this.indicator.anchoredPosition.y);
      }
      else if (this.indicatorMode == PanelManager.IndicatorMode.Vertical)
      {
        this.indicator.sizeDelta = new Vector2(this.indicator.sizeDelta.x, this.panels[this.currentPanelIndex].panelButton.GetComponent<RectTransform>().sizeDelta.y);
        this.indicator.anchoredPosition = new Vector2(this.indicator.anchoredPosition.x, 0.0f);
      }
    }
  }

  [Serializable]
  public class PanelChangeCallback : UnityEvent<int>
  {
  }

  public enum PanelMode
  {
    Horizontal,
    Vertical,
    Scale,
  }

  public enum IndicatorMode
  {
    Horizontal,
    Vertical,
  }

  public enum UpdateMode
  {
    DeltaTime,
    UnscaledTime,
  }

  [Serializable]
  public class PanelItem
  {
    [Tooltip("[Required] This is the variable that you use to call specific panels.")]
    public string panelName = "My Panel";
    [Tooltip("[Required] Main panel object.")]
    public Animator panelObject;
    [Tooltip("[Optional] If you want the panel manager to have tabbing capability, you can assign a panel button here.")]
    public PanelButton panelButton;
    [Tooltip("[Optional] Alternate panel button variable that supports standard buttons instead of panel buttons.")]
    public ButtonManager altPanelButton;
    [Tooltip("[Optional] This is the object that will be selected as the current UI object on panel activation. Useful for gamepad navigation.")]
    public GameObject firstSelected;
    [Tooltip("[Optional] Enables or disables child hotkeys depending on the panel state to avoid conflict between hotkeys.")]
    public Transform hotkeyParent;
    [Tooltip("Enable or disable panel navigation when using the 'Previous' or 'Next' methods.")]
    public bool disableNavigation;
    [HideInInspector]
    public GameObject latestSelected;
    [HideInInspector]
    public HotkeyEvent[] hotkeys;
  }
}
