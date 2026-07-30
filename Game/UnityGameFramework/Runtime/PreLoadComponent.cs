// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.PreLoadComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.PreLoad;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

[DisallowMultipleComponent]
[AddComponentMenu("Game Framework/PreLoad")]
public class PreLoadComponent : GameFrameworkComponent
{
  private IPreLoadManager m_PreLoadManager;

  protected override void Awake()
  {
    base.Awake();
    this.m_PreLoadManager = GameFrameworkEntry.GetModule<IPreLoadManager>();
    if (this.m_PreLoadManager != null)
      return;
    Log.Fatal("PreLoad manager is invalid.");
  }
}
