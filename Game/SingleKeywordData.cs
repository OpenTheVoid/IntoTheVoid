// Decompiled with JetBrains decompiler
// Type: SingleKeywordData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;
using UnityEngine.Serialization;
using XLua;

#nullable disable
[LuaCallCSharp(GenFlag.No)]
public class SingleKeywordData
{
  public Dictionary<KeywordBtnType, SingleKeywordData.KeywordSetData> keywordDict = new Dictionary<KeywordBtnType, SingleKeywordData.KeywordSetData>()
  {
    {
      KeywordBtnType.UI_Skill_Fixed_joy,
      new SingleKeywordData.KeywordSetData()
      {
        isHide = false,
        scale = 1f,
        fade = 1f,
        xPos = 330f,
        yPos = 290f,
        xPivot = 0.5f,
        yPivot = 0.5f,
        anchorsMinX = 0.0f,
        anchorsMinY = 0.0f,
        anchorsMaxX = 0.0f,
        anchorsMaxY = 0.0f
      }
    },
    {
      KeywordBtnType.UI_Skill_Fixed_Fire,
      new SingleKeywordData.KeywordSetData()
      {
        isHide = false,
        scale = 1f,
        fade = 1f,
        xPos = 1564f,
        yPos = -621f,
        xPivot = 0.5f,
        yPivot = 0.5f,
        anchorsMinX = 0.0f,
        anchorsMinY = 1f,
        anchorsMaxX = 0.0f,
        anchorsMaxY = 1f
      }
    },
    {
      KeywordBtnType.UI_Skill_AC,
      new SingleKeywordData.KeywordSetData()
      {
        isHide = false,
        scale = 1f,
        fade = 1f,
        xPos = -260f,
        yPos = 248f,
        xPivot = 0.5f,
        yPivot = 0.5f,
        anchorsMinX = 1f,
        anchorsMinY = 0.0f,
        anchorsMaxX = 1f,
        anchorsMaxY = 0.0f
      }
    },
    {
      KeywordBtnType.UI_Skill_A4,
      new SingleKeywordData.KeywordSetData()
      {
        isHide = false,
        scale = 1f,
        fade = 1f,
        xPos = -120f,
        yPos = 120f,
        xPivot = 0.5f,
        yPivot = 0.5f,
        anchorsMinX = 1f,
        anchorsMinY = 0.0f,
        anchorsMaxX = 1f,
        anchorsMaxY = 0.0f
      }
    },
    {
      KeywordBtnType.UI_Skill_A5,
      new SingleKeywordData.KeywordSetData()
      {
        isHide = false,
        scale = 1f,
        fade = 1f,
        xPos = -240f,
        yPos = 120f,
        xPivot = 0.5f,
        yPivot = 0.5f,
        anchorsMinX = 1f,
        anchorsMinY = 0.0f,
        anchorsMaxX = 1f,
        anchorsMaxY = 0.0f
      }
    },
    {
      KeywordBtnType.UI_Skill_Jump,
      new SingleKeywordData.KeywordSetData()
      {
        isHide = false,
        scale = 1f,
        fade = 1f,
        xPos = -120f,
        yPos = 248f,
        xPivot = 0.5f,
        yPivot = 0.5f,
        anchorsMinX = 1f,
        anchorsMinY = 0.0f,
        anchorsMaxX = 1f,
        anchorsMaxY = 0.0f
      }
    },
    {
      KeywordBtnType.UI_Skill_Use,
      new SingleKeywordData.KeywordSetData()
      {
        isHide = false,
        scale = 1f,
        fade = 1f,
        xPos = 310f,
        yPos = -195f,
        xPivot = 0.5f,
        yPivot = 0.5f,
        anchorsMinX = 0.5f,
        anchorsMinY = 0.5f,
        anchorsMaxX = 0.5f,
        anchorsMaxY = 0.5f
      }
    },
    {
      KeywordBtnType.UI_Skill_T1,
      new SingleKeywordData.KeywordSetData()
      {
        isHide = false,
        scale = 1f,
        fade = 1f,
        xPos = -114.7f,
        yPos = 312f,
        xPivot = 0.5f,
        yPivot = 0.5f,
        anchorsMinX = 1f,
        anchorsMinY = 0.5f,
        anchorsMaxX = 1f,
        anchorsMaxY = 0.5f
      }
    },
    {
      KeywordBtnType.UI_Skill_T2,
      new SingleKeywordData.KeywordSetData()
      {
        isHide = false,
        scale = 1f,
        fade = 1f,
        xPos = -120f,
        yPos = 180f,
        xPivot = 0.5f,
        yPivot = 0.5f,
        anchorsMinX = 1f,
        anchorsMinY = 0.5f,
        anchorsMaxX = 1f,
        anchorsMaxY = 0.5f
      }
    },
    {
      KeywordBtnType.UI_Skill_T3,
      new SingleKeywordData.KeywordSetData()
      {
        isHide = false,
        scale = 1f,
        fade = 1f,
        xPos = -114.7f,
        yPos = 160f,
        xPivot = 0.5f,
        yPivot = 0.5f,
        anchorsMinX = 1f,
        anchorsMinY = 0.5f,
        anchorsMaxX = 1f,
        anchorsMaxY = 0.5f
      }
    },
    {
      KeywordBtnType.UI_Skill_Focus,
      new SingleKeywordData.KeywordSetData()
      {
        isHide = false,
        scale = 1f,
        fade = 1f,
        xPos = -439f,
        yPos = 744f,
        xPivot = 0.5f,
        yPivot = 0.5f,
        anchorsMinX = 1f,
        anchorsMinY = 0.0f,
        anchorsMaxX = 1f,
        anchorsMaxY = 0.0f
      }
    },
    {
      KeywordBtnType.UI_SettingBtn,
      new SingleKeywordData.KeywordSetData()
      {
        isHide = false,
        scale = 1f,
        fade = 1f,
        xPos = 105f,
        yPos = -60f,
        xPivot = 0.5f,
        yPivot = 0.5f,
        anchorsMinX = 0.0f,
        anchorsMinY = 1f,
        anchorsMaxX = 0.0f,
        anchorsMaxY = 1f
      }
    },
    {
      KeywordBtnType.UI_MiniMap,
      new SingleKeywordData.KeywordSetData()
      {
        isHide = false,
        scale = 1f,
        fade = 1f,
        xPos = 243.4f,
        yPos = -171.3f,
        xPivot = 0.5f,
        yPivot = 0.5f,
        anchorsMinX = 0.0f,
        anchorsMinY = 1f,
        anchorsMaxX = 0.0f,
        anchorsMaxY = 1f
      }
    },
    {
      KeywordBtnType.UI_Quest,
      new SingleKeywordData.KeywordSetData()
      {
        isHide = false,
        scale = 1f,
        fade = 1f,
        xPos = 266f,
        yPos = -414f,
        xPivot = 0.5f,
        yPivot = 0.5f,
        anchorsMinX = 0.0f,
        anchorsMinY = 1f,
        anchorsMaxX = 0.0f,
        anchorsMaxY = 1f
      }
    },
    {
      KeywordBtnType.UI_GunArea,
      new SingleKeywordData.KeywordSetData()
      {
        isHide = false,
        scale = 1f,
        fade = 1f,
        xPos = -335.5f,
        yPos = 65f,
        xPivot = 0.5f,
        yPivot = 0.5f,
        anchorsMinX = 0.5f,
        anchorsMinY = 0.0f,
        anchorsMaxX = 0.5f,
        anchorsMaxY = 0.0f
      }
    },
    {
      KeywordBtnType.UI_BarGroup,
      new SingleKeywordData.KeywordSetData()
      {
        isHide = false,
        scale = 1f,
        fade = 1f,
        xPos = 0.0f,
        yPos = 65f,
        xPivot = 0.5f,
        yPivot = 0.5f,
        anchorsMinX = 0.5f,
        anchorsMinY = 0.0f,
        anchorsMaxX = 0.5f,
        anchorsMaxY = 0.0f
      }
    },
    {
      KeywordBtnType.UI_BuffScroll,
      new SingleKeywordData.KeywordSetData()
      {
        isHide = false,
        scale = 1f,
        fade = 1f,
        xPos = 0.0f,
        yPos = 106f,
        xPivot = 0.5f,
        yPivot = 0.0f,
        anchorsMinX = 0.5f,
        anchorsMinY = 0.0f,
        anchorsMaxX = 0.5f,
        anchorsMaxY = 0.0f
      }
    },
    {
      KeywordBtnType.UI_Skill_M,
      new SingleKeywordData.KeywordSetData()
      {
        isHide = false,
        scale = 1f,
        fade = 1f,
        xPos = -120f,
        yPos = 60f,
        xPivot = 0.5f,
        yPivot = 0.5f,
        anchorsMinX = 1f,
        anchorsMinY = 0.5f,
        anchorsMaxX = 1f,
        anchorsMaxY = 0.5f
      }
    },
    {
      KeywordBtnType.UI_Skill_R,
      new SingleKeywordData.KeywordSetData()
      {
        isHide = false,
        scale = 1f,
        fade = 1f,
        xPos = -480f,
        yPos = 120f,
        xPivot = 0.5f,
        yPivot = 0.5f,
        anchorsMinX = 1f,
        anchorsMinY = 0.0f,
        anchorsMaxX = 1f,
        anchorsMaxY = 0.0f
      }
    },
    {
      KeywordBtnType.UI_Skill_R4,
      new SingleKeywordData.KeywordSetData()
      {
        isHide = false,
        scale = 1f,
        fade = 1f,
        xPos = -480f,
        yPos = 120f,
        xPivot = 0.5f,
        yPivot = 0.5f,
        anchorsMinX = 1f,
        anchorsMinY = 0.0f,
        anchorsMaxX = 1f,
        anchorsMaxY = 0.0f
      }
    },
    {
      KeywordBtnType.UI_SKill_A1,
      new SingleKeywordData.KeywordSetData()
      {
        isHide = false,
        scale = 1f,
        fade = 1f,
        xPos = -360f,
        yPos = 120f,
        xPivot = 0.5f,
        yPivot = 0.5f,
        anchorsMinX = 1f,
        anchorsMinY = 0.0f,
        anchorsMaxX = 1f,
        anchorsMaxY = 0.0f
      }
    },
    {
      KeywordBtnType.UI_OnlineContent,
      new SingleKeywordData.KeywordSetData()
      {
        isHide = false,
        scale = 1f,
        fade = 1f,
        xPos = -191f,
        yPos = -272f,
        xPivot = 0.5f,
        yPivot = 0.5f,
        anchorsMinX = 1f,
        anchorsMinY = 1f,
        anchorsMaxX = 1f,
        anchorsMaxY = 1f
      }
    },
    {
      KeywordBtnType.UI_Chat,
      new SingleKeywordData.KeywordSetData()
      {
        isHide = false,
        scale = 1f,
        fade = 1f,
        xPos = -876f,
        yPos = 54f,
        xPivot = 0.5f,
        yPivot = 0.5f,
        anchorsMinX = 0.5f,
        anchorsMinY = 0.0f,
        anchorsMaxX = 0.5f,
        anchorsMaxY = 0.0f
      }
    },
    {
      KeywordBtnType.UI_ObtainTip,
      new SingleKeywordData.KeywordSetData()
      {
        isHide = false,
        scale = 1f,
        fade = 1f,
        xPos = -876f,
        yPos = 54f,
        xPivot = 0.5f,
        yPivot = 0.5f,
        anchorsMinX = 0.5f,
        anchorsMinY = 0.0f,
        anchorsMaxX = 0.5f
      }
    }
  };

  public static SkillIndex UIType2SkillIndex(KeywordBtnType type)
  {
    SkillIndex skillIndex;
    switch (type)
    {
      case KeywordBtnType.UI_Skill_AC:
        skillIndex = SkillIndex.Skill_AC;
        break;
      case KeywordBtnType.UI_Skill_A4:
        skillIndex = SkillIndex.Skill_A4;
        break;
      case KeywordBtnType.UI_Skill_A5:
        skillIndex = SkillIndex.Skill_A5;
        break;
      case KeywordBtnType.UI_Skill_T1:
        skillIndex = SkillIndex.Skill_T1;
        break;
      case KeywordBtnType.UI_Skill_T2:
        skillIndex = SkillIndex.Skill_T2;
        break;
      case KeywordBtnType.UI_Skill_T3:
        skillIndex = SkillIndex.Skill_T3;
        break;
      case KeywordBtnType.UI_Skill_M:
        skillIndex = SkillIndex.SupportWheel;
        break;
      case KeywordBtnType.UI_SKill_A1:
        skillIndex = SkillIndex.Skill_A1;
        break;
      case KeywordBtnType.UI_Skill_R:
        skillIndex = SkillIndex.Skill_R;
        break;
      case KeywordBtnType.UI_Skill_R4:
        skillIndex = SkillIndex.Skill_R4;
        break;
      case KeywordBtnType.UI_Skill_Jump:
        skillIndex = SkillIndex.Skill_Jump;
        break;
      case KeywordBtnType.UI_Skill_Use:
        skillIndex = SkillIndex.Skill_Use;
        break;
      case KeywordBtnType.UI_Skill_Focus:
        skillIndex = SkillIndex.Skill_FocusState;
        break;
      case KeywordBtnType.UI_Skill_Fixed_Fire:
        skillIndex = SkillIndex.Skill_Fixed_Fire;
        break;
      case KeywordBtnType.UI_Skill_Fixed_joy:
        skillIndex = SkillIndex.Skill_Fixed_joy;
        break;
      case KeywordBtnType.UI_Char1_QTE:
        skillIndex = SkillIndex.Skill_Team_QTE1;
        break;
      case KeywordBtnType.UI_Char2_QTE:
        skillIndex = SkillIndex.Skill_Team_QTE2;
        break;
      case KeywordBtnType.UI_Skill_FocusGear:
        skillIndex = SkillIndex.Skill_FocusGear;
        break;
      case KeywordBtnType.UI_Skill_Slide:
        skillIndex = SkillIndex.Skill_Slide;
        break;
      case KeywordBtnType.UI_Skill_ExitTransform:
        skillIndex = SkillIndex.Skill_ExitTransform;
        break;
      default:
        skillIndex = SkillIndex.Null;
        break;
    }
    return skillIndex;
  }

  public static KeywordBtnType SkillIndex2UIType(SkillIndex type)
  {
    KeywordBtnType keywordBtnType;
    switch (type)
    {
      case SkillIndex.Skill_A4:
        keywordBtnType = KeywordBtnType.UI_Skill_A4;
        break;
      case SkillIndex.Skill_Team_QTE1:
        keywordBtnType = KeywordBtnType.UI_Char1_QTE;
        break;
      case SkillIndex.Skill_Team_QTE2:
        keywordBtnType = KeywordBtnType.UI_Char2_QTE;
        break;
      case SkillIndex.Skill_Jump:
        keywordBtnType = KeywordBtnType.UI_Skill_Jump;
        break;
      case SkillIndex.Skill_Fixed_Fire:
        keywordBtnType = KeywordBtnType.UI_Skill_Fixed_Fire;
        break;
      case SkillIndex.Skill_Fixed_joy:
        keywordBtnType = KeywordBtnType.UI_Skill_Fixed_joy;
        break;
      case SkillIndex.Skill_Use:
        keywordBtnType = KeywordBtnType.UI_Skill_Use;
        break;
      case SkillIndex.Skill_T1:
        keywordBtnType = KeywordBtnType.UI_Skill_T1;
        break;
      case SkillIndex.Skill_T2:
        keywordBtnType = KeywordBtnType.UI_Skill_T2;
        break;
      case SkillIndex.Skill_AC:
        keywordBtnType = KeywordBtnType.UI_Skill_AC;
        break;
      case SkillIndex.Skill_T3:
        keywordBtnType = KeywordBtnType.UI_Skill_T3;
        break;
      case SkillIndex.Skill_FocusState:
        keywordBtnType = KeywordBtnType.UI_Skill_Focus;
        break;
      case SkillIndex.Skill_A5:
        keywordBtnType = KeywordBtnType.UI_Skill_A5;
        break;
      case SkillIndex.Skill_FocusGear:
        keywordBtnType = KeywordBtnType.UI_Skill_FocusGear;
        break;
      case SkillIndex.Skill_Slide:
        keywordBtnType = KeywordBtnType.UI_Skill_Slide;
        break;
      case SkillIndex.Skill_ExitTransform:
        keywordBtnType = KeywordBtnType.UI_Skill_ExitTransform;
        break;
      case SkillIndex.SupportWheel:
        keywordBtnType = KeywordBtnType.UI_Skill_M;
        break;
      default:
        keywordBtnType = KeywordBtnType.Null;
        break;
    }
    return keywordBtnType;
  }

  [Serializable]
  public struct KeywordSetData
  {
    public float scale;
    [Range(0.0f, 1f)]
    public float fade;
    public float xPos;
    public float yPos;
    public float xPivot;
    public float yPivot;
    public bool isHide;
    [FormerlySerializedAs("anchors_min_x")]
    public float anchorsMinX;
    [FormerlySerializedAs("anchors_min_y")]
    public float anchorsMinY;
    [FormerlySerializedAs("anchors_max_x")]
    public float anchorsMaxX;
    [FormerlySerializedAs("anchors_max_y")]
    public float anchorsMaxY;
  }
}
