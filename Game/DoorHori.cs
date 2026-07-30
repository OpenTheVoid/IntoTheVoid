// Decompiled with JetBrains decompiler
// Type: DoorHori
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using UnityEngine;

#nullable disable
public class DoorHori : MonoBehaviour
{
  public float translateValue;
  public float easeTime;
  public OTween.EaseType ease;
  public float waitTime;
  private Vector3 StartlocalPos;
  private Vector3 endlocalPos;

  private void Start()
  {
    this.StartlocalPos = this.transform.localPosition;
    this.gameObject.isStatic = false;
  }

  public void OpenDoor()
  {
    OTween.ValueTo(this.gameObject, this.ease, (object) 0.0f, (object) (float) -(double) this.translateValue, this.easeTime, startCallBack: "StartOpen", updateCallBack: "UpdateOpenDoor", endCallBack: "EndOpen");
    this.GetComponent<AudioSource>().Play();
  }

  private void UpdateOpenDoor(float f)
  {
    this.transform.localPosition = this.StartlocalPos + this.transform.TransformDirection(new Vector3(1f, 0.0f, 0.0f)) * f;
  }

  private void UpdateCloseDoor(float f)
  {
    this.transform.localPosition = this.endlocalPos - this.transform.TransformDirection(new Vector3(-f, 0.0f, 0.0f));
  }

  private void EndOpen()
  {
    this.endlocalPos = this.transform.localPosition;
    this.StartCoroutine(this.WaitToClose());
  }

  private IEnumerator WaitToClose()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    DoorHori doorHori = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      OTween.ValueTo(doorHori.gameObject, doorHori.ease, (object) 0.0f, (object) doorHori.translateValue, doorHori.easeTime, startCallBack: "StartClose", updateCallBack: "UpdateCloseDoor", endCallBack: "EndClose");
      doorHori.GetComponent<AudioSource>().Play();
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) new WaitForSeconds(doorHori.waitTime);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }
}
