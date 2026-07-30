// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Items.Actions.Magic.ImpactActions.ImpactAction
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.StateSystem;
using Opsive.UltimateCharacterController.Utility;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Scripting;

#nullable disable
namespace Opsive.UltimateCharacterController.Items.Actions.Magic.ImpactActions;

[Preserve]
[AllowDuplicateTypes]
[Serializable]
public abstract class ImpactAction : StateObject
{
  protected MagicItem m_MagicItem;
  protected int m_Index;
  private Dictionary<uint, HashSet<Transform>> m_ImpactedObjectsMap = new Dictionary<uint, HashSet<Transform>>();
  private HashSet<Transform> m_ImpactedObjects;

  public virtual void Initialize(GameObject character, MagicItem magicItem, int index)
  {
    this.Initialize(character);
    this.m_MagicItem = magicItem;
    this.m_Index = index;
  }

  public void Impact(uint castID, GameObject source, GameObject target, RaycastHit hit)
  {
    if (!this.m_MagicItem.ContinuousCast)
    {
      if (!this.m_ImpactedObjectsMap.TryGetValue(castID, out this.m_ImpactedObjects))
      {
        this.m_ImpactedObjects = new HashSet<Transform>();
        this.m_ImpactedObjectsMap.Add(castID, this.m_ImpactedObjects);
      }
      if (this.m_ImpactedObjects.Contains(target.transform))
        return;
      this.m_ImpactedObjects.Add(target.transform);
    }
    this.ImpactInternal(castID, source, target, hit);
  }

  protected abstract void ImpactInternal(
    uint castID,
    GameObject source,
    GameObject target,
    RaycastHit hit);

  protected bool HasImpacted(Transform obj)
  {
    return this.m_ImpactedObjects != null && this.m_ImpactedObjects.Contains(obj);
  }

  public virtual void Reset(uint castID)
  {
    HashSet<Transform> transformSet;
    if (!this.m_ImpactedObjectsMap.TryGetValue(castID, out transformSet))
      return;
    transformSet.Clear();
  }

  public virtual void OnDestroy()
  {
  }
}
