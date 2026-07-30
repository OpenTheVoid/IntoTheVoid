// Decompiled with JetBrains decompiler
// Type: PCLogManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using UnityEngine;

#nullable disable
public class PCLogManager
{
  public bool enable;
  private bool m_needUpload;
  private string m_fullSaveFile = string.Empty;
  private StringBuilder m_logBuilder;
  private static object s_locker = new object();
  private static PCLogManager s_instance;
  private const long MaxFileSize = 0;
  private const long MaxFileSize_1 = 5242880 /*0x500000*/;

  public void InitLogger() => this.InitLogger($"{Application.dataPath}/{"outputlog.txt"}");

  private void InitLogger(string fullSaveFile)
  {
    this.m_fullSaveFile = fullSaveFile;
    string directoryName = new FileInfo(this.m_fullSaveFile).DirectoryName;
    UnityEngine.Debug.LogError((object) $"---- path = {directoryName}");
    if (!Directory.Exists(directoryName))
      Directory.CreateDirectory(directoryName);
    try
    {
      File.WriteAllText(this.m_fullSaveFile, string.Empty, Encoding.UTF8);
      UnityEngine.Debug.Log((object) ("Logger Start : " + directoryName));
    }
    catch (Exception ex)
    {
      UnityEngine.Debug.Log((object) $"error can not open.{ex.StackTrace.ToString()}{ex.Message}");
    }
  }

  public static void ReportBuglyException(
    int type,
    string name,
    string reason,
    string stackTrace,
    bool quitProgram)
  {
    PCLogManager.instance.Report(type, name, reason, stackTrace);
  }

  private void Report(int type, string name, string reason, string stackTrace)
  {
    lock (PCLogManager.s_locker)
    {
      this.m_logBuilder.Append($"{DateTime.Now.ToString("MM-dd HH:mm:ss")} curframe:{Time.frameCount} {name}, {reason}\n");
      this.m_logBuilder.Append(stackTrace);
      this.m_logBuilder.Append("\n");
      this.Flush();
    }
  }

  private void Flush()
  {
    if (this.m_logBuilder.Length <= 0 || !this.enable)
      return;
    using (StreamWriter streamWriter = File.AppendText(this.m_fullSaveFile))
      streamWriter.WriteLine(this.m_logBuilder.ToString());
    this.m_logBuilder.Clear();
  }

  public void CopyOutPutLog()
  {
    try
    {
      if (!File.Exists(this.m_fullSaveFile))
        return;
      string contents = File.ReadAllText(this.m_fullSaveFile);
      if (contents.Length <= 0)
        return;
      string str = this.m_fullSaveFile.Replace("/outputlog.txt", "/outputlog_1.txt");
      if (File.Exists(str) && new FileInfo(str).Length > 5242880L /*0x500000*/)
        File.WriteAllText(str, string.Empty, Encoding.UTF8);
      File.AppendAllText(str, contents);
    }
    catch (Exception ex)
    {
      UnityEngine.Debug.LogError((object) ex);
    }
  }

  public static PCLogManager instance
  {
    get
    {
      if (PCLogManager.s_instance == null)
      {
        lock (PCLogManager.s_locker)
        {
          if (PCLogManager.s_instance == null)
            PCLogManager.s_instance = new PCLogManager();
        }
      }
      return PCLogManager.s_instance;
    }
  }

  private PCLogManager()
  {
    this.m_logBuilder = new StringBuilder();
    this.m_logBuilder.Clear();
    this.enable = true;
  }

  private void _OnLogCallbackHandler(string condition, string stackTrace, LogType type)
  {
  }

  private string GetStackTrace()
  {
    StackTrace stackTrace1 = new StackTrace(true);
    string stackTrace2 = "";
    for (int index = 0; index < stackTrace1.FrameCount; ++index)
    {
      StackFrame frame = stackTrace1.GetFrame(index);
      stackTrace2 = $"{stackTrace2 + frame.GetMethod()?.ToString() + frame.GetFileName()}:{frame.GetFileLineNumber().ToString()}" + "\n";
    }
    return stackTrace2;
  }
}
