// Decompiled with JetBrains decompiler
// Type: InteractButtonEx
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public static class InteractButtonEx
{
  public static void SafeSetReferenceID(this ICreateInteractButton[] interactButton, int uid)
  {
    if (interactButton == null)
      return;
    foreach (ICreateInteractButton createInteractButton in interactButton)
      createInteractButton?.SafeSetReferenceID(uid);
  }

  public static ICreateInteractButton[] Copy(this ICreateInteractButton[] interactButton)
  {
    if (interactButton == null)
      return (ICreateInteractButton[]) null;
    ICreateInteractButton[] createInteractButtonArray = new ICreateInteractButton[interactButton.Length];
    for (int index = 0; index < interactButton.Length; ++index)
    {
      if (interactButton[index] != null)
        createInteractButtonArray[index] = interactButton[index]?.Copy();
    }
    return createInteractButtonArray;
  }

  public static void Release(this ICreateInteractButton[] interactButton)
  {
    if (interactButton == null)
      return;
    for (int index = 0; index < interactButton.Length; ++index)
    {
      if (interactButton[index] != null)
      {
        ICreateInteractButton reference = interactButton[index];
        if (reference != null)
          ((IReference) reference).Release();
      }
    }
  }
}
