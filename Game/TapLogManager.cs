// Decompiled with JetBrains decompiler
// Type: TapLogManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.IO;
using System.Text;
using UnityEngine;

#nullable disable
public class TapLogManager
{
  public bool enable;
  private string m_fullSaveFile = string.Empty;
  private StringBuilder m_logBuilder;
  private static object s_locker = new object();
  private static TapLogManager s_instance;

  public static TapLogManager instance
  {
    get
    {
      if (TapLogManager.s_instance == null)
      {
        lock (TapLogManager.s_locker)
        {
          if (TapLogManager.s_instance == null)
            TapLogManager.s_instance = new TapLogManager();
        }
      }
      return TapLogManager.s_instance;
    }
  }

  public void InitTapLogger()
  {
    this.InitLogger($"{Application.dataPath}/{"taptap_outputlog.txt"}");
  }

  private void InitLogger(string fullSaveFile)
  {
    this.m_fullSaveFile = fullSaveFile;
    string directoryName = new FileInfo(this.m_fullSaveFile).DirectoryName;
    if (!Directory.Exists(directoryName))
      Directory.CreateDirectory(directoryName);
    try
    {
      File.WriteAllText(this.m_fullSaveFile, string.Empty, Encoding.UTF8);
    }
    catch (Exception ex)
    {
      Debug.Log((object) $"error can not open.{ex.StackTrace.ToString()}{ex.Message}");
    }
  }

  private TapLogManager()
  {
    this.m_logBuilder = new StringBuilder();
    this.m_logBuilder.Clear();
    this.enable = true;
  }

  public void Write(Exception e)
  {
    lock (TapLogManager.s_locker)
    {
      this.m_logBuilder.Append((object) e.GetType());
      this.m_logBuilder.Append("\n");
      this.m_logBuilder.Append(e.Message);
      this.m_logBuilder.Append("\n");
      this.m_logBuilder.Append(e.StackTrace);
      this.Flush();
    }
  }

  public void Write(string msg)
  {
    lock (TapLogManager.s_locker)
    {
      this.m_logBuilder.Append(msg);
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
}
