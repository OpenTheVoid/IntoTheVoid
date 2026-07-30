// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Items.Actions.Magic.ImpactActions.Ricochet
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Objects.ItemAssist;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Items.Actions.Magic.ImpactActions;

public class Ricochet : ImpactAction
{
  [Tooltip("The radius of the ricochet.")]
  [SerializeField]
  protected float m_Radius = 10f;
  [Tooltip("The maximum number of ricochets that can occur from a single cast. Set to -1 to disable.")]
  [SerializeField]
  protected int m_MaxChainCount = 1;
  [Tooltip("The maximum number of objects that the ricochet can detect.")]
  [SerializeField]
  protected int m_MaxCollisionCount = 50;
  private CharacterLayerManager m_CharacterLayerManager;
  private Collider[] m_HitColliders;
  private Dictionary<uint, int> m_ChainCountMap = new Dictionary<uint, int>();

  public float Radius
  {
    get => this.m_Radius;
    set => this.m_Radius = value;
  }

  public int MaxChainCount
  {
    get => this.m_MaxChainCount;
    set => this.m_MaxChainCount = value;
  }

  public override void Initialize(GameObject character, MagicItem magicItem, int index)
  {
    base.Initialize(character, magicItem, index);
    this.m_CharacterLayerManager = GameObjectExtensions.GetCachedComponent<CharacterLayerManager>(character);
    this.m_HitColliders = new Collider[this.m_MaxCollisionCount];
  }

  protected override void ImpactInternal(
    uint castID,
    GameObject source,
    GameObject target,
    RaycastHit hit)
  {
    int num1;
    if (this.m_ChainCountMap.TryGetValue(castID, out num1))
    {
      if (this.m_MaxChainCount != -1 && num1 >= this.m_MaxChainCount)
        return;
      this.m_ChainCountMap[castID] = num1 + 1;
    }
    else
      this.m_ChainCountMap.Add(castID, 1);
    int num2 = Physics.OverlapSphereNonAlloc(hit.point, this.m_Radius, this.m_HitColliders, (int) this.m_MagicItem.DetectLayers, QueryTriggerInteraction.Ignore);
    for (int index1 = 0; index1 < num2; ++index1)
    {
      Transform transform = this.m_HitColliders[index1].transform;
      if (!this.HasImpacted(transform))
      {
        bool flag = false;
        PivotOffset cachedComponent;
        Vector3 vector3 = !((Object) (cachedComponent = GameObjectExtensions.GetCachedComponent<PivotOffset>(transform.gameObject)) != (Object) null) ? transform.position : transform.TransformPoint(cachedComponent.Offset);
        RaycastHit hitInfo;
        if (Physics.Linecast(hit.point, vector3, out hitInfo, this.m_CharacterLayerManager.IgnoreInvisibleCharacterWaterLayers, QueryTriggerInteraction.Ignore) && hitInfo.transform.IsChildOf(transform))
          flag = true;
        if (flag)
        {
          Vector3 normalized = (vector3 - hit.point).normalized;
          for (int index2 = 0; index2 < this.m_MagicItem.CastActions.Length; ++index2)
            this.m_MagicItem.CastActions[index2].Cast(source.transform, normalized, vector3);
        }
      }
    }
  }

  public override void Reset(uint castID)
  {
    base.Reset(castID);
    if (!this.m_ChainCountMap.ContainsKey(castID))
      return;
    this.m_ChainCountMap[castID] = 0;
  }
}
