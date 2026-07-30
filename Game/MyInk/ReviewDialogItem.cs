// Decompiled with JetBrains decompiler
// Type: MyInk.ReviewDialogItem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TMPro;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
namespace MyInk;

public class ReviewDialogItem : MonoBehaviour
{
  private TextMeshProUGUI StoryText;
  private TextMeshProUGUI SpeakerFrameText;

  public void Awake()
  {
    this.StoryText = this.transform.Find("StoryText").GetComponent<TextMeshProUGUI>();
    this.SpeakerFrameText = this.transform.Find("SpeakerFrame/Text").GetComponent<TextMeshProUGUI>();
  }

  public void Init(string id, string content)
  {
    if (id == "Aside")
    {
      this.StoryText.text = content;
      this.SpeakerFrameText.transform.parent.gameObject.CustomActive(false);
    }
    else
    {
      string s;
      if (!MonoSingleton<DialogueManager>.Instance.GetVariableState(id, out s))
        return;
      NpcSht npcSht = Singleton<ExcelDataLoader>.instance.Get<NpcSht>(int.Parse(s));
      this.StoryText.text = content;
      this.SpeakerFrameText.text = npcSht.ShowName;
      this.SpeakerFrameText.transform.parent.gameObject.CustomActive(true);
    }
  }
}
