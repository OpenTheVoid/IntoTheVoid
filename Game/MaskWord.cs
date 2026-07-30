// Decompiled with JetBrains decompiler
// Type: MaskWord
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class MaskWord : MonoBehaviour
{
  public char splitChar = ',';
  public string textName = "";
  private string[] SentiWords;
  private InputField inputField;
  private CallBack<bool> callBack;

  public void Init(CallBack<bool> l_callBack)
  {
    this.callBack = (CallBack<bool>) null;
    this.callBack += l_callBack;
  }

  private void Start()
  {
    this.transform.GetComponent<InputField>().onValueChanged.AddListener(new UnityAction<string>(this.OnValueChanged));
    if (string.IsNullOrEmpty(this.textName))
    {
      Debug.LogError((object) ("MaskWord textName error = " + this.textName));
    }
    else
    {
      this.SentiWords = ResourceManager.LoadText(this.textName).Split(this.splitChar, StringSplitOptions.None);
      for (int index = 0; index < this.SentiWords.Length; ++index)
      {
        if (this.SentiWords[index].Contains("\n"))
        {
          this.SentiWords[index] = this.SentiWords[index].Replace("\r", "");
          this.SentiWords[index] = this.SentiWords[index].Replace("\n", "");
        }
      }
      this.inputField = this.transform.GetComponent<InputField>();
    }
  }

  private void OnValueChanged(string t)
  {
    bool t1 = false;
    if (this.SentiWords == null || string.IsNullOrEmpty(t))
      return;
    foreach (string sentiWord in this.SentiWords)
    {
      if (t.Contains(sentiWord) && !sentiWord.Equals(""))
      {
        t1 = true;
        Debug.Log((object) $"包含敏感词汇:{sentiWord},需要进行替换");
        break;
      }
    }
    if (!t1)
      return;
    this.inputField.text = (string) null;
    if (this.callBack == null)
      return;
    this.callBack(t1);
  }

  private void Update()
  {
  }
}
