// Decompiled with JetBrains decompiler
// Type: EnterDialogueMode
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MyInk;
using System;
using TPS.RunTime;
using TPSData;

#nullable disable
public class EnterDialogueMode : 
  INpcModifier,
  IDynamicEditorInit,
  IDynamicReference,
  IDynamicCopy<INpcModifier>,
  IReference
{
  public SharedPInt FungusID;

  public void SafeSetReferenceID(int uid) => this.FungusID?.SafeSetReferenceID(uid);

  public INpcModifier Copy()
  {
    EnterDialogueMode enterDialogueMode = ReferencePool.Acquire<EnterDialogueMode>();
    enterDialogueMode.FungusID = this.FungusID?.Copy();
    return (INpcModifier) enterDialogueMode;
  }

  public void Clear()
  {
    SharedPInt fungusId = this.FungusID;
    if (fungusId == null)
      return;
    ((IReference) fungusId).Release();
  }

  public void Modifier(BeUnit unit)
  {
    if (this.FungusID.Value <= 0)
    {
      LogManager.LogError($"@策划 对话ID配置错误 index={this.FungusID.Value}");
    }
    else
    {
      FungusSht fungusSht = Singleton<ExcelDataLoader>.instance.Get<FungusSht>(this.FungusID.Value);
      if (fungusSht == null || (UnityEngine.Object) MonoSingleton<DialogueManager>.Instance == (UnityEngine.Object) null || !(unit is InteractiveUnit))
        return;
      MonoSingleton<DialogueManager>.Instance.EnterDialogue(fungusSht, (Action) null);
    }
  }

  public void EditorInit()
  {
  }
}
