// Decompiled with JetBrains decompiler
// Type: InteractionChoice
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPS.RunTime;

#nullable disable
public class InteractionChoice : IReference, IDynamicEditorInit
{
  public SharedPInt LanguagesID;
  public SharedPInt IconID;
  public SharedPInt LinkFungusID;
  public InteractionChoiceType ChoiceType;
  public string WindowName;
  public SharedPBool WithData;
  public Dictionary<string, int> DataDictionary;

  public void EditorInit()
  {
    this.LanguagesID = SharedPInt.Acquire();
    this.IconID = SharedPInt.Acquire();
    this.LinkFungusID = SharedPInt.Acquire();
    this.WithData = SharedPBool.Acquire();
  }

  public void SafeSetReferenceID(int uid)
  {
    this.LanguagesID?.SafeSetReferenceID(uid);
    this.IconID?.SafeSetReferenceID(uid);
    this.LinkFungusID?.SafeSetReferenceID(uid);
    this.WithData?.SafeSetReferenceID(uid);
  }

  public InteractionChoice Copy()
  {
    InteractionChoice interactionChoice = ReferencePool.Acquire<InteractionChoice>();
    interactionChoice.LanguagesID = this.LanguagesID?.Copy();
    interactionChoice.IconID = this.IconID?.Copy();
    interactionChoice.LinkFungusID = this.LinkFungusID?.Copy();
    interactionChoice.ChoiceType = this.ChoiceType;
    interactionChoice.WindowName = this.WindowName;
    interactionChoice.WithData = this.WithData?.Copy();
    interactionChoice.DataDictionary = this.DataDictionary;
    return interactionChoice;
  }

  public void Clear()
  {
    SharedPInt languagesId = this.LanguagesID;
    if (languagesId != null)
      ((IReference) languagesId).Release();
    SharedPInt iconId = this.IconID;
    if (iconId != null)
      ((IReference) iconId).Release();
    SharedPInt linkFungusId = this.LinkFungusID;
    if (linkFungusId == null)
      return;
    ((IReference) linkFungusId).Release();
  }
}
