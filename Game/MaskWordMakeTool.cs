// Decompiled with JetBrains decompiler
// Type: MaskWordMakeTool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
public class MaskWordMakeTool : MonoBehaviour
{
  public string maskDataBaseName = "MaskWordData";
  public string savePath = "/Resources/Data/NameWorld/MaskWordData3.txt";
  private string maskDataBase;

  private void Awake()
  {
    this.maskDataBase = ResourceManager.Load<TextAsset>(this.maskDataBaseName).text;
    this.maskDataBase = this.maskDataBase.Replace(',', '，');
    string[] strArray = this.maskDataBase.Split('，', StringSplitOptions.None);
    string content = "";
    for (int index = 0; index < strArray.Length; ++index)
      content = $"{content}{strArray[index]},\n";
    ResourceIOTool.WriteStringByFile(Application.dataPath + this.savePath, content);
  }
}
