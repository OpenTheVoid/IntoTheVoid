// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.WheelItem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Opsive.Shared.Events;
using Protos;
using System;
using TMPro;
using TPS.Lua;
using TPS.Net;
using TPS.RunTime.Battle;
using TPSData;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace TPS.RunTime;

public class WheelItem
{
  private int m_BeUnitID;
  private ItemType itemType;
  private ItemData m_ItemData;
  private Animator animator;
  private GameObject normalFrame;
  private GameObject lockFrame;
  private GameObject selectFrame;
  public RectTransform highLightRect;
  private Image icon;
  private Button selectButton;
  private TextMeshProUGUI cdText;
  private Image cdImage;
  private TextMeshProUGUI num;
  private int amount;
  private float m_CurCd;
  private float m_MaxCd;
  private float m_CdTimeStamp;

  public void Init(Transform transform, ItemData itemData)
  {
    Transform transform1 = transform.Find("Root");
    if ((UnityEngine.Object) transform1 == (UnityEngine.Object) null)
      return;
    this.animator = transform.GetComponent<Animator>();
    this.normalFrame = transform1.Find("Frame_Normal").gameObject;
    this.lockFrame = transform1.Find("Frame_Lock").gameObject;
    this.selectFrame = transform1.Find("Frame_Selected").gameObject;
    this.highLightRect = transform1.Find("Frame_Selected").GetComponent<RectTransform>();
    this.icon = transform1.Find("Icon").GetComponent<Image>();
    this.selectButton = transform1.Find("Button").GetComponent<Button>();
    this.selectButton.onClick.AddListener(new UnityAction(this.Select));
    this.cdText = transform1.Find("Frame_CD/CDText").GetComponent<TextMeshProUGUI>();
    this.cdImage = transform1.Find("Frame_CD").GetComponent<Image>();
    this.num = transform1.Find("Num").GetComponent<TextMeshProUGUI>();
    this.m_BeUnitID = 0;
    this.m_ItemData = itemData;
    this.InitByItemData(itemData);
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, float>("SupportCd", new Action<int, float>(this.SetCd));
  }

  public void UnInit()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, float>("SupportCd", new Action<int, float>(this.SetCd));
    this.itemType = ItemType.Null;
    this.m_ItemData = (ItemData) null;
    this.animator = (Animator) null;
    this.normalFrame = (GameObject) null;
    this.lockFrame = (GameObject) null;
    this.selectFrame = (GameObject) null;
    this.highLightRect = (RectTransform) null;
    this.icon.ReleaseImgSprite();
    this.icon = (Image) null;
    if ((UnityEngine.Object) this.selectButton != (UnityEngine.Object) null)
    {
      this.selectButton.onClick = (Button.ButtonClickedEvent) null;
      this.selectButton = (Button) null;
    }
    this.cdText = (TextMeshProUGUI) null;
    this.cdImage = (Image) null;
    this.num = (TextMeshProUGUI) null;
    this.amount = 0;
  }

  public void UpdateLogic()
  {
    this.m_CurCd = Mathf.Max(0.0f, this.m_CdTimeStamp - Singleton<FightDataManager>.GetInstance().BattleTime);
    if (!(bool) (UnityEngine.Object) this.animator)
      return;
    bool flag = (double) this.m_CurCd > 0.0;
    if (this.animator.GetBool(SkillButtonConfig.InCdBool) == flag)
      return;
    this.animator.SetBool(SkillButtonConfig.InCdBool, flag);
  }

  public void UpdateUI()
  {
    if ((bool) (UnityEngine.Object) this.cdText && (double) this.m_CurCd > 0.0)
    {
      if ((double) this.m_CurCd < 1.0)
        this.cdText.text = this.m_CurCd.ToString("f1");
      else
        this.cdText.text = this.m_CurCd.ToString("f0");
    }
    if (!(bool) (UnityEngine.Object) this.cdImage || (double) this.m_CurCd <= 0.0)
      return;
    this.cdImage.fillAmount = this.m_CurCd / this.m_MaxCd;
  }

  private void InitByItemData(ItemData itemData)
  {
    this.lockFrame.CustomActive(false);
    this.icon.CustomActive(false);
    this.num.CustomActive(false);
    if (itemData == null)
      return;
    ItemSht itemSht = Singleton<ExcelDataLoader>.instance.Get<ItemSht>(itemData.ItemID);
    if (itemSht == null)
      return;
    this.icon.SetSprite(itemSht.Icon, (Action) (() =>
    {
      if (!((UnityEngine.Object) this.icon.sprite != (UnityEngine.Object) null))
        return;
      this.icon.CustomActive(true);
    }));
    this.itemType = itemSht.ItemType;
    int linkId = itemSht.LinkID;
    if (linkId <= 0)
      return;
    switch (itemSht.ItemType)
    {
      case ItemType.Mecha:
        FrameSht frameSht = Singleton<ExcelDataLoader>.instance.Get<FrameSht>(linkId);
        if (frameSht == null)
          break;
        this.m_BeUnitID = frameSht.Character;
        break;
      case ItemType.Servant:
        AlliedLevelSht alliedLevelSht1 = Singleton<ExcelDataLoader>.instance.Get<AlliedLevelSht>(linkId);
        if (alliedLevelSht1 == null)
          break;
        this.m_BeUnitID = alliedLevelSht1.ID;
        float techTreeAttribute1 = Singleton<LevelManager>.instance.GetAlliedUnitTechTreeAttribute(CampType.Servant, AttributeType.BattleSupStartTime);
        float battleSupStartTime1 = alliedLevelSht1.BattleSupStartTime * (1f + techTreeAttribute1);
        float[] startTimeLevelFix1 = Singleton<LevelManager>.instance.levelSht?.StartTimeLevelFix;
        if (startTimeLevelFix1 != null && 1 < startTimeLevelFix1.Length && (double) startTimeLevelFix1[1] != 0.0)
          battleSupStartTime1 = FormulaCalculate.GetFinalBattleSupStartTime(battleSupStartTime1, startTimeLevelFix1[1]);
        this.SetCd(this.m_BeUnitID, battleSupStartTime1 / 1000f);
        this.num.CustomActive(true);
        ItemData bagItemData = GameEntry.Lua.GetBagItemData(this.m_ItemData.ItemID, ItemType.Servant);
        if (bagItemData == null)
          break;
        this.amount = bagItemData.Amount;
        this.num.text = bagItemData.Amount.ToString();
        break;
      case ItemType.Tower:
        AlliedLevelSht alliedLevelSht2 = Singleton<ExcelDataLoader>.instance.Get<AlliedLevelSht>(linkId);
        if (alliedLevelSht2 == null)
          break;
        this.m_BeUnitID = alliedLevelSht2.ID;
        float techTreeAttribute2 = Singleton<LevelManager>.instance.GetAlliedUnitTechTreeAttribute(CampType.Tower, AttributeType.BattleSupStartTime);
        float battleSupStartTime2 = alliedLevelSht2.BattleSupStartTime * (1f + techTreeAttribute2);
        float[] startTimeLevelFix2 = Singleton<LevelManager>.instance.levelSht?.StartTimeLevelFix;
        if (startTimeLevelFix2 != null && 1 < startTimeLevelFix2.Length && (double) startTimeLevelFix2[1] != 0.0)
          battleSupStartTime2 = FormulaCalculate.GetFinalBattleSupStartTime(battleSupStartTime2, startTimeLevelFix2[1]);
        this.SetCd(this.m_BeUnitID, battleSupStartTime2 / 1000f);
        break;
    }
  }

  public void Select()
  {
    if (this.m_BeUnitID == 0)
      return;
    switch (this.itemType)
    {
      case ItemType.Mecha:
        SelfUnit character1 = Singleton<CharacterManager>.instance.Character;
        if (character1 == null || character1.Invalid())
          break;
        Opsive.Shared.Events.EventHandler.ExecuteEvent<SupportWheelEventType>("SupportWheelEvent", SupportWheelEventType.CloseOnly);
        character1.TryStopAbility(SkillIndex.SupportWheel, true);
        character1.TryStartSkillAbility(SkillIndex.Skill_M);
        break;
      case ItemType.Servant:
        Opsive.Shared.Events.EventHandler.ExecuteEvent<SupportWheelEventType>("SupportWheelEvent", SupportWheelEventType.CloseOnly);
        Singleton<CharacterManager>.instance.Character?.TryStopAbility(SkillIndex.SupportWheel, true);
        if (this.amount <= 0)
          break;
        LuaCSharpBridgeUtil.WheelCreateServant(this.m_BeUnitID, this.m_ItemData, (CreateBeObjectSuccessCallback) (_ =>
        {
          if (!LuaCSharpBridgeUtil.IsProcedureBattle() || LuaCSharpBridgeUtil.GetEnterFightPort() == "TrainingEnter")
            return;
          UseBackItemRequest useBackItemRequest = new UseBackItemRequest();
          useBackItemRequest.Items.Add(new BackPackItem()
          {
            SeqID = 0,
            ItemID = this.m_ItemData.ItemID,
            Amount = 1
          });
          NetworkManager.SendProtoMessage((IMessage) useBackItemRequest);
          --this.amount;
          this.num.text = this.amount.ToString();
        }));
        break;
      case ItemType.Tower:
        SelfUnit character2 = Singleton<CharacterManager>.instance.Character;
        if (character2 == null || character2.Invalid())
          break;
        Transform transform = character2.beObject.transform;
        Vector3 bornPos = transform.position + transform.forward * 2f;
        Opsive.Shared.Events.EventHandler.ExecuteEvent<SupportWheelEventType>("SupportWheelEvent", SupportWheelEventType.CloseOnly);
        character2.TryStopAbility(SkillIndex.SupportWheel, true);
        LuaCSharpBridgeUtil.WheelCreateTower(this.m_BeUnitID, this.m_ItemData, bornPos, transform.rotation);
        break;
    }
  }

  public void HighLight(bool active)
  {
    if (!(bool) (UnityEngine.Object) this.animator || this.animator.GetBool(SkillButtonConfig.HoverBool) == active)
      return;
    this.animator.SetBool(SkillButtonConfig.HoverBool, active);
  }

  private void SetCd(int beUnitExcelID, float time)
  {
    if (this.m_BeUnitID != beUnitExcelID || beUnitExcelID == 0)
      return;
    this.m_MaxCd = time;
    this.m_CdTimeStamp = Singleton<FightDataManager>.GetInstance().BattleTime + time;
  }

  public bool Invalid() => this.m_BeUnitID == 0;

  public int GetCurCd() => (int) ((double) this.m_CurCd * 1000.0);

  public int GetMaxCd() => (int) ((double) this.m_MaxCd * 1000.0);

  public void Lock()
  {
    this.animator.enabled = false;
    this.normalFrame.CustomActive(false);
    this.lockFrame.CustomActive(true);
    this.selectFrame.CustomActive(false);
    this.icon.CustomActive(false);
    this.selectButton.CustomActive(false);
    this.cdImage.CustomActive(false);
    this.num.CustomActive(false);
    this.UnInit();
  }
}
