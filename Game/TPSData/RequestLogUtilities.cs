// Decompiled with JetBrains decompiler
// Type: TPSData.RequestLogUtilities
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Protos;
using System.Collections.Generic;

#nullable disable
namespace TPSData;

public static class RequestLogUtilities
{
  public static Generic10ArgsLog Send_界面使用统计_64500001(
    Dictionary<string, string> string_界面ID1__string_界面开启次数,
    Dictionary<string, string> string_界面ID2__string_界面开启次数,
    Dictionary<string, string> string_界面ID3__string_界面开启次数,
    Dictionary<string, string> string_界面ID4__string_界面开启次数,
    Dictionary<string, string> string_界面ID5__string_界面开启次数,
    Dictionary<string, string> string_界面ID6__string_界面开启次数,
    Dictionary<int, int> int_道具ID__int_被追踪次数)
  {
    return new Generic10ArgsLog()
    {
      DataType = 64500001,
      Arg1 = string_界面ID1__string_界面开启次数.ToSaveString(),
      Arg2 = string_界面ID2__string_界面开启次数.ToSaveString(),
      Arg3 = string_界面ID3__string_界面开启次数.ToSaveString(),
      Arg4 = string_界面ID4__string_界面开启次数.ToSaveString(),
      Arg5 = string_界面ID5__string_界面开启次数.ToSaveString(),
      Arg6 = string_界面ID6__string_界面开启次数.ToSaveString(),
      Arg7 = int_道具ID__int_被追踪次数.ToSaveString()
    };
  }

  public static Generic10ArgsLog Send_过关统计_64500002(
    int int_关卡ID,
    bool bool_是否通关,
    int int_通关耗时,
    Dictionary<int, int> int_角色ID__int_角色死亡次数)
  {
    return new Generic10ArgsLog()
    {
      DataType = 64500002,
      Arg1 = int_关卡ID.ToString(),
      Arg2 = bool_是否通关.ToString(),
      Arg3 = int_通关耗时.ToString(),
      Arg4 = int_角色ID__int_角色死亡次数.ToSaveString()
    };
  }

  public static Generic10ArgsLog Send_过关配置统计_64500003(
    int int_关卡ID,
    int int_角色1ID,
    int int_角色2ID,
    Dictionary<int, int> int_武器ID__int_等级,
    Dictionary<int, int> int_抑制器ID__int_等级,
    Dictionary<int, int> int_随从ID__int_等级,
    Dictionary<int, int> int_机甲ID__int_等级)
  {
    return new Generic10ArgsLog()
    {
      DataType = 64500003,
      Arg1 = int_关卡ID.ToString(),
      Arg2 = int_角色1ID.ToString(),
      Arg3 = int_角色2ID.ToString(),
      Arg4 = int_武器ID__int_等级.ToSaveString(),
      Arg5 = int_抑制器ID__int_等级.ToSaveString(),
      Arg6 = int_随从ID__int_等级.ToSaveString(),
      Arg7 = int_机甲ID__int_等级.ToSaveString()
    };
  }

  public static Generic10ArgsLog Send_行为统计_64500004(
    int int_关卡ID,
    Dictionary<int, string> int_武器ID__string_武器造成的伤害,
    Dictionary<int, string> int_战甲ID__string_技能造成的伤害,
    Dictionary<int, int> int_战甲ID__int_技能使用次数,
    string string_随从造成的伤害,
    string string_机甲造成的伤害,
    int int_切换成机甲的次数,
    Dictionary<int, string> int_角色受到的伤害来源ID__string_伤害值,
    Dictionary<int, int> int_风格技ID__int_风格技使用次数,
    int int_Dash使用次数)
  {
    return new Generic10ArgsLog()
    {
      DataType = 64500004,
      Arg1 = int_关卡ID.ToString(),
      Arg2 = int_武器ID__string_武器造成的伤害.ToSaveString(),
      Arg3 = int_战甲ID__string_技能造成的伤害.ToSaveString(),
      Arg4 = int_战甲ID__int_技能使用次数.ToSaveString(),
      Arg5 = string_随从造成的伤害.ToString(),
      Arg6 = string_机甲造成的伤害.ToString(),
      Arg7 = int_切换成机甲的次数.ToString(),
      Arg8 = int_角色受到的伤害来源ID__string_伤害值.ToSaveString(),
      Arg9 = int_风格技ID__int_风格技使用次数.ToSaveString(),
      Arg10 = int_Dash使用次数.ToString()
    };
  }

  public static Generic10ArgsLog Send_剧情_64500005(int int_FungusID, int int_点击跳过的次数, int int_停留时长)
  {
    return new Generic10ArgsLog()
    {
      DataType = 64500005,
      Arg1 = int_FungusID.ToString(),
      Arg2 = int_点击跳过的次数.ToString(),
      Arg3 = int_停留时长.ToString()
    };
  }

  public static Generic10ArgsLog Send_过场动画_64500006(int int_resID, int int_点击跳过的次数, int int_停留时长)
  {
    return new Generic10ArgsLog()
    {
      DataType = 64500006,
      Arg1 = int_resID.ToString(),
      Arg2 = int_点击跳过的次数.ToString(),
      Arg3 = int_停留时长.ToString()
    };
  }

  public static Generic10ArgsLog Send_关卡统计_无尽关_64500011(int int_关卡ID, bool bool_是否通关, int int_通关耗时)
  {
    return new Generic10ArgsLog()
    {
      DataType = 64500011,
      Arg1 = int_关卡ID.ToString(),
      Arg2 = bool_是否通关.ToString(),
      Arg3 = int_通关耗时.ToString()
    };
  }

  public static Generic10ArgsLog Send_关卡统计_肉鸽关_64500012(
    int int_关卡ID,
    bool bool_是否通关,
    int int_通关耗时,
    int int_轮次)
  {
    return new Generic10ArgsLog()
    {
      DataType = 64500012,
      Arg1 = int_关卡ID.ToString(),
      Arg2 = bool_是否通关.ToString(),
      Arg3 = int_通关耗时.ToString(),
      Arg4 = int_轮次.ToString()
    };
  }

  public static Generic10ArgsLog Send_行为统计_累计弱点击破_64500014(int int_关卡ID, int int_击破弱点的次数)
  {
    return new Generic10ArgsLog()
    {
      DataType = 64500014,
      Arg1 = int_关卡ID.ToString(),
      Arg2 = int_击破弱点的次数.ToString()
    };
  }

  public static Generic10ArgsLog Send_行为统计_命中率_64500015(
    int int_关卡ID,
    int int_武器开火次数,
    int int_武器击中怪物的数量)
  {
    return new Generic10ArgsLog()
    {
      DataType = 64500015,
      Arg1 = int_关卡ID.ToString(),
      Arg2 = int_武器开火次数.ToString(),
      Arg3 = int_武器击中怪物的数量.ToString()
    };
  }

  public static Generic10ArgsLog Send_行为统计_破解谜题_64500016(
    int int_关卡ID,
    int int_破解谜题的次数,
    int int_破解时间)
  {
    return new Generic10ArgsLog()
    {
      DataType = 64500016,
      Arg1 = int_关卡ID.ToString(),
      Arg2 = int_破解谜题的次数.ToString(),
      Arg3 = int_破解时间.ToString()
    };
  }

  public static Generic10ArgsLog Send_行为统计_收集宝箱的个数_64500018(int int_关卡ID, int int_开箱次数)
  {
    return new Generic10ArgsLog()
    {
      DataType = 64500018,
      Arg1 = int_关卡ID.ToString(),
      Arg2 = int_开箱次数.ToString()
    };
  }

  public static class Cat
  {
    public const string cat_界面使用统计_64500001 = "界面使用统计";
    public const string cat_过关统计_64500002 = "过关统计";
    public const string cat_过关配置统计_64500003 = "过关配置统计";
    public const string cat_行为统计_64500004 = "行为统计";
    public const string cat_剧情_64500005 = "剧情";
    public const string cat_过场动画_64500006 = "过场动画";
    public const string cat_关卡统计_无尽关_64500011 = "关卡统计_无尽关";
    public const string cat_关卡统计_肉鸽关_64500012 = "关卡统计_肉鸽关";
    public const string cat_行为统计_累计弱点击破_64500014 = "行为统计_累计弱点击破";
    public const string cat_行为统计_命中率_64500015 = "行为统计_命中率";
    public const string cat_行为统计_破解谜题_64500016 = "行为统计_破解谜题";
    public const string cat_行为统计_收集宝箱的个数_64500018 = "行为统计_收集宝箱的个数";
  }
}
