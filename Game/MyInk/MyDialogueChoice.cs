// Decompiled with JetBrains decompiler
// Type: MyInk.MyDialogueChoice
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Ink.Runtime;

#nullable disable
namespace MyInk;

public struct MyDialogueChoice
{
  public readonly bool isInteractionChoice;
  public readonly int iconID;

  public string text { get; }

  public MyDialogueChoice(InteractionChoice interactionChoice)
  {
    this.text = LanguageManager.GetName(interactionChoice.LanguagesID.Value);
    this.iconID = interactionChoice.IconID.Value;
    this.isInteractionChoice = true;
  }

  public MyDialogueChoice(Choice choice)
  {
    this.text = choice.text;
    this.isInteractionChoice = false;
    this.iconID = 0;
  }
}
