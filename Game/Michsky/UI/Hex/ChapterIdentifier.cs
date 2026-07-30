// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.ChapterIdentifier
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Michsky.UI.Hex;

public class ChapterIdentifier : MonoBehaviour
{
  [Header("Resources")]
  public Animator animator;
  [SerializeField]
  private RectTransform backgroundRect;
  public Image backgroundImage;
  public TextMeshProUGUI titleObject;
  public TextMeshProUGUI descriptionObject;
  public ButtonManager continueButton;
  public ButtonManager playButton;
  public ButtonManager replayButton;
  public GameObject completedIndicator;
  public GameObject unlockedIndicator;
  public GameObject lockedIndicator;
  [HideInInspector]
  public ChapterManager chapterManager;
  [HideInInspector]
  public bool isLocked;
  [HideInInspector]
  public bool isCurrent;

  public void UpdateBackgroundRect()
  {
    this.chapterManager.currentBackgroundRect = this.backgroundRect;
    this.chapterManager.DoStretch();
  }

  public void SetCurrent()
  {
    this.completedIndicator.SetActive(false);
    this.unlockedIndicator.SetActive(true);
    this.lockedIndicator.SetActive(false);
    this.continueButton.gameObject.SetActive(true);
    this.playButton.gameObject.SetActive(false);
    this.replayButton.gameObject.SetActive(true);
    this.isLocked = false;
    this.isCurrent = true;
    this.continueButton.isInteractable = true;
    this.replayButton.isInteractable = true;
  }

  public void SetLocked()
  {
    this.completedIndicator.SetActive(false);
    this.unlockedIndicator.SetActive(false);
    this.lockedIndicator.SetActive(true);
    this.continueButton.gameObject.SetActive(false);
    this.playButton.gameObject.SetActive(true);
    this.replayButton.gameObject.SetActive(false);
    this.isLocked = true;
    this.isCurrent = false;
    this.playButton.isInteractable = false;
  }

  public void SetUnlocked()
  {
    this.completedIndicator.SetActive(false);
    this.unlockedIndicator.SetActive(true);
    this.lockedIndicator.SetActive(false);
    this.continueButton.gameObject.SetActive(false);
    this.playButton.gameObject.SetActive(true);
    this.replayButton.gameObject.SetActive(false);
    this.isLocked = false;
    this.isCurrent = false;
    this.playButton.isInteractable = true;
  }

  public void SetCompleted()
  {
    this.completedIndicator.SetActive(true);
    this.unlockedIndicator.SetActive(false);
    this.lockedIndicator.SetActive(false);
    this.continueButton.gameObject.SetActive(false);
    this.playButton.gameObject.SetActive(false);
    this.replayButton.gameObject.SetActive(true);
    this.isLocked = false;
    this.isCurrent = false;
    this.replayButton.isInteractable = true;
  }
}
