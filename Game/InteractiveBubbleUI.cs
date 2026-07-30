// Decompiled with JetBrains decompiler
// Type: InteractiveBubbleUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CityInteractants.Dialogue;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class InteractiveBubbleUI : MonoBehaviour
{
  private Animator m_Animator;
  private GameObject m_IconRoot;
  private GameObject m_BubbleRoot;
  private Image m_Icon;
  private TextMeshProUGUI m_BubbleName;
  private static readonly int ActiveBool = Animator.StringToHash("Active");
  private static readonly int Interact = Animator.StringToHash("Inter");
  private static readonly int ThroughWallBool = Animator.StringToHash("ThroughWall");
  private static readonly int OutRangeBool = Animator.StringToHash("OutRange");

  public Animator Animator => this.m_Animator;

  public GameObject BubbleRoot => this.m_BubbleRoot;

  public void Init()
  {
    this.m_Animator = this.transform.Find("Root").GetComponent<Animator>();
    this.m_IconRoot = this.transform.Find("Root/Icon").gameObject;
    this.m_Icon = this.transform.Find("Root/Icon/InteractiveObjectIcon").GetComponent<Image>();
    this.m_BubbleName = this.transform.Find("Root/Name/InteractiveObjectName").GetComponent<TextMeshProUGUI>();
    this.m_BubbleRoot = this.transform.Find("Root/Bubble").gameObject;
    this.m_BubbleRoot.gameObject.CustomActive(false);
  }

  public void UnInit()
  {
    if (!(bool) (Object) this.m_Icon)
      return;
    this.m_Icon.ReleaseImgSprite();
  }

  public void SetName(string name)
  {
    if (!(bool) (Object) this.m_BubbleName)
      return;
    this.m_BubbleName.text = name;
  }

  public void SetIcon((NpcDialogueManager.BubbleType, int) resTuple)
  {
    switch (resTuple.Item1)
    {
      case NpcDialogueManager.BubbleType.None:
        this.m_IconRoot.CustomActive(false);
        break;
      case NpcDialogueManager.BubbleType.Quest:
      case NpcDialogueManager.BubbleType.Normal:
        this.m_IconRoot.CustomActive(true);
        if (!(bool) (Object) this.m_Icon)
          break;
        this.m_Icon.SetSprite(resTuple.Item2);
        break;
    }
  }

  public void PlayEnterAnimator()
  {
    if (!(bool) (Object) this.m_Animator)
      return;
    this.m_Animator.SetBool(InteractiveBubbleUI.ActiveBool, true);
  }

  public void PlayExitAnimator()
  {
    if (!(bool) (Object) this.m_Animator)
      return;
    this.m_Animator.SetBool(InteractiveBubbleUI.ActiveBool, false);
  }

  public void OnInteract()
  {
    if (!(bool) (Object) this.m_Animator)
      return;
    this.m_Animator.SetTrigger(InteractiveBubbleUI.Interact);
  }

  public void SetOverlay(bool value)
  {
    if (!(bool) (Object) this.m_Animator)
      return;
    this.m_Animator.SetBool(InteractiveBubbleUI.ThroughWallBool, value);
  }

  public void SetOutRangeActive(bool active)
  {
    if (!(bool) (Object) this.m_Animator)
      return;
    this.m_Animator.SetBool(InteractiveBubbleUI.OutRangeBool, active);
  }

  public void SetIconActive(bool isShow)
  {
    if (!(bool) (Object) this.m_IconRoot)
      return;
    this.m_IconRoot.UICustomActive(isShow);
  }

  public void SetAnimatorEnable(bool active)
  {
    if (!(bool) (Object) this.m_Animator)
      return;
    this.m_Animator.enabled = active;
  }
}
