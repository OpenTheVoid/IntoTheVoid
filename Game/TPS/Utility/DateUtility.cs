// Decompiled with JetBrains decompiler
// Type: TPS.Utility.DateUtility
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using XLua;

#nullable disable
namespace TPS.Utility;

[LuaCallCSharp(GenFlag.No)]
public class DateUtility
{
  private static long _severSeconds;
  private static float _totalSeconds;
  private static float _lastSeconds;

  public static void SetServerTime(long severSeconds)
  {
    if (DateUtility._severSeconds != 0L && (double) Time.realtimeSinceStartup - (double) DateUtility._lastSeconds > 31.0)
    {
      DateUtility._lastSeconds = Time.realtimeSinceStartup;
    }
    else
    {
      DateUtility._totalSeconds = DateUtility._lastSeconds = Time.realtimeSinceStartup;
      DateUtility._severSeconds = severSeconds;
    }
  }

  public static long GetServerTime()
  {
    if (DateUtility._severSeconds != 0L)
    {
      float f = Time.realtimeSinceStartup - DateUtility._totalSeconds;
      return DateUtility._severSeconds + (long) Mathf.CeilToInt(f);
    }
    long ticks = DateTime.Now.Subtract(TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1))).Ticks;
    return long.Parse(ticks.ToString().Substring(0, ticks.ToString().Length - 7));
  }

  public static DateTime DateTimeNow()
  {
    return DateUtility.ConvertJavaTime(DateUtility.GetServerTime() * 1000L);
  }

  public static string GetTimeNow() => DateUtility.DateTimeNow().ToString("d");

  public static string DateStringFrom(long longTime, bool canHour)
  {
    return longTime <= 0L ? "现在" : DateUtility.DateStringFromNow(DateUtility.ConvertJavaTime(longTime), canHour);
  }

  public static string DateStringFromNow(DateTime dt, bool userHour = false)
  {
    TimeSpan timeSpan = DateUtility.DateTimeNow() - dt;
    if (timeSpan.TotalDays > 360.0)
      return "一年前";
    if (timeSpan.TotalDays > 30.0)
      return $"{Mathf.Floor((float) timeSpan.TotalDays / 30f)}个月前";
    if (timeSpan.TotalDays > 28.0)
      return "4周前";
    if (timeSpan.TotalDays > 21.0)
      return "3周前";
    if (timeSpan.TotalDays > 14.0)
      return "2周前";
    if (timeSpan.TotalDays > 7.0)
      return "1周前";
    if (timeSpan.TotalDays > 1.0)
      return $"{(int) Math.Floor(timeSpan.TotalDays)}天前";
    if (!userHour)
      return "今天";
    if (timeSpan.TotalHours > 1.0)
      return $"{(int) Math.Floor(timeSpan.TotalHours)}小时前";
    if (timeSpan.TotalMinutes > 1.0)
      return $"{(int) Math.Floor(timeSpan.TotalMinutes)}分钟前";
    return timeSpan.TotalSeconds >= 1.0 ? $"{(int) Math.Floor(timeSpan.TotalSeconds)}秒前" : "1秒前";
  }

  public static DateTime ConvertJavaTime(long longTime)
  {
    return new DateTime(new DateTime(1970, 1, 1, 0, 0, 0).Ticks + longTime * 10000L).AddHours(8.0);
  }

  public static long ConvertDataTimeLong() => DateUtility.GetServerTime();

  public static string GetDataDiffDes(long dateTime1, long dateTime2)
  {
    return DateUtility.DateDes(DateUtility.DateDiffByLong(dateTime1, dateTime2));
  }

  public static TimeDuration DateDiffByLong(long dateTime1, long dateTime2)
  {
    return DateUtility.DateDiff(DateUtility.ConvertJavaTime(dateTime1), DateUtility.ConvertJavaTime(dateTime2));
  }

  public static string DateDes(TimeDuration timeDur)
  {
    if (timeDur.Days > 0)
      return timeDur.Days.ToString() + "天前";
    if (timeDur.Hours > 0)
      return timeDur.Hours.ToString() + "小时前";
    return timeDur.Minutes > 0 ? timeDur.Minutes.ToString() + "分钟前" : timeDur.Seconds.ToString() + "秒前";
  }

  public static TimeDuration DateDiff(DateTime dateTime1, DateTime dateTime2)
  {
    int num1 = 0;
    TimeSpan timeSpan = dateTime1.Subtract(dateTime2).Duration();
    int num2 = num1 + timeSpan.Days * 24 * 60 + timeSpan.Hours * 60 + timeSpan.Minutes;
    return new TimeDuration()
    {
      Days = timeSpan.Days,
      Hours = timeSpan.Hours,
      Minutes = timeSpan.Minutes,
      Seconds = timeSpan.Seconds,
      TotalMinutes = num2,
      TotalSeconds = num2 + timeSpan.Seconds
    };
  }

  public static int DateDuration(DateTime dateTime1, DateTime dateTime2)
  {
    TimeSpan timeSpan = dateTime1.Subtract(dateTime2).Duration();
    return 0 + timeSpan.Days * 24 * 3600 + timeSpan.Hours * 3600 + timeSpan.Minutes * 60 + timeSpan.Seconds;
  }

  public static TimeDuration DateDiff(long dataTime)
  {
    return DateUtility.DateDiff(DateUtility.DateTimeNow(), DateUtility.ConvertJavaTime(dataTime));
  }

  public static int DateDuration(long dataTime)
  {
    return DateUtility.DateDuration(DateUtility.DateTimeNow(), DateUtility.ConvertJavaTime(dataTime));
  }

  public static int DateDuration(DateTime dataTime)
  {
    return DateUtility.DateDuration(DateUtility.DateTimeNow(), dataTime);
  }

  public static bool NowAfterDate(DateTime dataTime)
  {
    return DateTime.Compare(DateUtility.DateTimeNow(), dataTime) >= 0;
  }

  public static bool NowBeforeDate(DateTime dataTime)
  {
    return DateTime.Compare(dataTime, DateUtility.DateTimeNow()) >= 0;
  }

  public static bool NowAfterDate(long dataTime)
  {
    return DateTime.Compare(DateUtility.DateTimeNow(), DateUtility.ConvertJavaTime(dataTime)) >= 0;
  }

  public static bool NowBeforeDate(long dataTime)
  {
    return DateTime.Compare(DateUtility.ConvertJavaTime(dataTime), DateUtility.DateTimeNow()) >= 0;
  }

  public static long GetTimeMillis(DateTime dt)
  {
    return (dt.Ticks - new DateTime(1970, 1, 1, 0, 0, 0, 0).Ticks) / 10000L;
  }

  public static TimeDuration GetMonthOffsetWithNow()
  {
    DateTime dateTime1 = DateUtility.DateTimeNow();
    int year1 = dateTime1.Year;
    dateTime1 = DateUtility.DateTimeNow();
    int month1 = dateTime1.Month;
    int num = DateTime.DaysInMonth(year1, month1);
    DateTime dateTime2 = default;
    ref DateTime local = ref dateTime2;
    DateTime dateTime3 = DateUtility.DateTimeNow();
    int year2 = dateTime3.Year;
    dateTime3 = DateUtility.DateTimeNow();
    int month2 = dateTime3.Month;
    int day = num;
    local = new DateTime(year2, month2, day);
    return DateUtility.DateDiff(DateUtility.DateTimeNow(), dateTime2);
  }

  public static int GetHour(float time) => (int) time / 3600;

  public static int GetMinute(float time) => (int) ((double) time % 3600.0 / 60.0);

  public static int GetSecond(float time) => (int) ((double) time % 3600.0 % 60.0);
}
