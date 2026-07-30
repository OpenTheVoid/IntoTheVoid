// Decompiled with JetBrains decompiler
// Type: BtnUITool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public abstract class BtnUITool : MonoBehaviour
{
  [SerializeField]
  protected BtnData[] btnAniConfig;

  public void Play(BtnUIState btnState)
  {
    if (LinqExtensions.IsNullOrEmpty<BtnData>((IList<BtnData>) this.btnAniConfig) || Array.Find<BtnData>(this.btnAniConfig, (Predicate<BtnData>) (x => x.btnState == btnState)) == null)
      return;
    for (int index = 0; index < this.btnAniConfig.Length; ++index)
    {
      BtnData btnData = this.btnAniConfig[index];
      if ((btnData != null ? (btnData.btnState == btnState ? 1 : 0) : 0) != 0)
        this.btnAniConfig[index].Play();
      else
        this.btnAniConfig[index].Stop();
    }
  }

  public void StopAll()
  {
    if (LinqExtensions.IsNullOrEmpty<BtnData>((IList<BtnData>) this.btnAniConfig))
      return;
    for (int index = 0; index < this.btnAniConfig.Length; ++index)
      this.btnAniConfig[index]?.Stop();
  }

  protected virtual void Awake()
  {
    if (LinqExtensions.IsNullOrEmpty<BtnData>((IList<BtnData>) this.btnAniConfig))
      return;
    foreach (BtnData btnData in this.btnAniConfig)
    {
      if (btnData != null)
      {
        if (btnData.defaultPlay)
          btnData.Play();
        else
          btnData.Stop();
      }
    }
  }

  protected abstract void Start();

  protected abstract void OnDestroy();
}
