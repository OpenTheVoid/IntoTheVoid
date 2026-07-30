// Decompiled with JetBrains decompiler
// Type: ModelConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class ModelConfig
{
  public const string bubble = "bubble";
  public const string blastoise = "blastoise";
  public const string human = "human";
  public const string dog = "dog";
  public const string humanvarietal = "humanvarietal";
  public const string basics = "basics";
  public const string centaur = "centaur";
  public const string airship = "airship";
  private const string Pistol = "Pistol";
  private const string Rocket = "Rocket";
  private const string BlasterTip = "BlasterTip";
  private const string BlasterTank = "BlasterTank";
  private const string Lantern = "Lantern";
  private const string Bow = "Bow";
  private const string Gatlin = "Gatlin";
  public static Dictionary<string, ModelType> ENM_MODETYPE_S2E = new Dictionary<string, ModelType>()
  {
    {
      nameof (bubble),
      ModelType.bubble
    },
    {
      nameof (blastoise),
      ModelType.blastoise
    },
    {
      nameof (human),
      ModelType.human
    },
    {
      nameof (dog),
      ModelType.dog
    },
    {
      nameof (humanvarietal),
      ModelType.humanvarietal
    },
    {
      nameof (basics),
      ModelType.basics
    },
    {
      nameof (centaur),
      ModelType.centaur
    },
    {
      nameof (airship),
      ModelType.airship
    }
  };
  public static string[] ENM_MODEL_POINTS = new string[14]
  {
    "Bip001 Spine",
    "Bip001 Head",
    "Bip001 L Hand",
    "Bip001 R Hand",
    "Bip001 L Foot",
    "Bip001 R Foot",
    "attack1",
    "attack2",
    "attack2",
    "point1",
    "point2",
    "point3",
    "point4",
    "ring"
  };
  public static Dictionary<string, string[]> ENM_MODELPONIT_T2PS = new Dictionary<string, string[]>()
  {
    {
      nameof (bubble),
      new string[4]{ "chest", "head", "foot", "attack" }
    },
    {
      nameof (blastoise),
      new string[8]
      {
        "chest",
        "head",
        "hand",
        "hand2",
        "foot",
        "foot2",
        "attack",
        "attack2"
      }
    },
    {
      nameof (human),
      new string[8]
      {
        "Bip001 Spine",
        "Bip001 Head",
        "Bip001 L Hand",
        "Bip001 R Hand",
        "Bip001 L Foot",
        "Bip001 R Foot",
        "attack",
        "attack2"
      }
    },
    {
      nameof (dog),
      new string[7]
      {
        "chest",
        "head",
        "hand",
        "hand2",
        "foot",
        "foot2",
        "attack"
      }
    },
    {
      nameof (humanvarietal),
      new string[8]
      {
        "Bip001 Spine",
        "Bip001 Head",
        "Bip001 L Hand",
        "Bip001 R Hand",
        "Bip001 L Foot",
        "Bip001 R Foot",
        "attack",
        "attack2"
      }
    },
    {
      nameof (basics),
      new string[2]{ "chest", "attack" }
    },
    {
      nameof (centaur),
      new string[4]{ "chest", "head", "attack", "attack2" }
    },
    {
      nameof (airship),
      new string[7]
      {
        "chest",
        "head",
        "hand",
        "hand2",
        "foot",
        "attack",
        "attack2"
      }
    }
  };
  public static Dictionary<string, WeaponModelType> WEAPON_MODETYPE_S2E = new Dictionary<string, WeaponModelType>()
  {
    {
      nameof (Pistol),
      WeaponModelType.Pistol
    },
    {
      nameof (BlasterTip),
      WeaponModelType.BlasterTip
    },
    {
      nameof (BlasterTank),
      WeaponModelType.BlasterTank
    },
    {
      nameof (Rocket),
      WeaponModelType.Rocket
    },
    {
      nameof (Lantern),
      WeaponModelType.Lantern
    },
    {
      nameof (Bow),
      WeaponModelType.Bow
    },
    {
      nameof (Gatlin),
      WeaponModelType.Gatlin
    }
  };
  public static Dictionary<string, string[]> WEAPON_MODELPONIT_T2PS = new Dictionary<string, string[]>()
  {
    {
      nameof (Pistol),
      new string[4]{ "wAttack", "wAttack2", "wAdorm", "wAdorm2" }
    },
    {
      nameof (BlasterTip),
      new string[2]{ "wAttack", "wAdorm" }
    },
    {
      nameof (BlasterTank),
      new string[0]
    },
    {
      nameof (Rocket),
      new string[3]{ "wAttack", "wAdorm", "wAdorm2" }
    },
    {
      nameof (Lantern),
      new string[2]{ "wAttack", "wAdorm" }
    },
    {
      nameof (Bow),
      new string[3]{ "wAttack", "wAdorm", "wAdorm2" }
    },
    {
      nameof (Gatlin),
      new string[3]{ "wAttack", "wAdorm", "wAdorm2" }
    }
  };
  public static Dictionary<string, Dictionary<HandType, Dictionary<WeaponPointType, string>>> WEAPON_MODELPONIT_MAPPING = new Dictionary<string, Dictionary<HandType, Dictionary<WeaponPointType, string>>>()
  {
    {
      nameof (Pistol),
      new Dictionary<HandType, Dictionary<WeaponPointType, string>>()
      {
        {
          HandType.Gun1,
          new Dictionary<WeaponPointType, string>()
          {
            {
              WeaponPointType.wAttack,
              "wAttack"
            },
            {
              WeaponPointType.wAdorm,
              "wAdorm"
            }
          }
        },
        {
          HandType.Gun2,
          new Dictionary<WeaponPointType, string>()
          {
            {
              WeaponPointType.wAttack2,
              "wAttack"
            },
            {
              WeaponPointType.wAdorm2,
              "wAdorm"
            }
          }
        }
      }
    },
    {
      nameof (BlasterTip),
      new Dictionary<HandType, Dictionary<WeaponPointType, string>>()
      {
        {
          HandType.Gun1,
          new Dictionary<WeaponPointType, string>()
          {
            {
              WeaponPointType.wAttack2,
              "wAttack"
            },
            {
              WeaponPointType.wAdorm2,
              "wAdorm"
            }
          }
        },
        {
          HandType.Gun2,
          new Dictionary<WeaponPointType, string>()
          {
            {
              WeaponPointType.wAttack2,
              "wAttack"
            },
            {
              WeaponPointType.wAdorm2,
              "wAdorm"
            }
          }
        }
      }
    },
    {
      nameof (BlasterTank),
      new Dictionary<HandType, Dictionary<WeaponPointType, string>>()
      {
        {
          HandType.Gun2,
          new Dictionary<WeaponPointType, string>()
        }
      }
    },
    {
      nameof (Rocket),
      new Dictionary<HandType, Dictionary<WeaponPointType, string>>()
      {
        {
          HandType.Gun1,
          new Dictionary<WeaponPointType, string>()
          {
            {
              WeaponPointType.wAttack,
              "wAttack"
            },
            {
              WeaponPointType.wAdorm,
              "wAdorm"
            }
          }
        }
      }
    },
    {
      nameof (Lantern),
      new Dictionary<HandType, Dictionary<WeaponPointType, string>>()
      {
        {
          HandType.Gun1,
          new Dictionary<WeaponPointType, string>()
          {
            {
              WeaponPointType.wAttack,
              "wAttack"
            },
            {
              WeaponPointType.wAdorm,
              "wAdorm"
            }
          }
        }
      }
    },
    {
      nameof (Bow),
      new Dictionary<HandType, Dictionary<WeaponPointType, string>>()
      {
        {
          HandType.Gun1,
          new Dictionary<WeaponPointType, string>()
          {
            {
              WeaponPointType.wAttack,
              "wAttack"
            },
            {
              WeaponPointType.wAdorm,
              "wAdorm"
            }
          }
        },
        {
          HandType.Gun2,
          new Dictionary<WeaponPointType, string>()
          {
            {
              WeaponPointType.wAdorm2,
              "wAdorm2"
            }
          }
        }
      }
    },
    {
      nameof (Gatlin),
      new Dictionary<HandType, Dictionary<WeaponPointType, string>>()
      {
        {
          HandType.Gun1,
          new Dictionary<WeaponPointType, string>()
          {
            {
              WeaponPointType.wAttack,
              "wAttack"
            },
            {
              WeaponPointType.wAdorm,
              "wAdorm"
            }
          }
        },
        {
          HandType.Gun2,
          new Dictionary<WeaponPointType, string>()
          {
            {
              WeaponPointType.wAdorm,
              "wAdorm2"
            }
          }
        }
      }
    }
  };
  public static readonly HashSet<string> CharacterModelNameHashSet = new HashSet<string>()
  {
    "Bip001 Spine",
    "Bip001 Head",
    "Bip001 L Hand",
    "Bip001 R Hand",
    "Bip001 L Foot",
    "Bip001 R Foot",
    "attack1",
    "attack2",
    "attack3",
    "point1",
    "point2",
    "point3",
    "point4",
    "point5",
    "point6",
    "point7",
    "point8",
    "point9",
    "point10",
    "point11",
    "point12",
    "point13",
    "point14",
    "point15",
    "point16",
    "point17",
    "point18",
    "point19",
    "point20",
    "point21",
    "point22",
    "point23",
    "point24",
    "point25",
    "point26",
    "point27",
    "point28",
    "point29",
    "point30",
    "point31",
    "buffPoint",
    "ring",
    "YizhiqiParent",
    "WeaponFX",
    "WeaponFX2",
    "WeaponFX3",
    "WeaponFX4",
    "WeaponFX5",
    "WeaponFX6",
    "WeaponFX7",
    "WeaponFX8",
    "Bip001 L Forearm",
    "Bip001 R Forearm",
    "Bip001 L Calf",
    "Bip001 R Calf",
    "PDA"
  };
  public static readonly Dictionary<string, TPSData.PointType> ReversedMapping = new Dictionary<string, TPSData.PointType>()
  {
    {
      "Bip001 Spine",
      TPSData.PointType.chest
    },
    {
      "Bip001 Head",
      TPSData.PointType.head
    },
    {
      "Bip001 L Hand",
      TPSData.PointType.hand
    },
    {
      "Bip001 R Hand",
      TPSData.PointType.hand2
    },
    {
      "Bip001 L Foot",
      TPSData.PointType.foot
    },
    {
      "Bip001 R Foot",
      TPSData.PointType.foot2
    },
    {
      "attack1",
      TPSData.PointType.attack
    },
    {
      "attack2",
      TPSData.PointType.attack2
    },
    {
      "attack3",
      TPSData.PointType.attack3
    },
    {
      "point1",
      TPSData.PointType.point1
    },
    {
      "point2",
      TPSData.PointType.point2
    },
    {
      "point3",
      TPSData.PointType.point3
    },
    {
      "point4",
      TPSData.PointType.point4
    },
    {
      "point5",
      TPSData.PointType.point5
    },
    {
      "point6",
      TPSData.PointType.point6
    },
    {
      "point7",
      TPSData.PointType.point7
    },
    {
      "point8",
      TPSData.PointType.point8
    },
    {
      "point9",
      TPSData.PointType.point9
    },
    {
      "point10",
      TPSData.PointType.point10
    },
    {
      "point11",
      TPSData.PointType.point11
    },
    {
      "point12",
      TPSData.PointType.point12
    },
    {
      "point13",
      TPSData.PointType.point13
    },
    {
      "point14",
      TPSData.PointType.point14
    },
    {
      "point15",
      TPSData.PointType.point15
    },
    {
      "point16",
      TPSData.PointType.point16
    },
    {
      "point17",
      TPSData.PointType.point17
    },
    {
      "point18",
      TPSData.PointType.point18
    },
    {
      "point19",
      TPSData.PointType.point19
    },
    {
      "point20",
      TPSData.PointType.point20
    },
    {
      "point21",
      TPSData.PointType.point21
    },
    {
      "point22",
      TPSData.PointType.point22
    },
    {
      "point23",
      TPSData.PointType.point23
    },
    {
      "point24",
      TPSData.PointType.point24
    },
    {
      "point25",
      TPSData.PointType.point25
    },
    {
      "point26",
      TPSData.PointType.point26
    },
    {
      "point27",
      TPSData.PointType.point27
    },
    {
      "point28",
      TPSData.PointType.point28
    },
    {
      "point29",
      TPSData.PointType.point29
    },
    {
      "point30",
      TPSData.PointType.point30
    },
    {
      "point31",
      TPSData.PointType.point31
    },
    {
      "point32",
      TPSData.PointType.point32
    },
    {
      "point33",
      TPSData.PointType.point33
    },
    {
      "point34",
      TPSData.PointType.point34
    },
    {
      "point35",
      TPSData.PointType.point35
    },
    {
      "point36",
      TPSData.PointType.point36
    },
    {
      "point37",
      TPSData.PointType.point37
    },
    {
      "point38",
      TPSData.PointType.point38
    },
    {
      "point39",
      TPSData.PointType.point39
    },
    {
      "point40",
      TPSData.PointType.point40
    },
    {
      "buffPoint",
      TPSData.PointType.buffPoint
    },
    {
      "ring",
      TPSData.PointType.ring
    },
    {
      "YizhiqiParent",
      TPSData.PointType.yizhiqi
    },
    {
      "WeaponFX",
      TPSData.PointType.WeaponFX
    },
    {
      "WeaponFX2",
      TPSData.PointType.WeaponFX2
    },
    {
      "WeaponFX3",
      TPSData.PointType.WeaponFX3
    },
    {
      "WeaponFX4",
      TPSData.PointType.WeaponFX4
    },
    {
      "WeaponFX5",
      TPSData.PointType.WeaponFX5
    },
    {
      "WeaponFX6",
      TPSData.PointType.WeaponFX6
    },
    {
      "WeaponFX7",
      TPSData.PointType.WeaponFX7
    },
    {
      "WeaponFX8",
      TPSData.PointType.WeaponFX8
    },
    {
      "Bip001 L Forearm",
      TPSData.PointType.elbow
    },
    {
      "Bip001 R Forearm",
      TPSData.PointType.elbow2
    },
    {
      "Bip001 L Calf",
      TPSData.PointType.knee
    },
    {
      "Bip001 R Calf",
      TPSData.PointType.knee2
    },
    {
      "PDA",
      TPSData.PointType.PDA
    },
    {
      "FixedChest",
      TPSData.PointType.fixedChest
    }
  };
  public static readonly HashSet<string> ModelNameHashSet = new HashSet<string>()
  {
    "Bip001 Spine",
    "Bip001 Head",
    "Bip001 L Hand",
    "Bip001 R Hand",
    "Bip001 L Foot",
    "Bip001 R Foot",
    "attack1",
    "attack2",
    "attack3",
    "point1",
    "point2",
    "point3",
    "point4",
    "point5",
    "point6",
    "point7",
    "point8",
    "point9",
    "point10",
    "point11",
    "point12",
    "point13",
    "point14",
    "point15",
    "point16",
    "point17",
    "point18",
    "point19",
    "point20",
    "point21",
    "point22",
    "point23",
    "point24",
    "point25",
    "point26",
    "point27",
    "point28",
    "point29",
    "point30",
    "point31",
    "point32",
    "point33",
    "point34",
    "point35",
    "point36",
    "point37",
    "point38",
    "point39",
    "point40",
    "buffPoint",
    "entityPoint",
    "ring",
    "ArtFixChest1",
    "ArtFixChest2",
    "ArtFixChest3",
    "ArtFixChest4",
    "WeaponFX",
    "WeaponFX2",
    "WeaponFX3",
    "WeaponFX4",
    "WeaponFX5",
    "WeaponFX6",
    "WeaponFX7",
    "WeaponFX8",
    "FixedChest",
    "PDA"
  };
  public static readonly Dictionary<string, TPSData.PointType> MONSTER_MODEL_MAPPING = new Dictionary<string, TPSData.PointType>()
  {
    {
      "Bip001 Spine",
      TPSData.PointType.chest
    },
    {
      "Bip001 Head",
      TPSData.PointType.head
    },
    {
      "Bip001 L Hand",
      TPSData.PointType.hand
    },
    {
      "Bip001 R Hand",
      TPSData.PointType.hand2
    },
    {
      "Bip001 L Foot",
      TPSData.PointType.foot
    },
    {
      "Bip001 R Foot",
      TPSData.PointType.foot2
    },
    {
      "attack1",
      TPSData.PointType.attack
    },
    {
      "attack2",
      TPSData.PointType.attack2
    },
    {
      "attack3",
      TPSData.PointType.attack3
    },
    {
      "point1",
      TPSData.PointType.point1
    },
    {
      "point2",
      TPSData.PointType.point2
    },
    {
      "point3",
      TPSData.PointType.point3
    },
    {
      "point4",
      TPSData.PointType.point4
    },
    {
      "point5",
      TPSData.PointType.point5
    },
    {
      "point6",
      TPSData.PointType.point6
    },
    {
      "point7",
      TPSData.PointType.point7
    },
    {
      "point8",
      TPSData.PointType.point8
    },
    {
      "point9",
      TPSData.PointType.point9
    },
    {
      "point10",
      TPSData.PointType.point10
    },
    {
      "point11",
      TPSData.PointType.point11
    },
    {
      "point12",
      TPSData.PointType.point12
    },
    {
      "point13",
      TPSData.PointType.point13
    },
    {
      "point14",
      TPSData.PointType.point14
    },
    {
      "point15",
      TPSData.PointType.point15
    },
    {
      "point16",
      TPSData.PointType.point16
    },
    {
      "point17",
      TPSData.PointType.point17
    },
    {
      "point18",
      TPSData.PointType.point18
    },
    {
      "point19",
      TPSData.PointType.point19
    },
    {
      "point20",
      TPSData.PointType.point20
    },
    {
      "point21",
      TPSData.PointType.point21
    },
    {
      "point32",
      TPSData.PointType.point32
    },
    {
      "point33",
      TPSData.PointType.point33
    },
    {
      "point34",
      TPSData.PointType.point34
    },
    {
      "point35",
      TPSData.PointType.point35
    },
    {
      "point36",
      TPSData.PointType.point36
    },
    {
      "point37",
      TPSData.PointType.point37
    },
    {
      "point38",
      TPSData.PointType.point38
    },
    {
      "point39",
      TPSData.PointType.point39
    },
    {
      "point40",
      TPSData.PointType.point40
    },
    {
      "buffPoint",
      TPSData.PointType.buffPoint
    },
    {
      "entityPoint",
      TPSData.PointType.entityPoint
    },
    {
      "ring",
      TPSData.PointType.ring
    },
    {
      "WeaponFX",
      TPSData.PointType.WeaponFX
    },
    {
      "WeaponFX2",
      TPSData.PointType.WeaponFX2
    },
    {
      "WeaponFX3",
      TPSData.PointType.WeaponFX3
    },
    {
      "WeaponFX4",
      TPSData.PointType.WeaponFX4
    },
    {
      "WeaponFX5",
      TPSData.PointType.WeaponFX5
    },
    {
      "WeaponFX6",
      TPSData.PointType.WeaponFX6
    },
    {
      "WeaponFX7",
      TPSData.PointType.WeaponFX7
    },
    {
      "WeaponFX8",
      TPSData.PointType.WeaponFX8
    },
    {
      "ArtFixChest1",
      TPSData.PointType.ArtFixChest1
    },
    {
      "ArtFixChest2",
      TPSData.PointType.ArtFixChest2
    },
    {
      "ArtFixChest3",
      TPSData.PointType.ArtFixChest3
    },
    {
      "ArtFixChest4",
      TPSData.PointType.ArtFixChest4
    },
    {
      "FixedChest",
      TPSData.PointType.fixedChest
    }
  };
  public static Dictionary<TPSData.PointType, string> MONSTER_HURTBOX_MAPPING = new Dictionary<TPSData.PointType, string>()
  {
    {
      TPSData.PointType.chest,
      "chest"
    },
    {
      TPSData.PointType.head,
      "Head"
    },
    {
      TPSData.PointType.hand,
      "Hand_L"
    },
    {
      TPSData.PointType.hand2,
      "Hand_R"
    },
    {
      TPSData.PointType.foot,
      "Foot_L"
    },
    {
      TPSData.PointType.foot2,
      "Foot_R"
    }
  };
  public static Dictionary<int, float> buffPointDic = new Dictionary<int, float>()
  {
    {
      1,
      0.0f
    },
    {
      2,
      180f
    },
    {
      3,
      90f
    },
    {
      4,
      270f
    },
    {
      5,
      45f
    },
    {
      6,
      225f
    },
    {
      7,
      315f
    },
    {
      8,
      135f
    },
    {
      9,
      22.5f
    },
    {
      10,
      202.5f
    },
    {
      11,
      337.5f
    },
    {
      12,
      157.5f
    },
    {
      13,
      67.5f
    },
    {
      14,
      247.5f
    },
    {
      15,
      292.5f
    },
    {
      16 /*0x10*/,
      112.5f
    }
  };
  public static Dictionary<string, Dictionary<TPSData.PointType, string>> ENM_MODELPONIT_MAPPING = new Dictionary<string, Dictionary<TPSData.PointType, string>>()
  {
    {
      nameof (bubble),
      new Dictionary<TPSData.PointType, string>()
      {
        {
          TPSData.PointType.chest,
          "chest"
        },
        {
          TPSData.PointType.head,
          "head"
        },
        {
          TPSData.PointType.hand,
          ""
        },
        {
          TPSData.PointType.hand2,
          ""
        },
        {
          TPSData.PointType.foot,
          "foot"
        },
        {
          TPSData.PointType.foot2,
          ""
        },
        {
          TPSData.PointType.attack,
          "attack"
        },
        {
          TPSData.PointType.attack2,
          ""
        },
        {
          TPSData.PointType.attack3,
          ""
        }
      }
    },
    {
      nameof (human),
      new Dictionary<TPSData.PointType, string>()
      {
        {
          TPSData.PointType.chest,
          "Bip001 Spine"
        },
        {
          TPSData.PointType.head,
          "Bip001 Head"
        },
        {
          TPSData.PointType.hand,
          "Bip001 L Hand"
        },
        {
          TPSData.PointType.hand2,
          "Bip001 R Hand"
        },
        {
          TPSData.PointType.foot,
          "Bip001 L Foot"
        },
        {
          TPSData.PointType.foot2,
          "Bip001 R Foot"
        },
        {
          TPSData.PointType.attack,
          ""
        },
        {
          TPSData.PointType.attack2,
          ""
        },
        {
          TPSData.PointType.attack3,
          ""
        }
      }
    },
    {
      nameof (blastoise),
      new Dictionary<TPSData.PointType, string>()
      {
        {
          TPSData.PointType.chest,
          "chest"
        },
        {
          TPSData.PointType.head,
          "head"
        },
        {
          TPSData.PointType.hand,
          "hand"
        },
        {
          TPSData.PointType.hand2,
          "hand2"
        },
        {
          TPSData.PointType.foot,
          "foot"
        },
        {
          TPSData.PointType.foot2,
          "foot2"
        },
        {
          TPSData.PointType.attack,
          "attack"
        },
        {
          TPSData.PointType.attack2,
          "attack2"
        },
        {
          TPSData.PointType.attack3,
          ""
        }
      }
    },
    {
      nameof (humanvarietal),
      new Dictionary<TPSData.PointType, string>()
      {
        {
          TPSData.PointType.chest,
          "Bip001 Spine"
        },
        {
          TPSData.PointType.head,
          "Bip001 Head"
        },
        {
          TPSData.PointType.hand,
          "Bip001 L Hand"
        },
        {
          TPSData.PointType.hand2,
          "Bip001 R Hand"
        },
        {
          TPSData.PointType.foot,
          "Bip001 L Foot"
        },
        {
          TPSData.PointType.foot2,
          "Bip001 R Foot"
        },
        {
          TPSData.PointType.attack,
          "attack"
        },
        {
          TPSData.PointType.attack2,
          "attack2"
        },
        {
          TPSData.PointType.attack3,
          ""
        }
      }
    },
    {
      nameof (basics),
      new Dictionary<TPSData.PointType, string>()
      {
        {
          TPSData.PointType.chest,
          "chest"
        },
        {
          TPSData.PointType.head,
          ""
        },
        {
          TPSData.PointType.hand,
          ""
        },
        {
          TPSData.PointType.hand2,
          ""
        },
        {
          TPSData.PointType.foot,
          ""
        },
        {
          TPSData.PointType.foot2,
          ""
        },
        {
          TPSData.PointType.attack,
          "attack"
        },
        {
          TPSData.PointType.attack2,
          ""
        },
        {
          TPSData.PointType.attack3,
          ""
        }
      }
    },
    {
      nameof (dog),
      new Dictionary<TPSData.PointType, string>()
      {
        {
          TPSData.PointType.chest,
          "chest"
        },
        {
          TPSData.PointType.head,
          "head"
        },
        {
          TPSData.PointType.hand,
          "hand"
        },
        {
          TPSData.PointType.hand2,
          "hand2"
        },
        {
          TPSData.PointType.foot,
          "foot"
        },
        {
          TPSData.PointType.foot2,
          "foot2"
        },
        {
          TPSData.PointType.attack,
          "attack"
        },
        {
          TPSData.PointType.attack2,
          ""
        },
        {
          TPSData.PointType.attack3,
          ""
        }
      }
    },
    {
      nameof (centaur),
      new Dictionary<TPSData.PointType, string>()
      {
        {
          TPSData.PointType.chest,
          "chest"
        },
        {
          TPSData.PointType.head,
          "head"
        },
        {
          TPSData.PointType.hand,
          ""
        },
        {
          TPSData.PointType.hand2,
          ""
        },
        {
          TPSData.PointType.foot,
          ""
        },
        {
          TPSData.PointType.foot2,
          ""
        },
        {
          TPSData.PointType.attack,
          "attack"
        },
        {
          TPSData.PointType.attack2,
          "attack2"
        },
        {
          TPSData.PointType.attack3,
          ""
        }
      }
    },
    {
      nameof (airship),
      new Dictionary<TPSData.PointType, string>()
      {
        {
          TPSData.PointType.chest,
          "chest"
        },
        {
          TPSData.PointType.head,
          "head"
        },
        {
          TPSData.PointType.hand,
          "hand"
        },
        {
          TPSData.PointType.hand2,
          "hand2"
        },
        {
          TPSData.PointType.foot,
          "foot"
        },
        {
          TPSData.PointType.foot2,
          ""
        },
        {
          TPSData.PointType.attack,
          "attack"
        },
        {
          TPSData.PointType.attack2,
          "attack2"
        },
        {
          TPSData.PointType.attack3,
          "attack3"
        }
      }
    }
  };

  public static string WEAPON_TYPE2NAME(WeaponModelType type)
  {
    string str;
    if (new Dictionary<WeaponModelType, string>()
    {
      {
        WeaponModelType.Pistol,
        "Pistol"
      },
      {
        WeaponModelType.Rocket,
        "Rocket"
      },
      {
        WeaponModelType.Lantern,
        "Lantern"
      },
      {
        WeaponModelType.Bow,
        "Bow"
      },
      {
        WeaponModelType.Gatlin,
        "Gatlin"
      }
    }.TryGetValue(type, out str))
      return str;
    Debug.LogError((object) $"@美术 [替换武器名字] 该武器类型{type} 暂不支持替换!");
    return "";
  }
}
