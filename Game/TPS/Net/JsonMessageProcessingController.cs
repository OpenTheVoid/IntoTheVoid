// Decompiled with JetBrains decompiler
// Type: TPS.Net.JsonMessageProcessingController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.Net;

public class JsonMessageProcessingController
{
  public const string ErrorCodeMessage = "ErrorCodeMessage";
  private static Dictionary<string, object> mesDic = new Dictionary<string, object>();

  public static void Init()
  {
    InputManager.AddAllEventListener<InputNetworkMessageEvent>(new InputEventHandle<InputNetworkMessageEvent>(JsonMessageProcessingController.MessageReceiveCallBack));
  }

  private static void MessageReceiveCallBack(InputNetworkMessageEvent inputEvent)
  {
    if (inputEvent.m_MessgaeType == "HB")
      return;
    if (Debug.unityLogger.logEnabled)
      Debug.Log((object) ("MessageReceiveCallBack;" + JsonUtils.EditorToJson((object) inputEvent)));
    System.Type type = System.Type.GetType(inputEvent.m_MessgaeType);
    if (type == (System.Type) null)
    {
      Debug.LogError((object) ("No MessgaeType :" + inputEvent.m_MessgaeType));
    }
    else
    {
      MessageClassInterface messageClassInterface = (MessageClassInterface) JsonUtils.FromJson(type, inputEvent.Data["Content"].ToString());
      messageClassInterface.DispatchMessage();
      if (!(messageClassInterface is CodeMessageBase))
        return;
      GlobalEvent.DispatchEvent("ErrorCodeMessage", (object) (CodeMessageBase) messageClassInterface);
    }
  }

  public static void SendMessage<T>(T data)
  {
    JsonMessageProcessingController.SendMessage(typeof (T).Name, JsonUtils.ToJson((object) data));
  }

  public static void SendMessage(string mt, string content)
  {
    JsonMessageProcessingController.mesDic.Clear();
    Debug.Log((object) $"SendMessage : MT:{mt} msg :{content}");
    JsonMessageProcessingController.mesDic.Add("Content", (object) content);
  }
}
