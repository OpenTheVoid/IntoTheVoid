// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SetingRecord
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime;

public class SetingRecord
{
  private bool isInitial;

  public float mouse_x { private set; get; }

  public float mouse_y { private set; get; }

  public bool isOpenCamPost { private set; get; }

  public bool isOpenCamShake { private set; get; }

  public FireType fireType { private set; get; }

  public void InitialSetingRecord()
  {
    if (this.isInitial)
      return;
    this.isInitial = true;
    this.mouse_x = RecordManager.GetFloatRecord("GameSettingData", "MouseX", -1f);
    if ((double) this.mouse_x < 0.0)
    {
      RecordManager.SaveRecord("GameSettingData", "MouseX", 0.5f);
      this.mouse_x = 0.5f;
    }
    this.mouse_y = RecordManager.GetFloatRecord("GameSettingData", "MouseY", -1f);
    if ((double) this.mouse_y < 0.0)
    {
      RecordManager.SaveRecord("GameSettingData", "MouseY", 0.5f);
      this.mouse_y = 0.5f;
    }
    int intRecord = RecordManager.GetIntRecord("GameSettingData", "FireType", -1);
    if (intRecord <= 0 || intRecord > 6)
    {
      RecordManager.SaveRecord("GameSettingData", "FireType", 5);
      this.fireType = FireType.Fire6;
    }
    else
      this.fireType = (FireType) intRecord;
    this.isOpenCamPost = RecordManager.GetBoolRecord("GameSettingData", "CamPost", true);
    RecordManager.SaveRecord("GameSettingData", "CamPost", this.isOpenCamPost);
    this.isOpenCamShake = RecordManager.GetBoolRecord("GameSettingData", "CamShake", true);
    RecordManager.SaveRecord("GameSettingData", "CamShake", this.isOpenCamShake);
    GlobalConfig.instance.bCameraShaker = this.isOpenCamShake;
  }

  public void RecordMouse(bool is_x, float mouse)
  {
    RecordManager.SaveRecord("GameSettingData", is_x ? "MouseX" : "MouseY", mouse);
    if (is_x && (int) ((double) mouse * 1000.0) != (int) ((double) this.mouse_x * 1000.0))
    {
      this.mouse_x = mouse;
    }
    else
    {
      if ((int) ((double) mouse * 1000.0) == (int) ((double) this.mouse_y * 1000.0))
        return;
      this.mouse_y = mouse;
    }
  }

  public void RecordMouseX(float mouse)
  {
    RecordManager.SaveRecord("GameSettingData", "MouseX", mouse);
    if ((int) ((double) mouse * 1000.0) == (int) ((double) this.mouse_x * 1000.0))
      return;
    this.mouse_x = mouse;
  }

  public void RecordMouseY(float mouse)
  {
    RecordManager.SaveRecord("GameSettingData", "MouseY", mouse);
    if ((int) ((double) mouse * 1000.0) == (int) ((double) this.mouse_y * 1000.0))
      return;
    this.mouse_y = mouse;
  }

  public void RecordCamPost(bool isOpen)
  {
    if (this.isOpenCamPost == isOpen)
      return;
    RecordManager.SaveRecord("GameSettingData", "CamPost", isOpen);
    this.isOpenCamPost = isOpen;
  }

  public void RecordCamShake(bool isShake)
  {
    if (this.isOpenCamShake == isShake)
      return;
    RecordManager.SaveRecord("GameSettingData", "CamShake", isShake);
    this.isOpenCamShake = isShake;
  }

  public void RecordFireType(FireType fire)
  {
    if (fire == this.fireType || this.fireType >= FireType.Count)
      return;
    RecordManager.SaveRecord("GameSettingData", "FireType", (int) fire);
    this.fireType = fire;
  }
}
