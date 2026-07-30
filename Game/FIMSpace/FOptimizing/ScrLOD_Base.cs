// Decompiled with JetBrains decompiler
// Type: FIMSpace.FOptimizing.ScrLOD_Base
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace FIMSpace.FOptimizing;

public abstract class ScrLOD_Base : ScriptableObject
{
  public abstract ILODInstance GetLODInstance();

  public abstract ScrLOD_Base CreateNewScrCopy();

  public abstract ScrLOD_Base GetScrLODInstance();

  public virtual ScriptableLODsController GenerateLODController(
    Component target,
    ScriptableOptimizer optimizer)
  {
    return (ScriptableLODsController) null;
  }
}
