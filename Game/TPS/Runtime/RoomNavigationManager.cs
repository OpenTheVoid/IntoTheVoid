// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.RoomNavigationManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.RunTime.Battle;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class RoomNavigationManager : BattleSingletonBase<RoomNavigationManager>
{
  private Dictionary<int, CommonEntityData> NavigationPrefabDic = new Dictionary<int, CommonEntityData>();

  public override void OnEnter()
  {
    if (this.NavigationPrefabDic == null)
      this.NavigationPrefabDic = new Dictionary<int, CommonEntityData>();
    this.NavigationPrefabDic.Clear();
    base.OnEnter();
  }

  protected override void OnExit()
  {
    this.NavigationPrefabDic.Clear();
    base.OnExit();
  }

  public void Create(int excelID, bool hide)
  {
    if (this.NavigationPrefabDic == null)
      this.NavigationPrefabDic = new Dictionary<int, CommonEntityData>();
    if (hide)
    {
      CommonEntityData commonEntityData;
      if (!this.NavigationPrefabDic.TryGetValue(excelID, out commonEntityData) || (Object) commonEntityData.BeObject == (Object) null)
        return;
      DrawPathAnimation component = commonEntityData.BeObject.gameObject.GetComponent<DrawPathAnimation>();
      if (!((Object) component != (Object) null))
        return;
      component.Active = false;
    }
    else
    {
      CommonEntityData commonEntityData1;
      if (this.NavigationPrefabDic.TryGetValue(excelID, out commonEntityData1))
      {
        if ((Object) commonEntityData1.BeObject == (Object) null)
          return;
        DrawPathAnimation component = commonEntityData1.BeObject.gameObject.GetComponent<DrawPathAnimation>();
        if (!((Object) component != (Object) null))
          return;
        component.Active = true;
      }
      else
      {
        CommonEntityData commonEntityData2 = EntityExtension.ShowCommonEntity(excelID, (TPSFramework.CreateBeObjectSuccessCallback) null);
        this.NavigationPrefabDic.Add(excelID, commonEntityData2);
      }
    }
  }
}
