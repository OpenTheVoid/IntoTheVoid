// Decompiled with JetBrains decompiler
// Type: MyInk.NormalDialogue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace MyInk;

public abstract class NormalDialogue : DialogueBase
{
  private CommonEntityData dialogueUIEntity;

  protected override void SetDialogueUI()
  {
    this.dialogueUIEntity = EntityExtension.ShowDialogueUIEntity(this.dialogueData.currentFungusSht.DialoguePrefab, (TPSFramework.CreateBeObjectSuccessCallback) (obj =>
    {
      if (!this.dialogueData.isPlaying)
      {
        EntityExtension.HideEntityWithLoading(obj.Id);
      }
      else
      {
        this.m_DialogueUI = obj.GetComponent<DialogueBaseUI>();
        this.m_DialogueUI.gameObject.SetActive(false);
        this.m_DialogueUI.Init((Dialogue) this);
        Canvas component = obj.GetComponent<Canvas>();
        component.gameObject.layer = LayerMask.NameToLayer("UI");
        component.renderMode = RenderMode.ScreenSpaceCamera;
        component.worldCamera = Singleton<UICameraManager>.instance.uiCamera;
        component.sortingOrder = this.dialogueData.ConfigSht.sort;
      }
    }));
  }

  protected override void RecycleDialogueUI()
  {
    if (this.dialogueUIEntity != null)
    {
      EntityExtension.HideEntityWithLoading(this.dialogueUIEntity.Id);
      this.dialogueUIEntity.BeObject = (CommonEntityObject) null;
      this.dialogueUIEntity = (CommonEntityData) null;
    }
    base.RecycleDialogueUI();
  }
}
