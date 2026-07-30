// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.AudioConstants
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Text;
using TPSData;

#nullable disable
namespace TPS.RunTime;

public static class AudioConstants
{
  private static readonly Dictionary<string, AudioConstants.PlaceholderFlags> PlaceholderToFlag = new Dictionary<string, AudioConstants.PlaceholderFlags>()
  {
    {
      "@{CharacterID}",
      AudioConstants.PlaceholderFlags.CharacterID
    },
    {
      "@{EnemyID}",
      AudioConstants.PlaceholderFlags.EnemyID
    },
    {
      "@{AlliedID}",
      AudioConstants.PlaceholderFlags.AlliedID
    },
    {
      "@{InteractionID}",
      AudioConstants.PlaceholderFlags.InteractionID
    },
    {
      "@{FrameIndex}",
      AudioConstants.PlaceholderFlags.FrameIndex
    },
    {
      "@{WeaponIndex}",
      AudioConstants.PlaceholderFlags.WeaponIndex
    },
    {
      "@{WeaponType}",
      AudioConstants.PlaceholderFlags.WeaponType
    },
    {
      "@{EnemySkillIndex}",
      AudioConstants.PlaceholderFlags.EnemySkillIndex
    },
    {
      "@{RoomID}",
      AudioConstants.PlaceholderFlags.RoomID
    },
    {
      "{CharacterID}",
      AudioConstants.PlaceholderFlags.CharacterID
    },
    {
      "{CharacterEName}",
      AudioConstants.PlaceholderFlags.CharacterEName
    },
    {
      "{index}",
      AudioConstants.PlaceholderFlags.Index
    },
    {
      "{KnotName}",
      AudioConstants.PlaceholderFlags.KnotName
    },
    {
      "@{Magazineindex}",
      AudioConstants.PlaceholderFlags.MagazineIndex
    },
    {
      "@{SurfaceType}",
      AudioConstants.PlaceholderFlags.SurfaceType
    },
    {
      "@{MaterialType}",
      AudioConstants.PlaceholderFlags.MaterialType
    }
  };
  private static readonly Dictionary<AudioConstants.PlaceholderFlags, Func<AudioContext, string>> FlagResolvers = new Dictionary<AudioConstants.PlaceholderFlags, Func<AudioContext, string>>()
  {
    {
      AudioConstants.PlaceholderFlags.CharacterID,
      (Func<AudioContext, string>) (ctx => ctx.ObjectID.ToString())
    },
    {
      AudioConstants.PlaceholderFlags.EnemyID,
      (Func<AudioContext, string>) (ctx => ctx.ObjectID.ToString())
    },
    {
      AudioConstants.PlaceholderFlags.AlliedID,
      (Func<AudioContext, string>) (ctx => ctx.ObjectID.ToString())
    },
    {
      AudioConstants.PlaceholderFlags.InteractionID,
      (Func<AudioContext, string>) (ctx => ctx.ObjectID.ToString())
    },
    {
      AudioConstants.PlaceholderFlags.FrameIndex,
      (Func<AudioContext, string>) (ctx => ctx.GetFrameIndex())
    },
    {
      AudioConstants.PlaceholderFlags.WeaponIndex,
      (Func<AudioContext, string>) (ctx => ctx.GetWeaponIndex())
    },
    {
      AudioConstants.PlaceholderFlags.WeaponType,
      (Func<AudioContext, string>) (ctx => ctx.GetWeaponType())
    },
    {
      AudioConstants.PlaceholderFlags.EnemySkillIndex,
      (Func<AudioContext, string>) (ctx => ctx.GetEnemySkillIndex())
    },
    {
      AudioConstants.PlaceholderFlags.RoomID,
      (Func<AudioContext, string>) (ctx => ctx.GetRoomID())
    },
    {
      AudioConstants.PlaceholderFlags.CharacterEName,
      (Func<AudioContext, string>) (ctx => ctx.CharacterName ?? "")
    },
    {
      AudioConstants.PlaceholderFlags.Index,
      (Func<AudioContext, string>) (ctx => ctx.Index >= 10 ? ctx.Index.ToString() : $"0{ctx.Index}")
    },
    {
      AudioConstants.PlaceholderFlags.KnotName,
      (Func<AudioContext, string>) (ctx => ctx.KnotName ?? "")
    },
    {
      AudioConstants.PlaceholderFlags.MagazineIndex,
      (Func<AudioContext, string>) (ctx => ctx.MagazineIndex.ToString())
    },
    {
      AudioConstants.PlaceholderFlags.SurfaceType,
      (Func<AudioContext, string>) (ctx =>
      {
        ref SurfaceType? local = ref ctx.SurfaceType;
        return (local.HasValue ? ((local ?? default)).ToString() : (string) null) ?? "";
      })
    },
    {
      AudioConstants.PlaceholderFlags.MaterialType,
      (Func<AudioContext, string>) (ctx =>
      {
        ref MaterialType? local = ref ctx.MaterialType;
        return (local.HasValue ? ((local ?? default)).ToString() : (string) null) ?? "";
      })
    }
  };
  public static readonly string[] SkillIndexSuffixes = new string[26]
  {
    "_A",
    "_B",
    "_C",
    "_D",
    "_E",
    "_F",
    "_G",
    "_H",
    "_I",
    "_J",
    "_K",
    "_L",
    "_M",
    "_N",
    "_O",
    "_P",
    "_Q",
    "_R",
    "_S",
    "_T",
    "_U",
    "_V",
    "_W",
    "_X",
    "_Y",
    "_Z"
  };
  public static readonly Dictionary<string, Func<AudioContext, string>> PlaceholderResolvers = new Dictionary<string, Func<AudioContext, string>>()
  {
    {
      "@{CharacterID}",
      (Func<AudioContext, string>) (ctx => ctx.ObjectID.ToString())
    },
    {
      "@{EnemyID}",
      (Func<AudioContext, string>) (ctx => ctx.ObjectID.ToString())
    },
    {
      "@{AlliedID}",
      (Func<AudioContext, string>) (ctx => ctx.ObjectID.ToString())
    },
    {
      "@{InteractionID}",
      (Func<AudioContext, string>) (ctx => ctx.ObjectID.ToString())
    },
    {
      "@{FrameIndex}",
      (Func<AudioContext, string>) (ctx => ctx.GetFrameIndex())
    },
    {
      "@{WeaponIndex}",
      (Func<AudioContext, string>) (ctx => ctx.GetWeaponIndex())
    },
    {
      "@{WeaponType}",
      (Func<AudioContext, string>) (ctx => ctx.GetWeaponType())
    },
    {
      "@{EnemySkillIndex}",
      (Func<AudioContext, string>) (ctx => ctx.GetEnemySkillIndex())
    },
    {
      "@{RoomID}",
      (Func<AudioContext, string>) (ctx => ctx.GetRoomID())
    },
    {
      "{CharacterID}",
      (Func<AudioContext, string>) (ctx => ctx.ObjectID.ToString())
    },
    {
      "{CharacterEName}",
      (Func<AudioContext, string>) (ctx => ctx.CharacterName ?? "")
    },
    {
      "{index}",
      (Func<AudioContext, string>) (ctx => ctx.Index >= 10 ? ctx.Index.ToString() : $"0{ctx.Index}")
    },
    {
      "{KnotName}",
      (Func<AudioContext, string>) (ctx => ctx.KnotName ?? "")
    },
    {
      "@{Magazineindex}",
      (Func<AudioContext, string>) (ctx => ctx.MagazineIndex.ToString())
    },
    {
      "@{SurfaceType}",
      (Func<AudioContext, string>) (ctx =>
      {
        ref SurfaceType? local = ref ctx.SurfaceType;
        return (local.HasValue ? (local ?? default).ToString() : (string) null) ?? "";
      })
    },
    {
      "@{MaterialType}",
      (Func<AudioContext, string>) (ctx =>
      {
        ref MaterialType? local = ref ctx.MaterialType;
        return (local.HasValue ? (local ?? default).ToString() : (string) null) ?? "";
      })
    }
  };

  public static AudioConstants.PlaceholderFlags AnalyzeTemplate(string template)
  {
    if (string.IsNullOrEmpty(template))
      return AudioConstants.PlaceholderFlags.None;
    AudioConstants.PlaceholderFlags placeholderFlags = AudioConstants.PlaceholderFlags.None;
    foreach (KeyValuePair<string, AudioConstants.PlaceholderFlags> keyValuePair in AudioConstants.PlaceholderToFlag)
    {
      if (template.Contains(keyValuePair.Key))
        placeholderFlags |= keyValuePair.Value;
    }
    return placeholderFlags;
  }

  public static string ProcessWithFlags(
    string template,
    AudioConstants.PlaceholderFlags flags,
    AudioContext context)
  {
    if (flags == AudioConstants.PlaceholderFlags.None)
      return template;
    StringBuilder sb = StringBuilderCache.Acquire(template.Length * 2);
    sb.Append(template);
    foreach (KeyValuePair<string, AudioConstants.PlaceholderFlags> keyValuePair in AudioConstants.PlaceholderToFlag)
    {
      if ((flags & keyValuePair.Value) != AudioConstants.PlaceholderFlags.None)
      {
        try
        {
          string newValue = AudioConstants.FlagResolvers[keyValuePair.Value](context);
          sb.Replace(keyValuePair.Key, newValue);
        }
        catch (Exception ex)
        {
          AudioDebugLogger.LogError("PlaceholderProcessing", $"处理占位符 '{keyValuePair.Key}' 时出错", ex);
        }
      }
    }
    return StringBuilderCache.GetStringAndRelease(sb);
  }

  [Flags]
  public enum PlaceholderFlags : uint
  {
    None = 0,
    CharacterID = 1,
    EnemyID = 2,
    AlliedID = 4,
    InteractionID = 8,
    FrameIndex = 16, // 0x00000010
    WeaponIndex = 32, // 0x00000020
    WeaponType = 64, // 0x00000040
    EnemySkillIndex = 128, // 0x00000080
    RoomID = 256, // 0x00000100
    CharacterEName = 512, // 0x00000200
    Index = 1024, // 0x00000400
    KnotName = 2048, // 0x00000800
    MagazineIndex = 4096, // 0x00001000
    SurfaceType = 8192, // 0x00002000
    MaterialType = 16384, // 0x00004000
  }
}
