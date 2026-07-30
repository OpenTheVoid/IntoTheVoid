// Decompiled with JetBrains decompiler
// Type: MyInk.DialogueCommonUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using UnityEngine;
using UnityEngine.UI;



#nullable disable
namespace MyInk;

public class DialogueCommonUI : DialogueBaseUI
{
  [Header("Common UI")]
  [SerializeField]
  private Image m_HeadIcon;

  public override void RegisterEvent()
  {
    base.RegisterEvent();
    Opsive.Shared.Events.EventHandler.RegisterEvent<int>("Mask_ChangeGuideHeadIcon", new Action<int>(this.SetIcon));
  }

  public override void UnRegisterEvent()
  {
    base.UnRegisterEvent();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int>("Mask_ChangeGuideHeadIcon", new Action<int>(this.SetIcon));
  }

  protected void SetIcon(int obj)
  {
    if (!(bool) (UnityEngine.Object) this.m_HeadIcon)
      return;
    this.m_HeadIcon.SetSprite(obj);
  }

  public override void ExitDialogue()
  {
    base.ExitDialogue();
    if (!(bool) (UnityEngine.Object) this.m_HeadIcon)
      return;
    this.m_HeadIcon.ReleaseImgSprite();
  }
}
