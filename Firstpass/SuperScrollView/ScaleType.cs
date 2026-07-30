// Decompiled with JetBrains decompiler
// Type: SuperScrollView.ScaleType
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace SuperScrollView;

public class ScaleType : IItemActive
{
  public void ShowOrHideItem(Transform target, bool isShow)
  {
    int num = isShow ? 1 : 0;
    target.localScale = new Vector3((float) num, (float) num, (float) num);
  }
}
