// Decompiled with JetBrains decompiler
// Type: Exploder.Utils.ExploderSingleton
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using UnityEngine;

#nullable disable
namespace Exploder.Utils;

public class ExploderSingleton : MonoBehaviour
{
  [Obsolete("ExploderInstance is obsolete, please use Instance instead.")]
  public static ExploderObject ExploderInstance;
  public static ExploderObject Instance;

  private void Awake()
  {
    ExploderSingleton.Instance = this.gameObject.GetComponent<ExploderObject>();
    ExploderSingleton.ExploderInstance = ExploderSingleton.Instance;
  }
}
