// Decompiled with JetBrains decompiler
// Type: FIMSpace.FOptimizing.OptimizersScriptablesCleaner
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace FIMSpace.FOptimizing;

[AddComponentMenu("FImpossible Creations/Optimizers 2/Optimizers Scriptables Cleaner")]
public class OptimizersScriptablesCleaner : MonoBehaviour
{
  public GameObject PrefabWithOptimizers;

  private void Reset() => this.PrefabWithOptimizers = this.gameObject;
}
