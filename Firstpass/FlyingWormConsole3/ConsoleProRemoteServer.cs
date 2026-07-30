// Decompiled with JetBrains decompiler
// Type: FlyingWormConsole3.ConsoleProRemoteServer
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace FlyingWormConsole3;

public class ConsoleProRemoteServer : MonoBehaviour
{
  public bool useNATPunch;
  public int port = 51000;

  public void Awake()
  {
    Debug.Log((object) "Console Pro Remote Server is disabled in release mode, please use a Development build or define DEBUG to use it");
  }
}
