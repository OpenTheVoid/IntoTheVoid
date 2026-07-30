// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Map.AlliedIconGroup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Map;

public class AlliedIconGroup : MiniMapIconGroupBase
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
    foreach (KeyValuePair<int, IconObject> keyValuePair in this.iconDic)
    {
      int num;
      IconObject iconObject1;
      keyValuePair.Deconstruct(out num, out iconObject1);
      int uid = num;
      IconObject iconObject2 = iconObject1;
      AlliedUnit unit = Singleton<AlliedManager>.GetInstance().GetUnit(uid);
      if (unit == null || unit.Invalid())
      {
        this.destroyList.Add(uid);
      }
      else
      {
        bool visible = this.ShowCond((BeUnit) unit, yRange);
        iconObject2.SetVisible(visible);
        if (visible)
        {
          float offsetAngle = this.root.eulerAngles.z - this.iconContent.eulerAngles.z;
          iconObject2.UpdatePos(this._cachedCharacterPos, scale, this.maxWidth, this.maxHeight, offsetAngle);
        }
      }
    }
    IReadOnlyList<AlliedUnit> allUnit = Singleton<AlliedManager>.GetInstance().GetAllUnit();
    for (int index = 0; index < ((IReadOnlyCollection<AlliedUnit>) allUnit).Count; ++index)
    {
      AlliedUnit alliedUnit = allUnit[index];
      if (alliedUnit != null && !alliedUnit.Invalid() && this.ShowCond((BeUnit) alliedUnit, yRange) && !this.iconDic.ContainsKey(alliedUnit.UID))
      {
        AlliedSht alliedSht = alliedUnit.AlliedSht;
        int miniMapIcon = alliedSht != null ? alliedSht.MiniMapIcon : 0;
        if (miniMapIcon > 0)
        {
          string path = "";
          if (ResourceSheetMananger.GetPath(miniMapIcon, ref path))
          {
            if (count < 1)
              return 0;
            --count;
            IconObject iconObject = ReferencePool.Acquire<IconObject>();
            iconObject.Init((BeUnit) alliedUnit, miniMapIcon, this.iconContent);
            this.iconDic.Add(alliedUnit.UID, iconObject);
            float offsetAngle = this.root.eulerAngles.z - this.iconContent.eulerAngles.z;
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
    if (!(beUnit is AlliedUnit alliedUnit) || alliedUnit.OriginalCreator.IsNetworkedPlayer())
      return false;
    AlliedObject beObject = alliedUnit.beObject;
    if (!beObject.Visible || ((double) beObject.transform.position.y < (double) yRange.x ? 1 : ((double) beObject.transform.position.y >= (double) yRange.y ? 1 : 0)) != 0)
      return false;
    Vector3 vector3 = beObject.transform.position - this._cachedCharacterPos;
    RoomSht roomSht = Singleton<MapManager>.instance.activeRoom?.roomSht;
    if (roomSht != null)
    {
      float num = (double) roomSht.FrameRadarRangeScaleControl > 0.0 ? roomSht.FrameRadarRangeScaleControl : 1f;
      if ((double) vector3.magnitude > (double) this._monsterRadarRange * (double) num)
        return false;
    }
    return true;
  }
}
