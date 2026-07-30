// Decompiled with JetBrains decompiler
// Type: DissolveScript
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.OdinInspector;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class DissolveScript : SerializedMonoBehaviour
{
  public List<IDissolveConfig> DissolveConfigs;
  [SerializeField]
  private int selectIndex;
  protected bool initial;

  protected virtual void Initial()
  {
    if (LinqExtensions.IsNullOrEmpty<IDissolveConfig>((IList<IDissolveConfig>) this.DissolveConfigs))
    {
      LogManager.LogError("@策划 溶解没有配置Index数据 name=" + ((Component) this).gameObject.name);
    }
    else
    {
      foreach (IDissolveConfig dissolveConfig in this.DissolveConfigs)
        dissolveConfig?.Initial(((Component) this).gameObject);
      this.initial = true;
    }
  }

  public virtual void StartDissolve(
    DissolveInteractionType disType = DissolveInteractionType.Normal,
    int dissolveInv = 0,
    int index = 0,
    Action endAct = null,
    float timeScale = 1f,
    float dissolveTime = -1f)
  {
    if (!this.initial)
      this.Initial();
    if (LinqExtensions.IsNullOrEmpty<IDissolveConfig>((IList<IDissolveConfig>) this.DissolveConfigs))
      return;
    if (index < 0 || index >= this.DissolveConfigs.Count)
      LogManager.LogError($"@策划 溶解索引越界 index={index},allLength={this.DissolveConfigs.Count}");
    else
      this.DissolveConfigs[index].StartDissolve(disType, dissolveInv, endAct, timeScale, dissolveTime);
  }

  public void StartWeaponDissolve(
    DissolveInteractionType disType = DissolveInteractionType.Normal,
    int index = 0,
    Action endAct = null,
    float timeScale = 1f,
    float dissolveTime = -1f)
  {
    if (!this.initial)
      this.Initial();
    if (LinqExtensions.IsNullOrEmpty<IDissolveConfig>((IList<IDissolveConfig>) this.DissolveConfigs))
      return;
    if (index < 0 || index >= this.DissolveConfigs.Count)
    {
      LogManager.LogError($"@策划 溶解索引越界 index={index},allLength={this.DissolveConfigs.Count}");
    }
    else
    {
      if (!(this.DissolveConfigs[index] is CharacterDissolveConfig dissolveConfig))
        return;
      dissolveConfig.StartWeaponDissolve(disType, endAct, timeScale, dissolveTime);
    }
  }

  public void ResetDissollve()
  {
    List<IDissolveConfig> dissolveConfigs = this.DissolveConfigs;
    // ISSUE: explicit non-virtual call
    if ((dissolveConfigs != null ? ((dissolveConfigs.Count) > 0 ? 1 : 0) : 0) == 0)
      return;
    foreach (IDissolveConfig dissolveConfig in this.DissolveConfigs)
      dissolveConfig?.ResetDissolve();
  }
}
