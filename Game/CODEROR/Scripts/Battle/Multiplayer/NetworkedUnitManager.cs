// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Multiplayer.NetworkedUnitManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using JetBrains.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.Battle.Multiplayer;

public class NetworkedUnitManager
{
  public Dictionary<int, NetworkedEntity> NetworkedUnits = new Dictionary<int, NetworkedEntity>(4);
  private Dictionary<BeUnit, NetworkedEntity> _beunitToNetworkedUnits = new Dictionary<BeUnit, NetworkedEntity>(4);
  private Dictionary<GameObject, NetworkedEntity> _goToNetworkedUnits = new Dictionary<GameObject, NetworkedEntity>(4);
  private Dictionary<EnemyUnit, NetworkedEntity> _enemyToNetworkedUnits = new Dictionary<EnemyUnit, NetworkedEntity>(4);
  private List<CharacterUnit> m_AllCharacter = new List<CharacterUnit>();
  private int cleanUpCount;

  public int Count => this.NetworkedUnits.Count;

  public int GetPlayerUnitCount()
  {
    return this.NetworkedUnits.Count<KeyValuePair<int, NetworkedEntity>>((Func<KeyValuePair<int, NetworkedEntity>, bool>) (pair => pair.Value.unit.IsNetworkedPlayer()));
  }

  public void IterateEnemyUnits(Action<NetworkedEntity, EnemyUnit> foo)
  {
    foreach (KeyValuePair<EnemyUnit, NetworkedEntity> enemyToNetworkedUnit in this._enemyToNetworkedUnits)
    {
      enemyToNetworkedUnit.Deconstruct(out EnemyUnit enemyUnit1, out NetworkedEntity networkedEntity1);
      EnemyUnit enemyUnit2 = enemyUnit1;
      NetworkedEntity networkedEntity2 = networkedEntity1;
      if (!enemyUnit2.Invalid())
        foo(networkedEntity2, enemyUnit2);
    }
  }

  public int GetNetworkedId(BeUnit a)
  {
    if (a is PlayerUnit playerUnit)
      return playerUnit.NetworkedId;
    NetworkedEntity networkedEntity;
    return this._beunitToNetworkedUnits.TryGetValue(a, out networkedEntity) ? networkedEntity.NetworkedId : 0;
  }

  public int GetNetworkedId(GameObject obj)
  {
    NetworkedEntity networkedEntity;
    return this._goToNetworkedUnits.TryGetValue(obj, out networkedEntity) ? networkedEntity.NetworkedId : 0;
  }

  public NetworkedEntity GetNetworkedEntity(int id)
  {
    return this.NetworkedUnits.ContainsKey(id) ? this.NetworkedUnits[id] : (NetworkedEntity) null;
  }

  public BeUnit GetUnit(int id)
  {
    if (id == Singleton<RoomManagerDemo>.instance.myNetworkedId || id == 0)
      return (BeUnit) Singleton<CharacterManager>.instance.Character;
    return this.NetworkedUnits.ContainsKey(id) ? this.NetworkedUnits[id].unit : (BeUnit) null;
  }

  public void IteratePlayerUnits(Action<NetworkedEntity, PlayerUnit> foo)
  {
    foreach (NetworkedEntity networkedEntity in this.NetworkedUnits.Values)
    {
      if (networkedEntity.unit is PlayerUnit unit)
        foo(networkedEntity, unit);
    }
  }

  public IReadOnlyList<CharacterUnit> GetAllCharacter()
  {
    return (IReadOnlyList<CharacterUnit>) this.m_AllCharacter;
  }

  public bool Contains(int id) => this.NetworkedUnits.ContainsKey(id);

  public bool TryGetValue(int id, out NetworkedEntity ne)
  {
    return this.NetworkedUnits.TryGetValue(id, out ne);
  }

  [CanBeNull]
  public NetworkedEntity Get(int id)
  {
    NetworkedEntity networkedEntity;
    return this.NetworkedUnits.TryGetValue(id, out networkedEntity) ? networkedEntity : (NetworkedEntity) null;
  }

  public bool TryGetCharacterUnit(int id, out CharacterUnit p)
  {
    NetworkedEntity networkedEntity;
    if (this.NetworkedUnits.TryGetValue(id, out networkedEntity) && networkedEntity.unit is CharacterUnit unit)
    {
      p = unit;
      return true;
    }
    p = (CharacterUnit) null;
    return false;
  }

  public bool TryGetPlayerUnit(int id, out PlayerUnit p)
  {
    NetworkedEntity networkedEntity;
    if (this.NetworkedUnits.TryGetValue(id, out networkedEntity) && networkedEntity.unit is PlayerUnit unit)
    {
      p = unit;
      return true;
    }
    p = (PlayerUnit) null;
    return false;
  }

  public bool TryRmUnit(int id, out NetworkedEntity ne)
  {
    if (!this.NetworkedUnits.TryGetValue(id, out ne))
      return false;
    this.NetworkedUnits.Remove(id);
    if (ne.unit != null)
    {
      this._beunitToNetworkedUnits.Remove(ne.unit);
      if (ne.unit is EnemyUnit unit)
        this._enemyToNetworkedUnits.Remove(unit);
    }
    return true;
  }

  public void ClearUnits()
  {
    foreach (KeyValuePair<int, NetworkedEntity> networkedUnit in this.NetworkedUnits)
    {
      if (!networkedUnit.Value.unit.isDestroyed && networkedUnit.Key != Singleton<RoomManagerDemo>.instance.myNetworkedId)
        networkedUnit.Value.OnDestroy();
    }
    this.NetworkedUnits.Clear();
    this._beunitToNetworkedUnits.Clear();
    this._goToNetworkedUnits.Clear();
    this._enemyToNetworkedUnits.Clear();
  }

  public void DestroyUnit(int id)
  {
    NetworkedEntity ne;
    if (!this.TryRmUnit(id, out ne) || ne.unit.isDestroyed)
      return;
    ne.OnDestroy();
  }

  public bool TryRmPlayerUnit(int id, out PlayerUnit p)
  {
    if (!this.TryGetPlayerUnit(id, out p))
      return false;
    this.NetworkedUnits.Remove(id);
    this._beunitToNetworkedUnits.Remove((BeUnit) p);
    return true;
  }

  public NetworkedEntity RegisterNetworkedUnit(int id, BeUnit unit)
  {
    if (unit is InteractiveUnit interactiveUnit)
      interactiveUnit.isNetworkedInteractiveUnit = true;
    if (this.NetworkedUnits.ContainsKey(id))
      return this.NetworkedUnits[id];
    NetworkedEntity entity = new NetworkedEntity(id, unit);
    this.NetworkedUnits[id] = entity;
    this._beunitToNetworkedUnits[unit] = entity;
    entity.OnInitCB((Action<GameObject>) (go =>
    {
      if (!((UnityEngine.Object) go != (UnityEngine.Object) null))
        return;
      this._goToNetworkedUnits[go] = entity;
    }));
    entity.OnDestroyCB((Action<GameObject>) (go =>
    {
      if (!((UnityEngine.Object) go != (UnityEngine.Object) null))
        return;
      this._goToNetworkedUnits.Remove(go);
    }));
    if (unit is CharacterUnit characterUnit)
    {
      MultiplayerDamageReporter.RegisterPlayer(id);
      this.m_AllCharacter.Add(characterUnit);
    }
    if (unit is EnemyUnit key)
      this._enemyToNetworkedUnits.Add(key, entity);
    return entity;
  }

  public void CleanupExpiredEntity()
  {
    ++this.cleanUpCount;
    if (this.cleanUpCount < 500)
      return;
    this.cleanUpCount = 0;
    List<NetworkedEntity> networkedEntityList = (List<NetworkedEntity>) null;
    foreach (KeyValuePair<int, NetworkedEntity> networkedUnit in this.NetworkedUnits)
    {
      if (networkedUnit.Value.unit.isDestroyed)
      {
        if (networkedEntityList == null)
          networkedEntityList = new List<NetworkedEntity>();
        networkedEntityList.Add(networkedUnit.Value);
      }
    }
    if (networkedEntityList != null)
    {
      foreach (NetworkedEntity networkedEntity in networkedEntityList)
      {
        this.NetworkedUnits.Remove(networkedEntity.NetworkedId);
        this._beunitToNetworkedUnits.Remove(networkedEntity.unit);
        if (networkedEntity.unit is EnemyUnit unit)
          this._enemyToNetworkedUnits.Remove(unit);
      }
    }
    List<GameObject> gameObjectList = (List<GameObject>) null;
    foreach (KeyValuePair<GameObject, NetworkedEntity> goToNetworkedUnit in this._goToNetworkedUnits)
    {
      if (goToNetworkedUnit.Value.unit.isDestroyed)
      {
        if (gameObjectList == null)
          gameObjectList = new List<GameObject>();
        gameObjectList.Add(goToNetworkedUnit.Key);
      }
    }
    if (gameObjectList == null)
      return;
    foreach (GameObject key in gameObjectList)
      this._goToNetworkedUnits.Remove(key);
  }

  public void OnUpdate() => this.CleanupExpiredEntity();
}
