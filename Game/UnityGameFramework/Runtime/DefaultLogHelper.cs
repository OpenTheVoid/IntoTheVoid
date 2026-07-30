// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.DefaultLogHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

public class DefaultLogHelper : GameFrameworkLog.ILogHelper
{
  public void Log(GameFrameworkLogLevel level, object message)
  {
    switch ((int) level)
    {
      case 0:
        Debug.Log((object) GameFramework.Utility.Text.Format<object>("<color=#888888>{0}</color>", message));
        break;
      case 1:
        Debug.Log((object) message.ToString());
        break;
      case 2:
        Debug.LogWarning((object) message.ToString());
        break;
      case 3:
        Debug.LogError((object) message.ToString());
        break;
      default:
        throw new GameFrameworkException(message.ToString());
    }
  }
}
