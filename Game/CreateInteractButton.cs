// Decompiled with JetBrains decompiler
// Type: CreateInteractButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CommonInterface;
using GameFramework;
using Opsive.Shared.Events;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CreateInteractButton : 
  ICreateInteractButton,
  IDynamicReference,
  IDynamicCopy<ICreateInteractButton>,
  IReference
{
  public IResID ResID;
  public IStringText Text;

  public void SafeSetReferenceID(int uid)
  {
    this.ResID?.SafeSetReferenceID(uid);
    this.Text?.SafeSetReferenceID(uid);
  }

  public ICreateInteractButton Copy()
  {
    CreateInteractButton createInteractButton = ReferencePool.Acquire<CreateInteractButton>();
    createInteractButton.ResID = this.ResID?.Copy();
    createInteractButton.Text = this.Text?.Copy();
    return (ICreateInteractButton) createInteractButton;
  }

  public void Clear()
  {
    IResID resId = this.ResID;
    if (resId != null)
      ((IReference) resId).Release();
    IStringText text = this.Text;
    if (text == null)
      return;
    ((IReference) text).Release();
  }

  public void Invoke(EntityUnit entityUnit, int selectIndex)
  {
    int resID;
    string text;
    if (this.ResID == null || !this.ResID.TryGet(out resID) || this.Text == null || !this.Text.TryGet(out text))
      return;
    SelfObject characterObj = Singleton<CharacterManager>.instance.CharacterObj;
    if (!(bool) (Object) characterObj)
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<EntityUnit, int, string, int>((object) characterObj, "AddInteractButton", entityUnit, resID, text, selectIndex);
  }
}
