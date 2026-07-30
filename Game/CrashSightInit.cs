// Decompiled with JetBrains decompiler
// Type: CrashSightInit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class CrashSightInit : MonoBehaviour
{
  private const string CS_USERID = "995bee3ae2";
  private const string CS_APPID = "0e7f1ad7-2b60-4e1b-a051-c08ed9c289bb";

  private void Awake()
  {
    CrashSightAgent.ConfigDebugMode(false);
    CrashSightAgent.InitContext("TestUserId", APPCofing.instance.branchMark + ".0", "0e7f1ad7-2b60-4e1b-a051-c08ed9c289bb");
  }
}
