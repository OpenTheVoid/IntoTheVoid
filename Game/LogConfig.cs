// Decompiled with JetBrains decompiler
// Type: LogConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.OdinInspector;
using System;

#nullable disable
[Serializable]
public class LogConfig : SerializedScriptableObject
{
  public LOGTYPE _logtype;
  private static LogConfig m_instance;

  public static string Path => "Data/Scriptables/GlobalConfigData/LogConfig";

  public static LogConfig instance
  {
    get
    {
      if ((UnityEngine.Object) LogConfig.m_instance == (UnityEngine.Object) null)
        LogConfig.m_instance = ResourceManager.LoadAssetSync<LogConfig>("Assets/Resources/Data/Scriptables/GlobalConfigData/LogConfig.asset");
      return LogConfig.m_instance;
    }
  }

  public void Reset() => this._logtype = LOGTYPE.Null;
}
