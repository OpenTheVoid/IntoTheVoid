// Decompiled with JetBrains decompiler
// Type: MobileUICtrlTool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.OdinInspector;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class MobileUICtrlTool : SerializedMonoBehaviour
{
  public List<MobileData> configs;
  public bool testMobile;

  private void Start()
  {
    if (LinqExtensions.IsNullOrEmpty<MobileData>((IList<MobileData>) this.configs) || !Application.isMobilePlatform)
      return;
    this.configs.ForEach((Action<MobileData>) (x => x.DealWithObj()));
  }

  private void OnDestroy() => this.configs?.Clear();
}
