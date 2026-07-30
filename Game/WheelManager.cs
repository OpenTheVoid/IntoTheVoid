// Decompiled with JetBrains decompiler
// Type: WheelManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Character.Abilities;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.Lua;
using TPS.RunTime;
using TPS.RunTime.Skill;
using TPSData;
using UnityEngine;
using XLua;

#nullable disable
[LuaCallCSharp(GenFlag.No)]
public class WheelManager : Singleton<WheelManager>
{
  private HashSet<int> _buildEntityList;
  private Dictionary<int, List<EntityUnit>> stayEntityList;
  private readonly List<GridSquare[]> _gridSquares = new List<GridSquare[]>();
  private CoroutineHandle _handle;
  private List<SkillIndex> blockSkillBtns = new List<SkillIndex>();

  public override void Init()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent<EntityUnit>("EntityCharacterEnter", new Action<EntityUnit>(this.CharacterEnter));
    Opsive.Shared.Events.EventHandler.RegisterEvent<EntityUnit>("EntityCharacterExit", new Action<EntityUnit>(this.CharacterExit));
    base.Init();
    this._buildEntityList = Enumerable.ToHashSet<int>((IEnumerable<int>) GameConfigUtilities.TowerPowerEntity);
    this.stayEntityList = new Dictionary<int, List<EntityUnit>>();
  }

  public override void UnInit()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<EntityUnit>("EntityCharacterEnter", new Action<EntityUnit>(this.CharacterEnter));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<EntityUnit>("EntityCharacterExit", new Action<EntityUnit>(this.CharacterExit));
    base.UnInit();
  }

  public bool IsStayBuildArea() => true;

  public BuildStateType GetBuildState() => this.gridSelector.buildState;

  public bool GetIsPCPlatform() => true;

  private void CharacterEnter(EntityUnit entityUnit)
  {
    if (!this._buildEntityList.Contains(entityUnit.ExcelID))
      return;
    List<EntityUnit> entityUnitList;
    if (!this.stayEntityList.TryGetValue(entityUnit.ExcelID, out entityUnitList))
    {
      entityUnitList = new List<EntityUnit>();
      this.stayEntityList.Add(entityUnit.ExcelID, entityUnitList);
    }
    entityUnitList.Add(entityUnit);
    GlobalEvent.DispatchEvent("TowerBuildArea", (object) true);
  }

  private void CharacterExit(EntityUnit entityUnit)
  {
    List<EntityUnit> entityUnitList;
    if (!this._buildEntityList.Contains(entityUnit.ExcelID) || !this.stayEntityList.TryGetValue(entityUnit.ExcelID, out entityUnitList))
      return;
    entityUnitList.Remove(entityUnit);
    GlobalEvent.DispatchEvent("TowerBuildArea", (object) this.IsStayBuildArea());
  }

  public void Clear() => this.stayEntityList.Clear();

  private GridSelector gridSelector => GridBuilder2Manager.Instance.GridSelector;

  public bool isBuilding { get; private set; }

  public void InitGridSquareBuild()
  {
    GameObject gameObject = GameObject.Find("GridBuild");
    if (!(bool) (UnityEngine.Object) gameObject)
      return;
    foreach (Transform transform in gameObject.transform.Find("Grids"))
    {
      foreach (Component component in transform)
        this._gridSquares.Add(component.GetComponentsInChildren<GridSquare>());
    }
  }

  public void WheelCreateTower(
    int alliedLevelID,
    ItemData itemData,
    CreateBeObjectSuccessCallback callBack = null)
  {
    Singleton<WheelManager2>.instance.WheelCreateTower(alliedLevelID, itemData, callBack);
  }

  public void Build()
  {
    if (!(bool) (UnityEngine.Object) this.gridSelector)
      return;
    this.gridSelector.SingleAndMultipleClickBuild();
  }

  public void CancelBuild()
  {
    if (!(bool) (UnityEngine.Object) this.gridSelector || !this.gridSelector.enabled)
      return;
    this.gridSelector.ReturnAlreadyPlacedObjectOrDeselect();
  }

  public void RotatePreview()
  {
    if (!(bool) (UnityEngine.Object) this.gridSelector)
      return;
    this.gridSelector.RotatePreview();
  }

  private void ExitBuildState()
  {
    this.isBuilding = false;
    Timing.KillCoroutines(this._handle);
    foreach (GridSquare[] gridSquare in this._gridSquares)
    {
      foreach (Component component in gridSquare)
        component.gameObject.CustomActive(false);
    }
    this.SetUIEnable(true);
    this.gridSelector.enabled = false;
    this.gridSelector.CustomActive(false);
    GameEntry.Lua.CloseUIWindow(LuaWindowConfig.WheelBuildWindow);
  }

  private void BuildBefore()
  {
    this.UpdateGridBuildValid();
    this._handle = Timing.CallContinuously((float) int.MaxValue, new Action(this.UpdateGridBuildValid), MEC.Segment.LateUpdate);
    this.gridSelector.SetGridSquare(this._gridSquares[0][0]);
    this.isBuilding = true;
    this.gridSelector.enabled = true;
    this.gridSelector.CustomActive(true);
    this.SetUIEnable(false);
    GameEntry.Lua.OpenUIWindow(LuaWindowConfig.WheelBuildWindow);
  }

  private void UpdateGridBuildValid()
  {
    if (Singleton<CharacterManager>.instance.Character == null || Singleton<CharacterManager>.instance.Character.Invalid())
      return;
    Vector3 position = Singleton<CharacterManager>.instance.Character.beObject.gameObject.transform.position;
    foreach (GridSquare[] gridSquare in this._gridSquares)
    {
      bool bActive = false;
      foreach (Vector3 cornersPo in gridSquare[0].cornersPos)
      {
        if ((int) Mathf.Abs(Vector3.Distance(cornersPo, position)) <= 30)
        {
          bActive = true;
          break;
        }
      }
      foreach (Component component in gridSquare)
        component.gameObject.CustomActive(bActive);
    }
  }

  public void SetWheelUIEnable(bool beCanUse)
  {
    Singleton<SkillUIManager>.GetInstance().SetBtnActiveByFlag(SkillIndex.Skill_FocusState, beCanUse, SkillUIManager.ActiveControlFlag.Wheel);
    Singleton<SkillUIManager>.GetInstance().SetBtnActiveByFlag(SkillIndex.Skill_N, beCanUse, SkillUIManager.ActiveControlFlag.Wheel);
    foreach (CharacterUnit characterUnit in (IEnumerable<CharacterUnit>) Singleton<CharacterManager>.instance.GetAllUnit())
    {
      SkillAbility skillAbility1 = characterUnit.GetSkillAbility(SkillIndex.Skill_N);
      if (beCanUse)
        skillAbility1?.RemoveFlag(SkillFlag.BlockSkill);
      else
        skillAbility1?.AddFlag(SkillFlag.BlockSkill);
      SkillAbility skillAbility2 = characterUnit.GetSkillAbility(SkillIndex.Skill_T1);
      if (beCanUse)
        skillAbility2?.RemoveFlag(SkillFlag.BlockSkill);
      else
        skillAbility2?.AddFlag(SkillFlag.BlockSkill);
      SkillAbility skillAbility3 = characterUnit.GetSkillAbility(SkillIndex.Skill_T2);
      if (beCanUse)
        skillAbility3?.RemoveFlag(SkillFlag.BlockSkill);
      else
        skillAbility3?.AddFlag(SkillFlag.BlockSkill);
    }
  }

  private void SetUIEnable(bool beCanUse)
  {
    Singleton<SkillUIManager>.GetInstance().SetBtnActiveByFlag(SkillIndex.Skill_FocusState, beCanUse, SkillUIManager.ActiveControlFlag.Wheel);
    foreach (CharacterUnit characterUnit in (IEnumerable<CharacterUnit>) Singleton<CharacterManager>.instance.GetAllUnit())
    {
      if (characterUnit != null)
      {
        foreach (SkillAbility skillAbility in characterUnit.GetSkillAbilities())
        {
          if (skillAbility.m_SkillIndex != SkillIndex.Skill_Jump && skillAbility.m_SkillIndex != SkillIndex.Move_Joystick && skillAbility.m_SkillIndex != SkillIndex.Skill_LookTrackpad && skillAbility.m_SkillIndex != SkillIndex.Skill_FocusGear)
          {
            GameObject btnUI;
            if (characterUnit == Singleton<CharacterManager>.instance.Character && !beCanUse && Singleton<SkillUIManager>.GetInstance().TryGetBtnObjBySkillIndex(skillAbility.m_SkillIndex, out btnUI) && btnUI.gameObject.activeSelf)
            {
              Singleton<SkillUIManager>.GetInstance().SetBtnActiveByFlag(skillAbility.m_SkillIndex, false, SkillUIManager.ActiveControlFlag.Wheel);
              this.blockSkillBtns.Add(skillAbility.m_SkillIndex);
            }
            if (beCanUse)
              skillAbility?.RemoveFlag(SkillFlag.BlockSkill);
            else
              skillAbility?.AddFlag(SkillFlag.BlockSkill);
          }
        }
      }
    }
    if (!beCanUse)
      return;
    foreach (SkillIndex blockSkillBtn in this.blockSkillBtns)
      Singleton<SkillUIManager>.GetInstance().SetBtnActiveByFlag(blockSkillBtn, true, SkillUIManager.ActiveControlFlag.Wheel);
    this.blockSkillBtns.Clear();
  }

  public void ResetGridSquare()
  {
    Timing.KillCoroutines(this._handle);
    this._gridSquares.Clear();
    this.isBuilding = false;
  }

  private ObjectRemover objectRemover => GridBuilder2Manager.Instance.ObjectRemover;

  public void EnterRemoveMode()
  {
    this.CancelBuild();
    if ((bool) (UnityEngine.Object) GridBuilder2Manager.Instance.ObjectSelector)
      GridBuilder2Manager.Instance.ObjectSelector.DeselectObject();
    this.EnableRemoveMode();
    this.ChangeText();
  }

  public bool Remove(AlliedUnit alliedUnit) => Singleton<WheelManager2>.instance.Remove(alliedUnit);

  public void CancelRemove()
  {
    if ((bool) (UnityEngine.Object) this.objectRemover)
      this.objectRemover.CancelRemove();
    this.DisableRemoveMode();
    this.ChangeText();
  }

  private void DisableRemoveMode()
  {
    if (!(bool) (UnityEngine.Object) this.objectRemover)
      return;
    this.objectRemover.enabled = false;
  }

  private void EnableRemoveMode()
  {
    if (!(bool) (UnityEngine.Object) this.objectRemover)
      return;
    this.objectRemover.enabled = true;
  }

  public void ChangeText()
  {
    int num = (bool) (UnityEngine.Object) this.objectRemover ? 1 : 0;
  }
}
