// Decompiled with JetBrains decompiler
// Type: IllegalWordManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
public class IllegalWordManager : Singleton<IllegalWordManager>
{
  public override void Init()
  {
    base.Init();
    string path = "";
    ResourceSheetMananger.GetPath(61279021, ref path);
    string assetName = AssetPathUtility.GetIllegalWordAsset(path);
    switch (Singleton<ChannelManager>.instance.GetAppChannelType())
    {
      case 20:
      case 21:
      case 23:
        assetName = "Assets/ABResources/Data/Json/IllegalWords/IllegalWords_4399.txt";
        break;
    }
    ResourceManager.LoadAsset<TextAsset>(assetName, (CallBack<TextAsset>) (textAsset =>
    {
      this.ReadText(textAsset);
      ResourceManager.UnloadAsset((object) textAsset);
    }));
  }

  private void ReadText(TextAsset text)
  {
    string[] illegalWords = text.text.Split('、', '\n');
    switch (Singleton<ChannelManager>.instance.GetAppChannelType())
    {
      case 20:
      case 21:
      case 23:
        illegalWords = text.text.Split('、', '\n', ',', '，');
        break;
    }
    EliTools.IllegalWordsDetection.Scripts.IllegalWordsDetection.Init(illegalWords);
  }

  public static string Filter(string text) => EliTools.IllegalWordsDetection.Scripts.IllegalWordsDetection.Filter(text);

  public static bool IllegalWordsExistJudgement(string text)
  {
    return EliTools.IllegalWordsDetection.Scripts.IllegalWordsDetection.IsExistIllegalWords(text);
  }
}
