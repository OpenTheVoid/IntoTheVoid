// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Map.EnemyIconGroup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Map;

public class EnemyIconGroup : MiniMapIconGroupBase
{
  private HashSet<int> destroyList;

  public override void Init()
  {
    base.Init();
    this.destroyList = new HashSet<int>();
  }

  public override void UnInit()
  {
    base.UnInit();
    this.destroyList?.Clear();
    this.destroyList = (HashSet<int>) null;
  }

  public override void Clean()
  {
    base.Clean();
    this.destroyList?.Clear();
  }

  public override int UpdateIcons(float scale, int count, Vector2 yRange)
  {
    if (!this.CacheCharacter())
      return 0;
    this.destroyList.Clear();
    EnemyManager instance = Singleton<EnemyManager>.GetInstance();
    float offsetAngle = this.root.eulerAngles.z - this.iconContent.eulerAngles.z;
    foreach (KeyValuePair<int, IconObject> keyValuePair in this.iconDic)
    {
      int key = keyValuePair.Key;
      IconObject iconObject = keyValuePair.Value;
      EnemyUnit unit = instance.GetUnit(key);
      if (unit == null || unit.Invalid())
      {
        this.destroyList.Add(key);
      }
      else
      {
        bool visible = this.ShowCond((BeUnit) unit, yRange);
        iconObject.SetVisible(visible);
        if (visible)
          iconObject.UpdatePos(this._cachedCharacterPos, scale, this.maxWidth, this.maxHeight, offsetAngle);
      }
    }
    IReadOnlyList<EnemyUnit> allUnit = Singleton<EnemyManager>.GetInstance().GetAllUnit();
    for (int index = 0; index < ((IReadOnlyCollection<EnemyUnit>) allUnit).Count; ++index)
    {
      EnemyUnit enemyUnit = allUnit[index];
      if (enemyUnit != null && !enemyUnit.Invalid() && this.ShowCond((BeUnit) enemyUnit, yRange) && !this.iconDic.ContainsKey(enemyUnit.UID))
      {
        EnemySht enemySht = enemyUnit.EnemySht;
        int miniMapIcon1 = enemySht != null ? enemySht.MiniMapIcon : 0;
        EnemyLevelSht enemyLevelSht = enemyUnit.EnemyLevelSht;
        int miniMapIcon2 = enemyLevelSht != null ? enemyLevelSht.MiniMapIcon : 0;
        int resID = miniMapIcon2 > 0 ? miniMapIcon2 : miniMapIcon1;
        if (resID > 0)
        {
          string path = "";
          if (ResourceSheetMananger.GetPath(resID, ref path))
          {
            if (count < 1)
              return 0;
            --count;
            IconObject iconObject = ReferencePool.Acquire<IconObject>();
            iconObject.Init((BeUnit) enemyUnit, resID, this.iconContent);
            this.iconDic.Add(enemyUnit.UID, iconObject);
            iconObject.UpdatePos(this._cachedCharacterPos, scale, this.maxWidth, this.maxHeight, offsetAngle);
          }
        }
      }
    }
    foreach (int destroy in this.destroyList)
    {
      if (count < 1)
        return 0;
      --count;
      ((IReference) this.iconDic[destroy]).Release();
      this.iconDic.Remove(destroy);
    }
    return count;
  }

  protected override bool ShowCond(BeUnit beUnit, Vector2 yRange)
  {
    if (!(beUnit is EnemyUnit enemyUnit) || enemyUnit.EnemyLevelSht == null)
      return false;
    EnemyObject beObject = enemyUnit.beObject;
    if (!beObject.Visible)
      return false;
    Vector3 position = beObject.transform.position;
    float y = position.y;
    if ((double) y < (double) yRange.x || (double) y >= (double) yRange.y)
      return false;
    RoomSht roomSht = Singleton<MapManager>.instance.activeRoom?.roomSht;
    if (roomSht != null)
    {
      float num1 = (double) roomSht.FrameRadarRangeScaleControl > 0.0 ? roomSht.FrameRadarRangeScaleControl : 1f;
      if ((double) enemyUnit.GetAttrValue(AttributeType.EntityMiniMapIconType, AttributeStateType.Final, false) > 0.0)
      {
        float num2 = this._monsterRadarRange * num1;
        if ((double) (position - this._cachedCharacterPos).sqrMagnitude > (double) num2 * (double) num2)
          return false;
      }
    }
    return true;
  }
}
