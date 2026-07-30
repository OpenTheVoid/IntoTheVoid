// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Map.QuestIconGroup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TPS.RunTime.Battle;
using TPS.RunTime.GameEvent;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Map;

public class QuestIconGroup : MiniMapIconGroupBase
{
  private HashSet<int> destroyList;
  private GameSettingManager.GameSettingFieldObserver obsever;
  private bool isHideMapIconUnderA;

  public override void Init()
  {
    base.Init();
    this.destroyList = new HashSet<int>();
    this.obsever = Singleton<GameSettingManager>.GetInstance().ObserveSettingField(GameSettingTag.GamePlay, 8, (Action<object>) (value => this.isHideMapIconUnderA = (bool) value));
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.RegisterEvent<EntityUnit, int, Vector3, bool, bool>("UIQuestIcon", (ShowUIEvent));
  }

  public override void UnInit()
  {
    base.UnInit();
    this.destroyList?.Clear();
    this.destroyList = (HashSet<int>) null;
    this.obsever?.Release();
    this.obsever = (GameSettingManager.GameSettingFieldObserver) null;
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.UnregisterEvent<EntityUnit, int, Vector3, bool, bool>("UIQuestIcon", (ShowUIEvent));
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
      EntityUnit unit = Singleton<EntityManager>.GetInstance().GetUnit(uid);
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

  private void ShowUIEvent(
    EntityUnit entityUnit,
    int resID,
    Vector3 scale,
    bool isArea,
    bool isFollow)
  {
    if (entityUnit == null || (UnityEngine.Object) entityUnit.beObject == (UnityEngine.Object) null || !entityUnit.beObject.Available || this.iconDic.ContainsKey(entityUnit.UID))
      return;
    string path = "";
    if (!ResourceSheetMananger.GetPath(resID, ref path))
      return;
    QuestIconObject iconObject = ReferencePool.Acquire<QuestIconObject>();
    iconObject.Init((BeUnit) entityUnit, resID, this.iconContent, (TPSFramework.CreateBeObjectSuccessCallback) (entityObject =>
    {
      Vector3 localScale = entityObject.transform.localScale;
      localScale.Scale(scale);
      entityObject.transform.localScale = localScale;
      iconObject.orinScale = localScale;
    }));
    iconObject.isArea = isArea;
    iconObject.isFollow = isFollow;
    this.iconDic.Add(entityUnit.UID, (IconObject) iconObject);
  }

  protected override bool ShowCond(BeUnit beUnit, Vector2 yRange)
  {
    if (!(beUnit is EntityUnit entityUnit))
      return false;
    EntityObject beObject = entityUnit.beObject;
    if (!beObject.Available || !beObject.showInMap || ((double) beObject.transform.position.y < (double) yRange.x ? 1 : ((double) beObject.transform.position.y >= (double) yRange.y ? 1 : 0)) != 0)
      return false;
    float sqrMagnitude = (this._cachedCharacterPos - beObject.transform.position).sqrMagnitude;
    if ((double) beObject.maxShowDistance > 0.0 && (double) sqrMagnitude > (double) beObject.maxShowDistance * (double) beObject.maxShowDistance || (double) entityUnit.GetAttrValue(AttributeType.EntityMiniMapIconType, AttributeStateType.Final, false) > 0.0 && (double) sqrMagnitude > (double) this._dropsRadarRange * (double) this._dropsRadarRange)
      return false;
    if (this.isHideMapIconUnderA && entityUnit.Userdata is Tuple<int, int> userdata)
    {
      ItemSht itemSht = Singleton<ExcelDataLoader>.instance.Get<ItemSht>(userdata.Item1);
      if (itemSht != null && itemSht.Rare < 3)
        return false;
    }
    return true;
  }
}
