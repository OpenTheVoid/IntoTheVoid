// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SkillConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character.Abilities;
using System.Collections.Generic;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public static class SkillConfig
{
  public static int StopTag = -999999;
  public const string CanvasRootName = "CanvasRoot";
  public const string CF2OpsiveName = "CF2-Opsive-UCC-Rig";
  public const string OpsivePath = "UI/Prefab/BattleCanvas/CF2-Opsive-UCC-Rig";
  public const string OpsivePathMobile = "UI/Prefab/BattleCanvas/CF2-Opsive-UCC-Rig-Mobile";
  public const string CanvasRootPath = "UI/Prefab/BattleCanvas/CanvasRoot";
  public const string TextDamageRootPath = "UI/Prefab/BattleCanvas/TextDamageManager_SCREENSPACE";
  public const string SimpleOpsivePath = "UI/Prefab/BattleCanvas/CF2-Opsive-UCC-Rig_Simple";
  public const string SimpleCanvasRootPath = "UI/Prefab/BattleCanvas/CanvasRoot_Simple";
  public static readonly Dictionary<SkillType, SkillIndex> ZoneTypeDic = new Dictionary<SkillType, SkillIndex>()
  {
    {
      SkillType.Skill_A1,
      SkillIndex.Skill_A1
    },
    {
      SkillType.Skill_R,
      SkillIndex.Skill_R
    },
    {
      SkillType.Skill_A4,
      SkillIndex.Skill_A4
    },
    {
      SkillType.Skill_A5,
      SkillIndex.Skill_A5
    },
    {
      SkillType.Skill_AC,
      SkillIndex.Skill_AC
    },
    {
      SkillType.Skill_N,
      SkillIndex.Skill_N
    },
    {
      SkillType.Skill_Jump,
      SkillIndex.Skill_Jump
    },
    {
      SkillType.Skill_R1,
      SkillIndex.Skill_R1
    },
    {
      SkillType.Skill_R2,
      SkillIndex.Skill_R2
    },
    {
      SkillType.Skill_R3,
      SkillIndex.Skill_R3
    },
    {
      SkillType.Skill_R4,
      SkillIndex.Skill_R4
    },
    {
      SkillType.Skill_T1,
      SkillIndex.Skill_T1
    },
    {
      SkillType.Skill_T2,
      SkillIndex.Skill_T2
    },
    {
      SkillType.Skill_T3,
      SkillIndex.Skill_T3
    },
    {
      SkillType.Skill_F,
      SkillIndex.Skill_Use
    },
    {
      SkillType.MoveArea,
      SkillIndex.Skill_Fixed_joy
    },
    {
      SkillType.ViewArea,
      SkillIndex.Skill_LookTrackpad
    },
    {
      SkillType.Skill_Run,
      SkillIndex.SKill_Run
    },
    {
      SkillType.Skill_M,
      SkillIndex.SupportWheel
    },
    {
      SkillType.Focus_Button,
      SkillIndex.Skill_FocusState
    },
    {
      SkillType.Skill_FocusGear,
      SkillIndex.Skill_FocusGear
    },
    {
      SkillType.Skill_QTE,
      SkillIndex.Skill_QTE
    },
    {
      SkillType.Skill_Team_QTE1,
      SkillIndex.Skill_Team_QTE1
    },
    {
      SkillType.Skill_Team_QTE2,
      SkillIndex.Skill_Team_QTE2
    },
    {
      SkillType.Skill_QutHenshin,
      SkillIndex.Skill_ExitTransform
    }
  };
  private static Dictionary<SkillIndex, SkillType> _skillIndexToSkillTypeCache;
  public static Dictionary<SkillIndex, string> SkillBtnNameMap = new Dictionary<SkillIndex, string>()
  {
    {
      SkillIndex.Skill_A1,
      "SkillA1_Prefab"
    },
    {
      SkillIndex.Skill_A4,
      "SkillA4_Prefab"
    },
    {
      SkillIndex.Skill_A5,
      "SkillA5_Prefab"
    },
    {
      SkillIndex.Skill_AC,
      "SkillAC_Prefab"
    },
    {
      SkillIndex.Skill_R1,
      "Char1_Prefab"
    },
    {
      SkillIndex.Skill_T1,
      "Char1_Replace_Prefab"
    },
    {
      SkillIndex.Skill_T2,
      "Char2_Replace_Prefab"
    },
    {
      SkillIndex.Skill_Team_QTE1,
      "Char1_QTE"
    },
    {
      SkillIndex.Skill_Team_QTE2,
      "Char2_QTE"
    },
    {
      SkillIndex.Skill_ExitTransform,
      "Skill_QutHenshin"
    }
  };
  public static Dictionary<SkillIndex, string> NormalBtnPathMap = new Dictionary<SkillIndex, string>()
  {
    {
      SkillIndex.Skill_N,
      "Fire-Button"
    },
    {
      SkillIndex.Skill_LookTrackpad,
      "Look-Trackpad"
    },
    {
      SkillIndex.Move_Joystick,
      "Move-Joystick-Region"
    },
    {
      SkillIndex.Skill_Jump,
      "Jump-Button"
    },
    {
      SkillIndex.Skill_Use,
      "InteractButtons"
    },
    {
      SkillIndex.Skill_FocusState,
      "Focus-Button"
    },
    {
      SkillIndex.Skill_FocusGear,
      "FocusSwitch-Button"
    },
    {
      SkillIndex.Skill_Fixed_joy,
      "Move-Joystick-Region/Move-Joystick"
    },
    {
      SkillIndex.Skill_Slide,
      "FlyDown-Button"
    },
    {
      SkillIndex.SupportWheel,
      "SupportWheel-Button"
    }
  };
  public static Dictionary<SkillIndex, string> SkillBtnSettingMap = new Dictionary<SkillIndex, string>()
  {
    {
      SkillIndex.Skill_A1,
      "SkillGroup/SkillA1_Prefab"
    },
    {
      SkillIndex.Skill_A4,
      "SkillGroup/SkillA4_Prefab"
    },
    {
      SkillIndex.Skill_A5,
      "SkillGroup/SkillA5_Prefab"
    },
    {
      SkillIndex.Skill_Jump,
      "Jump-Button"
    },
    {
      SkillIndex.Skill_Fixed_Fire,
      "Fire-Button"
    },
    {
      SkillIndex.Skill_Fixed_joy,
      "Move-Joystick-Region/Move-Joystick"
    },
    {
      SkillIndex.Skill_Use,
      "InteractButtons"
    },
    {
      SkillIndex.Skill_FocusState,
      "Focus-Button"
    },
    {
      SkillIndex.Skill_FocusGear,
      "FocusSwitch-Button"
    },
    {
      SkillIndex.Skill_T1,
      "SkillGroup/Char1_Replace_Prefab"
    },
    {
      SkillIndex.Skill_T2,
      "SkillGroup/Char2_Replace_Prefab"
    },
    {
      SkillIndex.Skill_T3,
      "SkillGroup/Char3_Replace_Prefab"
    },
    {
      SkillIndex.Skill_R,
      "SkillGroup/Char1_Prefab"
    },
    {
      SkillIndex.Skill_AC,
      "SkillGroup/SkillAC_Prefab"
    },
    {
      SkillIndex.Skill_Team_QTE1,
      "SkillGroup/Char1_QTE"
    },
    {
      SkillIndex.Skill_Team_QTE2,
      "SkillGroup/Char2_QTE"
    },
    {
      SkillIndex.Skill_Slide,
      "FlyDown-Button"
    },
    {
      SkillIndex.Skill_ExitTransform,
      "SkillGroup/Skill_QutHenshin"
    },
    {
      SkillIndex.SupportWheel,
      "SupportWheel-Button"
    }
  };
  public static Dictionary<SkillIndex, SkillConfig.CustomKeyboardType> CustomKeyboardTypeDic = new Dictionary<SkillIndex, SkillConfig.CustomKeyboardType>()
  {
    {
      SkillIndex.Skill_A1,
      SkillConfig.CustomKeyboardType.Skill_A1
    },
    {
      SkillIndex.Skill_A4,
      SkillConfig.CustomKeyboardType.Dash
    },
    {
      SkillIndex.Skill_AC,
      SkillConfig.CustomKeyboardType.Skill_AC
    },
    {
      SkillIndex.Skill_A5,
      SkillConfig.CustomKeyboardType.Skill_A5
    },
    {
      SkillIndex.Skill_T1,
      SkillConfig.CustomKeyboardType.Skill_T1
    },
    {
      SkillIndex.Skill_T2,
      SkillConfig.CustomKeyboardType.Skill_T2
    },
    {
      SkillIndex.Skill_R,
      SkillConfig.CustomKeyboardType.Skill_R
    },
    {
      SkillIndex.Skill_R1,
      SkillConfig.CustomKeyboardType.Skill_R
    },
    {
      SkillIndex.Skill_R2,
      SkillConfig.CustomKeyboardType.Skill_R
    },
    {
      SkillIndex.SupportWheel,
      SkillConfig.CustomKeyboardType.SupportWheel
    },
    {
      SkillIndex.Skill_FocusState,
      SkillConfig.CustomKeyboardType.Skill_FocusState
    },
    {
      SkillIndex.Skill_FocusGear,
      SkillConfig.CustomKeyboardType.Skill_FocusGear
    },
    {
      SkillIndex.Skill_Jump,
      SkillConfig.CustomKeyboardType.Jump
    },
    {
      SkillIndex.Skill_N,
      SkillConfig.CustomKeyboardType.Skill_N
    },
    {
      SkillIndex.SKill_Run,
      SkillConfig.CustomKeyboardType.Run
    },
    {
      SkillIndex.Skill_Team_QTE1,
      SkillConfig.CustomKeyboardType.Skill_Team_QTE1
    },
    {
      SkillIndex.Skill_Team_QTE2,
      SkillConfig.CustomKeyboardType.Skill_Team_QTE2
    },
    {
      SkillIndex.Skill_Slide,
      SkillConfig.CustomKeyboardType.Slider
    },
    {
      SkillIndex.Skill_ExitTransform,
      SkillConfig.CustomKeyboardType.ExitTransform
    },
    {
      SkillIndex.Skill_Use,
      SkillConfig.CustomKeyboardType.Interact
    }
  };
  public static readonly Dictionary<SkillConfig.CustomKeyboardType, string> SkillUINameDic = new Dictionary<SkillConfig.CustomKeyboardType, string>()
  {
    {
      SkillConfig.CustomKeyboardType.Forward,
      "前进"
    },
    {
      SkillConfig.CustomKeyboardType.Back,
      "后退"
    },
    {
      SkillConfig.CustomKeyboardType.Left,
      "左移"
    },
    {
      SkillConfig.CustomKeyboardType.Right,
      "右移"
    },
    {
      SkillConfig.CustomKeyboardType.Skill_N,
      "开火"
    },
    {
      SkillConfig.CustomKeyboardType.Skill_AC,
      "换弹"
    },
    {
      SkillConfig.CustomKeyboardType.Skill_R,
      "破阵技"
    },
    {
      SkillConfig.CustomKeyboardType.Skill_A1,
      "信手技"
    },
    {
      SkillConfig.CustomKeyboardType.Skill_A5,
      "风格技"
    },
    {
      SkillConfig.CustomKeyboardType.Jump,
      "跳跃/上升"
    },
    {
      SkillConfig.CustomKeyboardType.Run,
      "跑步"
    },
    {
      SkillConfig.CustomKeyboardType.Dash,
      "冲刺"
    },
    {
      SkillConfig.CustomKeyboardType.Interact,
      "交互"
    },
    {
      SkillConfig.CustomKeyboardType.Skill_T1,
      "切换角色1"
    },
    {
      SkillConfig.CustomKeyboardType.Skill_T2,
      "切换角色2"
    },
    {
      SkillConfig.CustomKeyboardType.Slider,
      "下降"
    },
    {
      SkillConfig.CustomKeyboardType.ExitTransform,
      "解除技"
    },
    {
      SkillConfig.CustomKeyboardType.Skill_FocusState,
      "瞄准"
    },
    {
      SkillConfig.CustomKeyboardType.Skill_FocusGear,
      "开镜倍率切换"
    },
    {
      SkillConfig.CustomKeyboardType.Friend,
      "好友"
    },
    {
      SkillConfig.CustomKeyboardType.Quest,
      "作战网络"
    },
    {
      SkillConfig.CustomKeyboardType.Shop,
      "供应商"
    },
    {
      SkillConfig.CustomKeyboardType.Craft,
      "分子打印机"
    },
    {
      SkillConfig.CustomKeyboardType.Mod,
      "烧录机"
    },
    {
      SkillConfig.CustomKeyboardType.Storage,
      "物资收容"
    },
    {
      SkillConfig.CustomKeyboardType.Team,
      "编队"
    },
    {
      SkillConfig.CustomKeyboardType.Role,
      "角色档案"
    },
    {
      SkillConfig.CustomKeyboardType.Des,
      "教学"
    },
    {
      SkillConfig.CustomKeyboardType.Map,
      "区域视图"
    },
    {
      SkillConfig.CustomKeyboardType.Bag,
      "背包"
    },
    {
      SkillConfig.CustomKeyboardType.SandTable,
      "全息地图"
    },
    {
      SkillConfig.CustomKeyboardType.SoftTutorial,
      "软教程详情"
    },
    {
      SkillConfig.CustomKeyboardType.Wheel,
      "交互轮盘"
    },
    {
      SkillConfig.CustomKeyboardType.SupportWheel,
      "战场援助"
    },
    {
      SkillConfig.CustomKeyboardType.Skill_Team_QTE1,
      "1号位斩杀技"
    },
    {
      SkillConfig.CustomKeyboardType.Skill_Team_QTE2,
      "2号位斩杀技"
    },
    {
      SkillConfig.CustomKeyboardType.MR,
      "光阴海"
    },
    {
      SkillConfig.CustomKeyboardType.activity,
      "活动"
    },
    {
      SkillConfig.CustomKeyboardType.Bp,
      "搜集暗令"
    },
    {
      SkillConfig.CustomKeyboardType.Menu,
      "PDA/返回"
    },
    {
      SkillConfig.CustomKeyboardType.OpenChat,
      "聊天"
    },
    {
      SkillConfig.CustomKeyboardType.Mouse,
      "唤起鼠标"
    },
    {
      SkillConfig.CustomKeyboardType.HandBook,
      "手册"
    },
    {
      SkillConfig.CustomKeyboardType.MonthPass,
      "月卡"
    },
    {
      SkillConfig.CustomKeyboardType.BusinessCard,
      "查看名片"
    },
    {
      SkillConfig.CustomKeyboardType.WheelPreviousPage,
      "轮盘上一页"
    },
    {
      SkillConfig.CustomKeyboardType.WheelNextPage,
      "轮盘下一页"
    },
    {
      SkillConfig.CustomKeyboardType.WheelChangeType,
      "切换轮盘类型"
    },
    {
      SkillConfig.CustomKeyboardType.TeamInvite,
      "组队"
    },
    {
      SkillConfig.CustomKeyboardType.BattleContinue,
      "继续战斗"
    },
    {
      SkillConfig.CustomKeyboardType.Decorate,
      "装修模式"
    },
    {
      SkillConfig.CustomKeyboardType.ReturnEvent,
      "回归活动"
    },
    {
      SkillConfig.CustomKeyboardType.BackToCity,
      "回主城"
    }
  };
  public static readonly Dictionary<KeyCode, SkillConfig.BtnHintData> BtnUINameDic = new Dictionary<KeyCode, SkillConfig.BtnHintData>()
  {
    {
      KeyCode.None,
      new SkillConfig.BtnHintData() { text = "未绑定" }
    },
    {
      KeyCode.Mouse0,
      new SkillConfig.BtnHintData()
      {
        iconSpriteIdx = "<sprite=0>"
      }
    },
    {
      KeyCode.Mouse1,
      new SkillConfig.BtnHintData()
      {
        iconSpriteIdx = "<sprite=1>"
      }
    },
    {
      KeyCode.Mouse2,
      new SkillConfig.BtnHintData()
      {
        iconSpriteIdx = "<sprite=2>"
      }
    },
    {
      KeyCode.Mouse3,
      new SkillConfig.BtnHintData()
      {
        iconSpriteIdx = "<sprite=3>"
      }
    },
    {
      KeyCode.Mouse4,
      new SkillConfig.BtnHintData()
      {
        iconSpriteIdx = "<sprite=4>"
      }
    },
    {
      KeyCode.Escape,
      new SkillConfig.BtnHintData() { text = "Esc" }
    },
    {
      KeyCode.LeftShift,
      new SkillConfig.BtnHintData() { text = "LShift" }
    },
    {
      KeyCode.RightShift,
      new SkillConfig.BtnHintData() { text = "RShift" }
    },
    {
      KeyCode.LeftControl,
      new SkillConfig.BtnHintData() { text = "LCtrl" }
    },
    {
      KeyCode.RightControl,
      new SkillConfig.BtnHintData() { text = "RCtrl" }
    },
    {
      KeyCode.LeftAlt,
      new SkillConfig.BtnHintData() { text = "LAlt" }
    },
    {
      KeyCode.RightAlt,
      new SkillConfig.BtnHintData() { text = "RAlt" }
    },
    {
      KeyCode.CapsLock,
      new SkillConfig.BtnHintData() { text = "Caps" }
    },
    {
      KeyCode.Tab,
      new SkillConfig.BtnHintData() { text = "Tab" }
    },
    {
      KeyCode.Space,
      new SkillConfig.BtnHintData() { text = "Space" }
    },
    {
      KeyCode.A,
      new SkillConfig.BtnHintData() { text = "A" }
    },
    {
      KeyCode.B,
      new SkillConfig.BtnHintData() { text = "B" }
    },
    {
      KeyCode.C,
      new SkillConfig.BtnHintData() { text = "C" }
    },
    {
      KeyCode.D,
      new SkillConfig.BtnHintData() { text = "D" }
    },
    {
      KeyCode.E,
      new SkillConfig.BtnHintData() { text = "E" }
    },
    {
      KeyCode.F,
      new SkillConfig.BtnHintData() { text = "F" }
    },
    {
      KeyCode.G,
      new SkillConfig.BtnHintData() { text = "G" }
    },
    {
      KeyCode.H,
      new SkillConfig.BtnHintData() { text = "H" }
    },
    {
      KeyCode.I,
      new SkillConfig.BtnHintData() { text = "I" }
    },
    {
      KeyCode.J,
      new SkillConfig.BtnHintData() { text = "J" }
    },
    {
      KeyCode.K,
      new SkillConfig.BtnHintData() { text = "K" }
    },
    {
      KeyCode.L,
      new SkillConfig.BtnHintData() { text = "L" }
    },
    {
      KeyCode.M,
      new SkillConfig.BtnHintData() { text = "M" }
    },
    {
      KeyCode.N,
      new SkillConfig.BtnHintData() { text = "N" }
    },
    {
      KeyCode.O,
      new SkillConfig.BtnHintData() { text = "O" }
    },
    {
      KeyCode.P,
      new SkillConfig.BtnHintData() { text = "P" }
    },
    {
      KeyCode.Q,
      new SkillConfig.BtnHintData() { text = "Q" }
    },
    {
      KeyCode.R,
      new SkillConfig.BtnHintData() { text = "R" }
    },
    {
      KeyCode.S,
      new SkillConfig.BtnHintData() { text = "S" }
    },
    {
      KeyCode.T,
      new SkillConfig.BtnHintData() { text = "T" }
    },
    {
      KeyCode.U,
      new SkillConfig.BtnHintData() { text = "U" }
    },
    {
      KeyCode.V,
      new SkillConfig.BtnHintData() { text = "V" }
    },
    {
      KeyCode.W,
      new SkillConfig.BtnHintData() { text = "W" }
    },
    {
      KeyCode.X,
      new SkillConfig.BtnHintData() { text = "X" }
    },
    {
      KeyCode.Y,
      new SkillConfig.BtnHintData() { text = "Y" }
    },
    {
      KeyCode.Z,
      new SkillConfig.BtnHintData() { text = "Z" }
    },
    {
      KeyCode.LeftBracket,
      new SkillConfig.BtnHintData() { text = "[" }
    },
    {
      KeyCode.RightBracket,
      new SkillConfig.BtnHintData() { text = "]" }
    },
    {
      KeyCode.Semicolon,
      new SkillConfig.BtnHintData() { text = ";" }
    },
    {
      KeyCode.Quote,
      new SkillConfig.BtnHintData() { text = "'" }
    },
    {
      KeyCode.Period,
      new SkillConfig.BtnHintData() { text = "." }
    },
    {
      KeyCode.Comma,
      new SkillConfig.BtnHintData() { text = "," }
    },
    {
      KeyCode.Backslash,
      new SkillConfig.BtnHintData() { text = "\\" }
    },
    {
      KeyCode.Return,
      new SkillConfig.BtnHintData() { text = "Enter" }
    },
    {
      KeyCode.F1,
      new SkillConfig.BtnHintData() { text = "F1" }
    },
    {
      KeyCode.F2,
      new SkillConfig.BtnHintData() { text = "F2" }
    },
    {
      KeyCode.F3,
      new SkillConfig.BtnHintData() { text = "F3" }
    },
    {
      KeyCode.F4,
      new SkillConfig.BtnHintData() { text = "F4" }
    },
    {
      KeyCode.F5,
      new SkillConfig.BtnHintData() { text = "F5" }
    },
    {
      KeyCode.F6,
      new SkillConfig.BtnHintData() { text = "F6" }
    },
    {
      KeyCode.F7,
      new SkillConfig.BtnHintData() { text = "F7" }
    },
    {
      KeyCode.F8,
      new SkillConfig.BtnHintData() { text = "F8" }
    },
    {
      KeyCode.F9,
      new SkillConfig.BtnHintData() { text = "F9" }
    },
    {
      KeyCode.F10,
      new SkillConfig.BtnHintData() { text = "F10" }
    },
    {
      KeyCode.F11,
      new SkillConfig.BtnHintData() { text = "F11" }
    },
    {
      KeyCode.F12,
      new SkillConfig.BtnHintData() { text = "F12" }
    },
    {
      KeyCode.Insert,
      new SkillConfig.BtnHintData() { text = "Insert" }
    },
    {
      KeyCode.Home,
      new SkillConfig.BtnHintData() { text = "Home" }
    },
    {
      KeyCode.PageUp,
      new SkillConfig.BtnHintData() { text = "PageUp" }
    },
    {
      KeyCode.PageDown,
      new SkillConfig.BtnHintData() { text = "PageDown" }
    },
    {
      KeyCode.End,
      new SkillConfig.BtnHintData() { text = "End" }
    },
    {
      KeyCode.Delete,
      new SkillConfig.BtnHintData() { text = "Delete" }
    },
    {
      KeyCode.UpArrow,
      new SkillConfig.BtnHintData()
      {
        iconSpriteIdx = "<sprite=7>"
      }
    },
    {
      KeyCode.DownArrow,
      new SkillConfig.BtnHintData()
      {
        iconSpriteIdx = "<sprite=8>"
      }
    },
    {
      KeyCode.LeftArrow,
      new SkillConfig.BtnHintData()
      {
        iconSpriteIdx = "<sprite=9>"
      }
    },
    {
      KeyCode.RightArrow,
      new SkillConfig.BtnHintData()
      {
        iconSpriteIdx = "<sprite=10>"
      }
    },
    {
      KeyCode.BackQuote,
      new SkillConfig.BtnHintData() { text = "`" }
    },
    {
      KeyCode.Alpha0,
      new SkillConfig.BtnHintData() { text = "0" }
    },
    {
      KeyCode.Alpha1,
      new SkillConfig.BtnHintData() { text = "1" }
    },
    {
      KeyCode.Alpha2,
      new SkillConfig.BtnHintData() { text = "2" }
    },
    {
      KeyCode.Alpha3,
      new SkillConfig.BtnHintData() { text = "3" }
    },
    {
      KeyCode.Alpha4,
      new SkillConfig.BtnHintData() { text = "4" }
    },
    {
      KeyCode.Alpha5,
      new SkillConfig.BtnHintData() { text = "5" }
    },
    {
      KeyCode.Alpha6,
      new SkillConfig.BtnHintData() { text = "6" }
    },
    {
      KeyCode.Alpha7,
      new SkillConfig.BtnHintData() { text = "7" }
    },
    {
      KeyCode.Alpha8,
      new SkillConfig.BtnHintData() { text = "8" }
    },
    {
      KeyCode.Alpha9,
      new SkillConfig.BtnHintData() { text = "9" }
    },
    {
      KeyCode.Minus,
      new SkillConfig.BtnHintData() { text = "-" }
    },
    {
      KeyCode.Equals,
      new SkillConfig.BtnHintData() { text = "=" }
    },
    {
      KeyCode.Backspace,
      new SkillConfig.BtnHintData() { text = "Backspace" }
    },
    {
      KeyCode.Keypad0,
      new SkillConfig.BtnHintData() { text = "Num0" }
    },
    {
      KeyCode.Keypad1,
      new SkillConfig.BtnHintData() { text = "Num1" }
    },
    {
      KeyCode.Keypad2,
      new SkillConfig.BtnHintData() { text = "Num2" }
    },
    {
      KeyCode.Keypad3,
      new SkillConfig.BtnHintData() { text = "Num3" }
    },
    {
      KeyCode.Keypad4,
      new SkillConfig.BtnHintData() { text = "Num4" }
    },
    {
      KeyCode.Keypad5,
      new SkillConfig.BtnHintData() { text = "Num5" }
    },
    {
      KeyCode.Keypad6,
      new SkillConfig.BtnHintData() { text = "Num6" }
    },
    {
      KeyCode.Keypad7,
      new SkillConfig.BtnHintData() { text = "Num7" }
    },
    {
      KeyCode.Keypad8,
      new SkillConfig.BtnHintData() { text = "Num8" }
    },
    {
      KeyCode.Keypad9,
      new SkillConfig.BtnHintData() { text = "Num9" }
    },
    {
      KeyCode.KeypadPeriod,
      new SkillConfig.BtnHintData() { text = "Num." }
    },
    {
      KeyCode.KeypadEnter,
      new SkillConfig.BtnHintData() { text = "NumEnter" }
    },
    {
      KeyCode.KeypadPlus,
      new SkillConfig.BtnHintData() { text = "Num+" }
    },
    {
      KeyCode.KeypadMinus,
      new SkillConfig.BtnHintData() { text = "Num-" }
    },
    {
      KeyCode.KeypadMultiply,
      new SkillConfig.BtnHintData() { text = "Num*" }
    },
    {
      KeyCode.KeypadDivide,
      new SkillConfig.BtnHintData() { text = "Num/" }
    },
    {
      KeyCode.Numlock,
      new SkillConfig.BtnHintData() { text = "Numlock" }
    }
  };

  public static Dictionary<SkillIndex, SkillType> GetSkillIndexToSkillTypeCache()
  {
    if (SkillConfig._skillIndexToSkillTypeCache == null)
    {
      SkillConfig._skillIndexToSkillTypeCache = new Dictionary<SkillIndex, SkillType>();
      foreach (KeyValuePair<SkillType, SkillIndex> keyValuePair in SkillConfig.ZoneTypeDic)
        SkillConfig._skillIndexToSkillTypeCache[keyValuePair.Value] = keyValuePair.Key;
    }
    return SkillConfig._skillIndexToSkillTypeCache;
  }

  public static SkillConfig.BtnHintData GetKeyboardMap(KeyCode keyCode)
  {
    SkillConfig.BtnHintData keyboardMap;
    if (SkillConfig.BtnUINameDic.TryGetValue(keyCode, out keyboardMap))
      return keyboardMap;
    return new SkillConfig.BtnHintData() { text = "未登记" };
  }

  private static bool GetGameSettingManagerAbilityStartType(
    SkillIndex skillIndex,
    out Ability.AbilityStartType startType)
  {
    startType = Ability.AbilityStartType.Manual;
    SkillConfig.CustomKeyboardType type;
    GameSettingKeyboard.KeyboardSetData data;
    if (!SkillConfig.CustomKeyboardTypeDic.TryGetValue(skillIndex, out type) || !Singleton<GameSettingManager>.instance.TryGetKeyboardSetting(type, out data) || !data.canSetStartType)
      return false;
    switch (data.startType)
    {
      case GameSettingKeyboard.MyStartType.ButtonDown:
        startType = Ability.AbilityStartType.ButtonDown;
        break;
      case GameSettingKeyboard.MyStartType.ButtonUp:
        startType = Ability.AbilityStartType.ButtonUp;
        break;
      case GameSettingKeyboard.MyStartType.ButtonDownContinuous:
        startType = Ability.AbilityStartType.ButtonDownContinuous;
        break;
      default:
        return false;
    }
    return true;
  }

  public static Ability.AbilityStartType UpdateSkillAbilityStartType(
    int skillID,
    SkillIndex skillIndex,
    SkillInteractive interactive)
  {
    if (skillIndex == SkillIndex.Skill_R)
    {
      Ability.AbilityStartType startType;
      if (SkillConfig.GetGameSettingManagerAbilityStartType(Singleton<TeamManager>.GetInstance().GetSkillTypeByID(skillID), out startType))
        return startType;
    }
    else
    {
      Ability.AbilityStartType startType;
      if (SkillConfig.GetGameSettingManagerAbilityStartType(skillIndex, out startType))
        return startType;
    }
    switch (interactive)
    {
      case SkillInteractive.Press:
        return Ability.AbilityStartType.ButtonDownContinuous;
      case SkillInteractive.Release:
        return Ability.AbilityStartType.ButtonUp;
      case SkillInteractive.Accumulate:
        return Ability.AbilityStartType.ButtonDownContinuous;
      case SkillInteractive.Click:
        return Ability.AbilityStartType.ButtonUp;
      case SkillInteractive.Down:
        return Ability.AbilityStartType.ButtonDown;
      default:
        return skillIndex == SkillIndex.Skill_T1 || skillIndex == SkillIndex.Skill_T2 || skillIndex == SkillIndex.Skill_T3 || skillIndex != SkillIndex.Skill_R1 && skillIndex != SkillIndex.Skill_R2 && skillIndex != SkillIndex.Skill_R3 ? Ability.AbilityStartType.ButtonDown : Ability.AbilityStartType.ButtonDownContinuous;
    }
  }

  public static KeyCode GetMainKeyCodeBySkillIndex(SkillIndex skillIndex)
  {
    SkillConfig.CustomKeyboardType type;
    if (!SkillConfig.CustomKeyboardTypeDic.TryGetValue(skillIndex, out type))
    {
      LogManager.LogError($"SkillConfig.CustomKeyboardTypeDic里漏写 {skillIndex.ToString()} 对应的CustomKeyboardType");
      return KeyCode.None;
    }
    GameSettingKeyboard.KeyboardSetData data;
    if (Singleton<GameSettingManager>.instance.TryGetKeyboardSetting(type, out data))
      return data.key1;
    LogManager.LogError($"用户自定义按键数据异常 {type.ToString()} 不存在");
    return KeyCode.None;
  }

  public static KeyCode GetSubKeyCodeBySkillIndex(SkillIndex skillIndex)
  {
    KeyCode codeBySkillIndex = KeyCode.None;
    SkillConfig.CustomKeyboardType type;
    if (!SkillConfig.CustomKeyboardTypeDic.TryGetValue(skillIndex, out type))
    {
      LogManager.LogError($"SkillConfig.CustomKeyboardTypeDic里漏写 {skillIndex.ToString()} 对应的CustomKeyboardType");
      return codeBySkillIndex;
    }
    GameSettingKeyboard.KeyboardSetData data;
    if (Singleton<GameSettingManager>.instance.TryGetKeyboardSetting(type, out data))
      return data.key2;
    LogManager.LogError($"用户自定义按键数据异常 {type.ToString()} 不存在");
    return codeBySkillIndex;
  }

  public static KeyCode GetSubKeyCode(SkillIndex skillIndex)
  {
    SkillConfig.CustomKeyboardType customKeyboardType;
    return !SkillConfig.CustomKeyboardTypeDic.TryGetValue(skillIndex, out customKeyboardType) ? KeyCode.None : SkillConfig.GetSubKeyCode(customKeyboardType);
  }

  public static KeyCode GetSubKeyCode(SkillConfig.CustomKeyboardType customKeyboardType)
  {
    KeyCode keyCode = KeyCode.None;
    GameSettingKeyboard.KeyboardSetData data;
    return !Singleton<GameSettingManager>.instance.TryGetKeyboardSetting(customKeyboardType, out data) ? keyCode : (data.key1 != KeyCode.None ? data.key1 : data.key2);
  }

  public static (KeyCode, KeyCode, KeyCode, KeyCode) GetMoveKeyCode()
  {
    (KeyCode, KeyCode, KeyCode, KeyCode) moveKeyCode= default;
    GameSettingKeyboard.KeyboardSetData data1;
    if (Singleton<GameSettingManager>.instance.TryGetKeyboardSetting(SkillConfig.CustomKeyboardType.Forward, out data1))
      moveKeyCode.Item1 = data1.key1;
    GameSettingKeyboard.KeyboardSetData data2;
    if (Singleton<GameSettingManager>.instance.TryGetKeyboardSetting(SkillConfig.CustomKeyboardType.Left, out data2))
      moveKeyCode.Item2 = data2.key1;
    GameSettingKeyboard.KeyboardSetData data3;
    if (Singleton<GameSettingManager>.instance.TryGetKeyboardSetting(SkillConfig.CustomKeyboardType.Back, out data3))
      moveKeyCode.Item3 = data3.key1;
    GameSettingKeyboard.KeyboardSetData data4;
    if (Singleton<GameSettingManager>.instance.TryGetKeyboardSetting(SkillConfig.CustomKeyboardType.Right, out data4))
      moveKeyCode.Item4 = data4.key1;
    return moveKeyCode;
  }

  public enum CustomKeyboardType
  {
    Forward = 0,
    Back = 1,
    Left = 2,
    Right = 3,
    Skill_N = 4,
    Skill_A1 = 5,
    Skill_AC = 6,
    Jump = 7,
    Run = 8,
    Skill_A5 = 9,
    Dash = 10, // 0x0000000A
    Interact = 11, // 0x0000000B
    Skill_T1 = 12, // 0x0000000C
    Skill_T2 = 13, // 0x0000000D
    Skill_R = 14, // 0x0000000E
    Skill_R2 = 15, // 0x0000000F
    Skill_M = 16, // 0x00000010
    Skill_FocusState = 17, // 0x00000011
    Quest = 18, // 0x00000012
    Shop = 19, // 0x00000013
    Craft = 20, // 0x00000014
    Mod = 21, // 0x00000015
    Storage = 22, // 0x00000016
    Team = 23, // 0x00000017
    Role = 24, // 0x00000018
    Des = 25, // 0x00000019
    Map = 26, // 0x0000001A
    SoftTutorial = 27, // 0x0000001B
    HandBook = 28, // 0x0000001C
    Wheel = 29, // 0x0000001D
    Skill_Team_QTE1 = 30, // 0x0000001E
    Skill_Team_QTE2 = 31, // 0x0000001F
    MR = 32, // 0x00000020
    Buff = 33, // 0x00000021
    activity = 34, // 0x00000022
    Bp = 35, // 0x00000023
    Menu = 36, // 0x00000024
    Mouse = 37, // 0x00000025
    OpenChat = 38, // 0x00000026
    SandTable = 39, // 0x00000027
    Skill_FocusGear = 40, // 0x00000028
    Friend = 41, // 0x00000029
    Bag = 42, // 0x0000002A
    MonthPass = 43, // 0x0000002B
    BusinessCard = 44, // 0x0000002C
    Slider = 45, // 0x0000002D
    TeamInvite = 46, // 0x0000002E
    WheelPreviousPage = 47, // 0x0000002F
    WheelNextPage = 48, // 0x00000030
    WheelChangeType = 49, // 0x00000031
    BattleContinue = 50, // 0x00000032
    Decorate = 51, // 0x00000033
    ExitTransform = 52, // 0x00000034
    ReturnEvent = 53, // 0x00000035
    SupportWheel = 54, // 0x00000036
    BackToCity = 55, // 0x00000037
    None = 100, // 0x00000064
  }

  public struct BtnHintData
  {
    public string text;
    public string iconSpriteIdx;
  }
}
