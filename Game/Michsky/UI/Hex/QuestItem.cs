// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.QuestItem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Michsky.UI.Hex;

[RequireComponent(typeof (Animator))]
public class QuestItem : MonoBehaviour
{
  [TextArea]
  public string questText = "Quest text here";
  public string localizationKey;
  [SerializeField]
  private Animator questAnimator;
  [SerializeField]
  private TextMeshProUGUI questTextObj;
  public bool useLocalization = true;
  [SerializeField]
  private bool updateOnAnimate = true;
  [Range(0.0f, 10f)]
  public float minimizeAfter = 3f;
  public QuestItem.DefaultState defaultState;
  public QuestItem.AfterMinimize afterMinimize;
  public UnityEvent onDestroy;
  private bool isOn;
  private LocalizedObject localizedObject;

  private void Start()
  {
    if ((Object) this.questAnimator == (Object) null)
      this.questAnimator = this.GetComponent<Animator>();
    if (this.useLocalization)
    {
      this.localizedObject = this.questTextObj.GetComponent<LocalizedObject>();
      if ((Object) this.localizedObject == (Object) null || !this.localizedObject.CheckLocalizationStatus())
        this.useLocalization = false;
      else if ((Object) this.localizedObject != (Object) null && !string.IsNullOrEmpty(this.localizationKey))
      {
        this.questText = this.localizedObject.GetKeyOutput(this.localizationKey);
        this.localizedObject.onLanguageChanged.AddListener((UnityAction<string>) (_param1 =>
        {
          this.questText = this.localizedObject.GetKeyOutput(this.localizationKey);
          this.UpdateUI();
        }));
      }
    }
    if (this.defaultState == QuestItem.DefaultState.Minimized)
      this.gameObject.SetActive(false);
    else if (this.defaultState == QuestItem.DefaultState.Expanded)
      this.ExpandQuest();
    this.UpdateUI();
  }

  public void UpdateUI() => this.questTextObj.text = this.questText;

  public void AnimateQuest() => this.ExpandQuest();

  public void ExpandQuest()
  {
    if (this.isOn)
    {
      this.StopCoroutine("DisableAnimator");
      this.StartCoroutine("DisableAnimator");
      if ((double) this.minimizeAfter == 0.0)
        return;
      this.StopCoroutine("MinimizeItem");
      this.StartCoroutine("MinimizeItem");
    }
    else
    {
      this.isOn = true;
      this.gameObject.SetActive(true);
      this.questAnimator.enabled = true;
      this.questAnimator.Play("In");
      if (this.updateOnAnimate)
        this.UpdateUI();
      if ((double) this.minimizeAfter != 0.0)
      {
        this.StopCoroutine("MinimizeItem");
        this.StartCoroutine("MinimizeItem");
      }
      this.StopCoroutine("DisableAnimator");
      this.StartCoroutine("DisableAnimator");
    }
  }

  public void MinimizeQuest()
  {
    if (!this.isOn)
      return;
    this.StopCoroutine("DisableAnimator");
    this.questAnimator.enabled = true;
    this.questAnimator.Play("Out");
    this.StopCoroutine("DisableItem");
    this.StartCoroutine("DisableItem");
  }

  public void CompleteQuest()
  {
    this.afterMinimize = QuestItem.AfterMinimize.Destroy;
    this.MinimizeQuest();
  }

  public void DestroyQuest()
  {
    this.onDestroy.Invoke();
    Object.Destroy((Object) this.gameObject);
  }

  private IEnumerator DisableAnimator()
  {
    yield return (object) new WaitForSeconds(HexUIInternalTools.GetAnimatorClipLength(this.questAnimator, "QuestItem_In"));
    this.questAnimator.enabled = false;
  }

  private IEnumerator DisableItem()
  {
    QuestItem questItem = this;
    yield return (object) new WaitForSeconds(HexUIInternalTools.GetAnimatorClipLength(questItem.questAnimator, "QuestItem_Out"));
    questItem.isOn = false;
    if (questItem.afterMinimize == QuestItem.AfterMinimize.Disable)
      questItem.gameObject.SetActive(false);
    else if (questItem.afterMinimize == QuestItem.AfterMinimize.Destroy)
      questItem.DestroyQuest();
  }

  private IEnumerator MinimizeItem()
  {
    yield return (object) new WaitForSeconds(this.minimizeAfter);
    this.MinimizeQuest();
  }

  public enum DefaultState
  {
    Minimized,
    Expanded,
  }

  public enum AfterMinimize
  {
    Disable,
    Destroy,
  }
}
