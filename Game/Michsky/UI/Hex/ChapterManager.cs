// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.ChapterManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace Michsky.UI.Hex;

public class ChapterManager : MonoBehaviour
{
  public List<ChapterManager.ChapterItem> chapters = new List<ChapterManager.ChapterItem>();
  private List<ChapterIdentifier> identifiers = new List<ChapterIdentifier>();
  public int currentChapterIndex;
  [SerializeField]
  private GameObject chapterPreset;
  [SerializeField]
  private Transform chapterParent;
  [SerializeField]
  private ButtonManager previousButton;
  [SerializeField]
  private ButtonManager nextButton;
  [SerializeField]
  private Image progressFill;
  [SerializeField]
  private bool showLockedChapters = true;
  [SerializeField]
  private bool setPanelAuto = true;
  [SerializeField]
  private bool checkChapterData = true;
  [SerializeField]
  private bool useLocalization = true;
  [SerializeField]
  [Range(0.5f, 10f)]
  private float barCurveSpeed = 2f;
  [SerializeField]
  private AnimationCurve barCurve = new AnimationCurve(new Keyframe[2]
  {
    new Keyframe(0.0f, 0.0f),
    new Keyframe(1f, 1f)
  });
  [SerializeField]
  [Range(0.75f, 2f)]
  private float animationSpeed = 1f;
  [SerializeField]
  private bool backgroundStretch = true;
  [SerializeField]
  [Range(0.0f, 100f)]
  private float maxStretch = 75f;
  [SerializeField]
  [Range(0.02f, 0.5f)]
  private float stretchCurveSpeed = 0.1f;
  [SerializeField]
  private AnimationCurve stretchCurve = new AnimationCurve(new Keyframe[2]
  {
    new Keyframe(0.0f, 0.0f),
    new Keyframe(1f, 1f)
  });
  public ChapterManager.ChapterChangeCallback onChapterPanelChanged = new ChapterManager.ChapterChangeCallback();
  [HideInInspector]
  public RectTransform currentBackgroundRect;
  private LocalizedObject localizedObject;
  private string animSpeedKey = "AnimSpeed";

  private void Awake() => this.InitializeChapters();

  private void OnEnable() => this.OpenCurrentPanel();

  private void OnDisable()
  {
    if (!this.backgroundStretch)
      return;
    this.StopCoroutine("StretchPhaseOne");
    this.StopCoroutine("StretchPhaseTwo");
  }

  public void DoStretch()
  {
    if (!this.backgroundStretch || (UnityEngine.Object) this.currentBackgroundRect == (UnityEngine.Object) null || !this.gameObject.activeInHierarchy)
      return;
    float num = (float) (1.0 + (double) this.maxStretch / 960.0);
    this.currentBackgroundRect.localScale = new Vector3(num, num, num);
    this.currentBackgroundRect.offsetMin = new Vector2(0.0f, 0.0f);
    this.currentBackgroundRect.offsetMax = new Vector2(0.0f, 0.0f);
    this.StopCoroutine("StretchPhaseOne");
    this.StopCoroutine("StretchPhaseTwo");
    this.StartCoroutine("StretchPhaseOne");
  }

  public void InitializeChapters()
  {
    if (this.useLocalization)
    {
      this.localizedObject = this.gameObject.GetComponent<LocalizedObject>();
      if ((UnityEngine.Object) this.localizedObject == (UnityEngine.Object) null || !this.localizedObject.CheckLocalizationStatus())
        this.useLocalization = false;
    }
    this.identifiers.Clear();
    foreach (Component component in this.chapterParent)
      UnityEngine.Object.Destroy((UnityEngine.Object) component.gameObject);
    for (int index1 = 0; index1 < this.chapters.Count; ++index1)
    {
      int index2 = index1;
      GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.chapterPreset, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity);
      gameObject.transform.SetParent(this.chapterParent, false);
      gameObject.gameObject.name = this.chapters[index1].chapterID;
      ChapterIdentifier component1 = gameObject.GetComponent<ChapterIdentifier>();
      component1.chapterManager = this;
      this.identifiers.Add(component1);
      component1.backgroundImage.sprite = this.chapters[index1].background;
      component1.UpdateBackgroundRect();
      if (!this.useLocalization || string.IsNullOrEmpty(this.chapters[index1].titleKey))
      {
        component1.titleObject.text = this.chapters[index1].title;
      }
      else
      {
        LocalizedObject component2 = component1.titleObject.GetComponent<LocalizedObject>();
        if ((UnityEngine.Object) component2 != (UnityEngine.Object) null)
        {
          component2.tableIndex = this.localizedObject.tableIndex;
          component2.localizationKey = this.chapters[index1].titleKey;
          component2.UpdateItem();
        }
      }
      if (!this.useLocalization || string.IsNullOrEmpty(this.chapters[index1].descriptionKey))
      {
        component1.descriptionObject.text = this.chapters[index1].description;
      }
      else
      {
        LocalizedObject component3 = component1.descriptionObject.GetComponent<LocalizedObject>();
        if ((UnityEngine.Object) component3 != (UnityEngine.Object) null)
        {
          component3.tableIndex = this.localizedObject.tableIndex;
          component3.localizationKey = this.chapters[index1].descriptionKey;
          component3.UpdateItem();
        }
      }
      component1.continueButton.onClick.RemoveAllListeners();
      component1.continueButton.onClick.AddListener(new UnityAction(this.chapters[index2].onContinue.Invoke));
      component1.playButton.onClick.RemoveAllListeners();
      component1.playButton.onClick.AddListener(new UnityAction(this.chapters[index2].onPlay.Invoke));
      component1.replayButton.onClick.RemoveAllListeners();
      component1.replayButton.onClick.AddListener(new UnityAction(this.chapters[index2].onReplay.Invoke));
      if (this.checkChapterData)
      {
        if (!PlayerPrefs.HasKey("ChapterState_" + this.chapters[index1].chapterID))
        {
          if (this.chapters[index1].defaultState == ChapterManager.ChapterState.Unlocked)
            component1.SetUnlocked();
          else if (this.chapters[index1].defaultState == ChapterManager.ChapterState.Locked)
            component1.SetLocked();
          else if (this.chapters[index1].defaultState == ChapterManager.ChapterState.Completed)
            component1.SetCompleted();
          else
            component1.SetCurrent();
        }
        else if (PlayerPrefs.HasKey("ChapterState_" + this.chapters[index1].chapterID) && PlayerPrefs.GetString("ChapterState_" + this.chapters[index1].chapterID) == "unlocked")
          component1.SetUnlocked();
        else if (PlayerPrefs.HasKey("ChapterState_" + this.chapters[index1].chapterID) && PlayerPrefs.GetString("ChapterState_" + this.chapters[index1].chapterID) == "current")
          component1.SetCurrent();
        else if (PlayerPrefs.HasKey("ChapterState_" + this.chapters[index1].chapterID) && PlayerPrefs.GetString("ChapterState_" + this.chapters[index1].chapterID) == "completed")
          component1.SetCompleted();
        else
          component1.SetLocked();
      }
      else if (this.chapters[index1].defaultState == ChapterManager.ChapterState.Unlocked)
        component1.SetUnlocked();
      else if (this.chapters[index1].defaultState == ChapterManager.ChapterState.Locked)
        component1.SetLocked();
      else if (this.chapters[index1].defaultState == ChapterManager.ChapterState.Completed)
        component1.SetCompleted();
      else
        component1.SetCurrent();
      gameObject.SetActive(false);
      if (this.setPanelAuto && component1.isCurrent)
        this.currentChapterIndex = index1;
    }
    this.identifiers[this.currentChapterIndex].gameObject.SetActive(true);
    if ((UnityEngine.Object) this.previousButton != (UnityEngine.Object) null)
    {
      this.previousButton.onClick.RemoveAllListeners();
      this.previousButton.onClick.AddListener(new UnityAction(this.PrevChapter));
    }
    if ((UnityEngine.Object) this.nextButton != (UnityEngine.Object) null)
    {
      this.nextButton.onClick.RemoveAllListeners();
      this.nextButton.onClick.AddListener(new UnityAction(this.NextChapter));
    }
    this.UpdateButtonState();
    if (!((UnityEngine.Object) this.progressFill != (UnityEngine.Object) null))
      return;
    this.progressFill.fillAmount = 1f / (float) this.chapters.Count * (float) (this.currentChapterIndex + 1);
  }

  public void NextChapter()
  {
    if (this.currentChapterIndex + 1 > this.identifiers.Count - 1 || !this.showLockedChapters && this.identifiers[this.currentChapterIndex + 1].isLocked)
      return;
    this.identifiers[this.currentChapterIndex].animator.enabled = true;
    this.identifiers[this.currentChapterIndex].animator.SetFloat(this.animSpeedKey, this.animationSpeed);
    this.identifiers[this.currentChapterIndex].animator.Play("Next Out");
    ++this.currentChapterIndex;
    this.identifiers[this.currentChapterIndex].gameObject.SetActive(true);
    this.identifiers[this.currentChapterIndex].animator.enabled = true;
    this.identifiers[this.currentChapterIndex].animator.SetFloat(this.animSpeedKey, this.animationSpeed);
    this.identifiers[this.currentChapterIndex].animator.Play("Next In");
    this.identifiers[this.currentChapterIndex].UpdateBackgroundRect();
    this.UpdateButtonState();
    this.StopCoroutine("DisablePanels");
    this.StartCoroutine("DisablePanels");
  }

  public void PrevChapter()
  {
    if (this.currentChapterIndex <= 0 || !this.showLockedChapters && this.identifiers[this.currentChapterIndex - 1].isLocked)
      return;
    this.identifiers[this.currentChapterIndex].animator.enabled = true;
    this.identifiers[this.currentChapterIndex].animator.SetFloat(this.animSpeedKey, this.animationSpeed);
    this.identifiers[this.currentChapterIndex].animator.Play("Prev Out");
    --this.currentChapterIndex;
    this.identifiers[this.currentChapterIndex].gameObject.SetActive(true);
    this.identifiers[this.currentChapterIndex].animator.enabled = true;
    this.identifiers[this.currentChapterIndex].animator.SetFloat(this.animSpeedKey, this.animationSpeed);
    this.identifiers[this.currentChapterIndex].animator.Play("Prev In");
    this.identifiers[this.currentChapterIndex].UpdateBackgroundRect();
    this.UpdateButtonState();
    this.StopCoroutine("DisablePanels");
    this.StartCoroutine("DisablePanels");
  }

  private void OpenCurrentPanel()
  {
    if ((UnityEngine.Object) this.identifiers[this.currentChapterIndex] == (UnityEngine.Object) null)
      return;
    this.identifiers[this.currentChapterIndex].gameObject.SetActive(true);
    this.identifiers[this.currentChapterIndex].animator.enabled = true;
    this.identifiers[this.currentChapterIndex].animator.SetFloat(this.animSpeedKey, this.animationSpeed);
    this.identifiers[this.currentChapterIndex].animator.Play("Start");
    this.identifiers[this.currentChapterIndex].UpdateBackgroundRect();
  }

  private void UpdateButtonState()
  {
    if ((UnityEngine.Object) this.progressFill != (UnityEngine.Object) null && this.gameObject.activeInHierarchy)
    {
      this.StopCoroutine("PlayProgressFill");
      this.StartCoroutine("PlayProgressFill");
    }
    this.onChapterPanelChanged.Invoke(this.currentChapterIndex);
    if ((UnityEngine.Object) this.nextButton == (UnityEngine.Object) null || (UnityEngine.Object) this.previousButton == (UnityEngine.Object) null)
      return;
    if (this.currentChapterIndex >= this.identifiers.Count - 1 && (UnityEngine.Object) this.nextButton != (UnityEngine.Object) null)
    {
      this.nextButton.isInteractable = false;
      this.nextButton.UpdateUI();
    }
    else if ((UnityEngine.Object) this.nextButton != (UnityEngine.Object) null)
    {
      this.nextButton.isInteractable = true;
      this.nextButton.UpdateUI();
    }
    if (this.currentChapterIndex < 1 && (UnityEngine.Object) this.previousButton != (UnityEngine.Object) null)
    {
      this.previousButton.isInteractable = false;
      this.previousButton.UpdateUI();
    }
    else if ((UnityEngine.Object) this.previousButton != (UnityEngine.Object) null)
    {
      this.previousButton.isInteractable = true;
      this.previousButton.UpdateUI();
    }
    if (this.showLockedChapters || this.currentChapterIndex > this.identifiers.Count - 1 || !this.identifiers[this.currentChapterIndex + 1].isLocked)
      return;
    this.nextButton.isInteractable = false;
    this.nextButton.UpdateUI();
  }

  public static void SetLocked(string chapterID)
  {
    PlayerPrefs.SetString("ChapterState_" + chapterID, "locked");
  }

  public static void SetUnlocked(string chapterID)
  {
    PlayerPrefs.SetString("ChapterState_" + chapterID, "unlocked");
  }

  public static void SetCurrent(string chapterID)
  {
    PlayerPrefs.SetString("ChapterState_" + chapterID, "current");
  }

  public static void SetCompleted(string chapterID)
  {
    PlayerPrefs.SetString("ChapterState_" + chapterID, "completed");
  }

  private IEnumerator StretchPhaseOne()
  {
    ChapterManager chapterManager = this;
    float elapsedTime = 0.0f;
    Vector2 startPos = chapterManager.currentBackgroundRect.offsetMin;
    Vector2 endPos = new Vector2(-chapterManager.maxStretch, 0.0f);
    while ((double) chapterManager.currentBackgroundRect.offsetMin.x > -(double) chapterManager.maxStretch + 0.10000000149011612)
    {
      elapsedTime += Time.unscaledDeltaTime;
      chapterManager.currentBackgroundRect.offsetMin = Vector2.Lerp(startPos, endPos, chapterManager.stretchCurve.Evaluate(elapsedTime * chapterManager.stretchCurveSpeed));
      chapterManager.currentBackgroundRect.offsetMax = Vector2.Lerp(startPos, endPos, chapterManager.stretchCurve.Evaluate(elapsedTime * chapterManager.stretchCurveSpeed));
      yield return (object) null;
    }
    chapterManager.StartCoroutine("StretchPhaseTwo");
  }

  private IEnumerator StretchPhaseTwo()
  {
    ChapterManager chapterManager = this;
    float elapsedTime = 0.0f;
    Vector2 startPos = chapterManager.currentBackgroundRect.offsetMin;
    Vector2 endPos = new Vector2(chapterManager.maxStretch, 0.0f);
    while ((double) chapterManager.currentBackgroundRect.offsetMin.x < (double) chapterManager.maxStretch - 0.10000000149011612)
    {
      elapsedTime += Time.unscaledDeltaTime;
      chapterManager.currentBackgroundRect.offsetMin = Vector2.Lerp(startPos, endPos, chapterManager.stretchCurve.Evaluate(elapsedTime * chapterManager.stretchCurveSpeed));
      chapterManager.currentBackgroundRect.offsetMax = Vector2.Lerp(startPos, endPos, chapterManager.stretchCurve.Evaluate(elapsedTime * chapterManager.stretchCurveSpeed));
      yield return (object) null;
    }
    chapterManager.StartCoroutine("StretchPhaseOne");
  }

  private IEnumerator DisablePanels()
  {
    yield return (object) new WaitForSecondsRealtime(0.5f);
    for (int index = 0; index < this.identifiers.Count; ++index)
    {
      this.identifiers[index].animator.enabled = false;
      if (index != this.currentChapterIndex)
        this.identifiers[index].gameObject.SetActive(false);
    }
  }

  private IEnumerator PlayProgressFill()
  {
    float startingPoint = this.progressFill.fillAmount;
    float toBeFilled = 1f / (float) this.chapters.Count * (float) (this.currentChapterIndex + 1);
    float elapsedTime = 0.0f;
    while (this.progressFill.fillAmount.ToString("F2") != toBeFilled.ToString("F2"))
    {
      elapsedTime += Time.unscaledDeltaTime;
      this.progressFill.fillAmount = Mathf.Lerp(startingPoint, toBeFilled, this.barCurve.Evaluate(elapsedTime * this.barCurveSpeed));
      yield return (object) null;
    }
    this.progressFill.fillAmount = toBeFilled;
  }

  [Serializable]
  public class ChapterChangeCallback : UnityEvent<int>
  {
  }

  public enum ChapterState
  {
    Locked,
    Unlocked,
    Completed,
    Current,
  }

  [Serializable]
  public class ChapterItem
  {
    public string chapterID;
    public string title;
    public Sprite background;
    [TextArea]
    public string description;
    public ChapterManager.ChapterState defaultState;
    [Header("Localization")]
    public string titleKey = "TitleKey";
    public string descriptionKey = "DescriptionKey";
    [Header("Events")]
    public UnityEvent onContinue;
    public UnityEvent onPlay;
    public UnityEvent onReplay;
  }
}
