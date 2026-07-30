// Decompiled with JetBrains decompiler
// Type: RelicCanvas
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class RelicCanvas : MonoBehaviour
{
  public RelicUIUnit m_RelicUIUnit;
  [SerializeField]
  private Transform m_RelicParent;
  private Dictionary<int, RelicUIUnit> m_RelicUIDictionary;

  private void Start()
  {
    this.m_RelicUIDictionary = new Dictionary<int, RelicUIUnit>();
    GlobalEvent.AddEvent("UIRelicEvent", new EventHandle(this.UIShowRelic));
  }

  private void UIShowRelic(params object[] objs)
  {
    int num = (int) objs[1];
    BuffUnit data = (BuffUnit) null;
    if (!Singleton<BuffManager>.GetInstance().GetCharacterBuff(num, out data))
      Debug.LogError((object) ("Buff ID 出错,请查看实体配置" + num.ToString()));
    else if (this.m_RelicUIDictionary.ContainsKey(num))
    {
      this.m_RelicUIDictionary[num].relicStack.text = $"{data.buffLayer}";
    }
    else
    {
      RelicUIUnit relicUiUnit = Object.Instantiate<RelicUIUnit>(this.m_RelicUIUnit, this.m_RelicParent);
      relicUiUnit.relicName.text = data.BuffSht.ShowName.ToString();
      relicUiUnit.relicStack.text = $"{data.buffLayer}";
      if (data.BuffSht.Icon > 0)
        relicUiUnit.icon.SetSprite(data.BuffSht.Icon);
      relicUiUnit.relicStack.text = "x" + num.ToString();
      this.m_RelicUIDictionary.Add(num, relicUiUnit);
    }
  }

  private void OnDestroy()
  {
    if (this.m_RelicUIDictionary != null)
    {
      foreach (KeyValuePair<int, RelicUIUnit> relicUi in this.m_RelicUIDictionary)
        relicUi.Value.icon.ReleaseImgSprite();
    }
    GlobalEvent.RemoveEvent("UIRelicEvent", new EventHandle(this.UIShowRelic));
  }
}
