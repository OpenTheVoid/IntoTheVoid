// Decompiled with JetBrains decompiler
// Type: GameSettingKeyword
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.OdinInspector;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
[CreateAssetMenu(fileName = "GameSettingKeyword", menuName = "Setting/GameSettingKeyword")]
public class GameSettingKeyword : SerializedScriptableObject
{
  public int resetVer;
  public bool clearLocationRecord;
  public Dictionary<KeywordBtnType, int> pcResetBtnDict = new Dictionary<KeywordBtnType, int>();
  public Dictionary<KeywordBtnType, int> mobileResetBtnDict = new Dictionary<KeywordBtnType, int>();
  public List<SingleKeywordData> pcDefaultConfigs = new List<SingleKeywordData>()
  {
    new SingleKeywordData(),
    new SingleKeywordData(),
    new SingleKeywordData()
  };
  public List<SingleKeywordData> mobileDefaultConfigs = new List<SingleKeywordData>()
  {
    new SingleKeywordData(),
    new SingleKeywordData(),
    new SingleKeywordData()
  };
  public bool definedKeywordValid;
  public List<KeywordBtnType> pcHideList;
  public List<KeywordBtnType> pcMainSceneHideList;
  public List<KeywordBtnType> mobuileHideList;
  public Dictionary<KeywordBtnType, string> btnUINameDict = new Dictionary<KeywordBtnType, string>()
  {
    {
      KeywordBtnType.UI_Skill_Focus,
      "Skill_Focus_Button"
    },
    {
      KeywordBtnType.UI_Skill_Fixed_joy,
      "Skill_Joystick_Button"
    },
    {
      KeywordBtnType.UI_Skill_Fixed_Fire,
      "Skill_Fire_Button"
    },
    {
      KeywordBtnType.UI_Skill_AC,
      "Skill_AC_Button"
    },
    {
      KeywordBtnType.UI_Skill_A4,
      "Skill_A4_Button"
    },
    {
      KeywordBtnType.UI_Skill_A5,
      "Skill_A5_Button"
    },
    {
      KeywordBtnType.UI_Skill_Jump,
      "Skill_Jump_Button"
    },
    {
      KeywordBtnType.UI_Skill_Use,
      "Skill_Use_Button"
    },
    {
      KeywordBtnType.UI_Skill_T1,
      "Skill_T1_Button"
    },
    {
      KeywordBtnType.UI_Skill_T2,
      "Skill_T2_Button"
    },
    {
      KeywordBtnType.UI_Skill_T3,
      "Skill_T3_Button"
    },
    {
      KeywordBtnType.UI_Skill_M,
      "Skill_M_Button"
    },
    {
      KeywordBtnType.UI_SKill_A1,
      "Skill_A1_Button"
    },
    {
      KeywordBtnType.UI_Skill_R,
      "Skill_R_Button"
    },
    {
      KeywordBtnType.UI_Skill_R4,
      "Skill_R4_Button"
    },
    {
      KeywordBtnType.UI_SettingBtn,
      "UI_Setting_Button"
    },
    {
      KeywordBtnType.UI_MiniMap,
      "UI_MiniMap"
    },
    {
      KeywordBtnType.UI_Quest,
      "UI_Quest"
    },
    {
      KeywordBtnType.UI_GunArea,
      "UI_GunArea"
    },
    {
      KeywordBtnType.UI_BarGroup,
      "UI_BarGroup"
    },
    {
      KeywordBtnType.UI_BuffScroll,
      "UI_BuffScrolls"
    },
    {
      KeywordBtnType.UI_Wheel,
      "Skill_Wheel"
    },
    {
      KeywordBtnType.UI_Bag,
      "UI_Bag"
    },
    {
      KeywordBtnType.UI_Char1_QTE,
      "UI_Char1_QTE"
    },
    {
      KeywordBtnType.UI_Char2_QTE,
      "UI_Char2_QTE"
    },
    {
      KeywordBtnType.UI_Skill_Slide,
      "Skill_Slide_Button"
    },
    {
      KeywordBtnType.UI_OnlineContent,
      "UI_TeammatePanel"
    },
    {
      KeywordBtnType.UI_Chat,
      "UI_ChatButton"
    },
    {
      KeywordBtnType.UI_GameChat,
      "UI_GameChatButton"
    },
    {
      KeywordBtnType.UI_ObtainTip,
      "UI_ObtainTip"
    },
    {
      KeywordBtnType.UI_TaskPrompt,
      "UI_TaskPrompt"
    }
  };
  public Dictionary<KeywordBtnType, KeywordShowMode> btnShowModelDict = new Dictionary<KeywordBtnType, KeywordShowMode>()
  {
    {
      KeywordBtnType.UI_Skill_Focus,
      KeywordShowMode.Both
    },
    {
      KeywordBtnType.UI_Skill_Fixed_joy,
      KeywordShowMode.Both
    },
    {
      KeywordBtnType.UI_Skill_Fixed_Fire,
      KeywordShowMode.Both
    },
    {
      KeywordBtnType.UI_Skill_AC,
      KeywordShowMode.Both
    },
    {
      KeywordBtnType.UI_Skill_A4,
      KeywordShowMode.Both
    },
    {
      KeywordBtnType.UI_Skill_A5,
      KeywordShowMode.Both
    },
    {
      KeywordBtnType.UI_Skill_Jump,
      KeywordShowMode.Both
    },
    {
      KeywordBtnType.UI_Skill_Use,
      KeywordShowMode.Both
    },
    {
      KeywordBtnType.UI_Skill_T1,
      KeywordShowMode.Both
    },
    {
      KeywordBtnType.UI_Skill_T2,
      KeywordShowMode.Both
    },
    {
      KeywordBtnType.UI_Skill_T3,
      KeywordShowMode.Both
    },
    {
      KeywordBtnType.UI_Skill_M,
      KeywordShowMode.Both
    },
    {
      KeywordBtnType.UI_SKill_A1,
      KeywordShowMode.Both
    },
    {
      KeywordBtnType.UI_Skill_R,
      KeywordShowMode.Both
    },
    {
      KeywordBtnType.UI_Skill_R4,
      KeywordShowMode.Both
    },
    {
      KeywordBtnType.UI_SettingBtn,
      KeywordShowMode.Both
    },
    {
      KeywordBtnType.UI_MiniMap,
      KeywordShowMode.Both
    },
    {
      KeywordBtnType.UI_Quest,
      KeywordShowMode.Both
    },
    {
      KeywordBtnType.UI_GunArea,
      KeywordShowMode.Both
    },
    {
      KeywordBtnType.UI_BarGroup,
      KeywordShowMode.Both
    },
    {
      KeywordBtnType.UI_BuffScroll,
      KeywordShowMode.Both
    },
    {
      KeywordBtnType.UI_Wheel,
      KeywordShowMode.Both
    },
    {
      KeywordBtnType.UI_Bag,
      KeywordShowMode.Both
    },
    {
      KeywordBtnType.UI_Char1_QTE,
      KeywordShowMode.Both
    },
    {
      KeywordBtnType.UI_Char2_QTE,
      KeywordShowMode.Both
    },
    {
      KeywordBtnType.UI_Skill_Slide,
      KeywordShowMode.NotOnline
    },
    {
      KeywordBtnType.UI_OnlineContent,
      KeywordShowMode.Online
    },
    {
      KeywordBtnType.UI_Chat,
      KeywordShowMode.Both
    },
    {
      KeywordBtnType.UI_GameChat,
      KeywordShowMode.Both
    },
    {
      KeywordBtnType.UI_ObtainTip,
      KeywordShowMode.Both
    },
    {
      KeywordBtnType.UI_TaskPrompt,
      KeywordShowMode.Both
    }
  };
  public Dictionary<KeywordBtnType, KeywordOperateType> maskOperateDic = new Dictionary<KeywordBtnType, KeywordOperateType>();
}
