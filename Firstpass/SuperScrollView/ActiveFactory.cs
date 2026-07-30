// Decompiled with JetBrains decompiler
// Type: SuperScrollView.ActiveFactory
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SuperScrollView;

public class ActiveFactory
{
  private static Dictionary<SubItemActiveType, IItemActive> activeDict = new Dictionary<SubItemActiveType, IItemActive>()
  {
    {
      SubItemActiveType.Active,
      (IItemActive) new ActiveType()
    },
    {
      SubItemActiveType.Scale,
      (IItemActive) new ScaleType()
    },
    {
      SubItemActiveType.CanvasGroup,
      (IItemActive) new CGType()
    }
  };

  public static void SetItemState(Transform target, SubItemActiveType type, bool isShow)
  {
    IItemActive itemActive;
    if (!(bool) (Object) target || !ActiveFactory.activeDict.TryGetValue(type, out itemActive))
      return;
    itemActive.ShowOrHideItem(target, isShow);
  }
}
