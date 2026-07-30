// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Component.ControlFromSlotMachineTimeStamp
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;

#nullable disable
namespace CODEROR.Scripts.Battle.Component;

public class ControlFromSlotMachineTimeStamp : ControlFrom<string>
{
  private DateTime endDateTime;
  private int oldD;
  private int oldH;
  private int oldM;
  private int oldS;

  public override void SafeSetReferenceID(int uid)
  {
  }

  public override ControlFrom<string> Copy()
  {
    return (ControlFrom<string>) ReferencePool.Acquire<ControlFromSlotMachineTimeStamp>();
  }

  public override void Clear()
  {
  }

  public override void Init()
  {
    long refreshTimeStamp = GameEntry.Lua.GetSlotMachineRefreshTimeStamp();
    this.endDateTime = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1)).AddSeconds((double) refreshTimeStamp);
    this.oldD = 0;
    this.oldH = 0;
    this.oldM = 0;
    this.oldS = 0;
  }

  public override bool TryGetValue(out string returnString)
  {
    int totalSeconds = (int) (this.endDateTime - DateTime.Now).TotalSeconds;
    TimeSpan timeSpan = new TimeSpan(0, 0, totalSeconds);
    string str = totalSeconds > 604800 ? "#d3d3d3" : "#FF2323";
    returnString = "";
    if ((int) timeSpan.TotalDays > 0)
    {
      if (this.oldD != (int) timeSpan.TotalDays)
      {
        returnString = $"<color={str}>{(int) timeSpan.TotalDays}</color>天";
        this.oldD = (int) timeSpan.TotalDays;
        return true;
      }
    }
    else if ((int) timeSpan.TotalHours > 0)
    {
      if (this.oldH != (int) timeSpan.TotalHours)
      {
        returnString = $"<color={str}>{(int) timeSpan.TotalHours}</color>小时";
        this.oldH = (int) timeSpan.TotalHours;
        return true;
      }
    }
    else if ((int) timeSpan.TotalMinutes > 0)
    {
      if (this.oldM != (int) timeSpan.TotalMinutes)
      {
        returnString = $"<color={str}>{(int) timeSpan.TotalMinutes}</color>分";
        this.oldM = (int) timeSpan.TotalMinutes;
        return true;
      }
    }
    else if ((int) timeSpan.TotalSeconds > 0)
    {
      if (this.oldS != (int) timeSpan.TotalSeconds)
      {
        returnString = $"<color={str}>{(int) timeSpan.TotalSeconds}</color>秒";
        this.oldS = (int) timeSpan.TotalSeconds;
        return true;
      }
    }
    else if (this.oldS != 0)
    {
      returnString = $"<color={str}>{0}</color>秒";
      this.oldS = 0;
      return true;
    }
    return false;
  }
}
