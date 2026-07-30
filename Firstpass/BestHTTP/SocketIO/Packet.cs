// Decompiled with JetBrains decompiler
// Type: BestHTTP.SocketIO.Packet
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using BestHTTP.JSON;
using BestHTTP.SocketIO.JsonEncoders;
using System;
using System.Collections.Generic;
using System.Text;

#nullable disable
namespace BestHTTP.SocketIO;

public sealed class Packet
{
  public const string Placeholder = "_placeholder";
  private List<byte[]> attachments;

  public TransportEventTypes TransportEvent { get; private set; }

  public SocketIOEventTypes SocketIOEvent { get; private set; }

  public int AttachmentCount { get; private set; }

  public int Id { get; private set; }

  public string Namespace { get; private set; }

  public string Payload { get; private set; }

  public string EventName { get; private set; }

  public List<byte[]> Attachments
  {
    get => this.attachments;
    set
    {
      this.attachments = value;
      this.AttachmentCount = this.attachments != null ? this.attachments.Count : 0;
    }
  }

  public bool HasAllAttachment
  {
    get => this.Attachments != null && this.Attachments.Count == this.AttachmentCount;
  }

  public bool IsDecoded { get; private set; }

  public object[] DecodedArgs { get; private set; }

  internal Packet()
  {
    this.TransportEvent = TransportEventTypes.Unknown;
    this.SocketIOEvent = SocketIOEventTypes.Unknown;
    this.Payload = string.Empty;
  }

  internal Packet(string from) => this.Parse(from);

  public Packet(
    TransportEventTypes transportEvent,
    SocketIOEventTypes packetType,
    string nsp,
    string payload,
    int attachment = 0,
    int id = 0)
  {
    this.TransportEvent = transportEvent;
    this.SocketIOEvent = packetType;
    this.Namespace = nsp;
    this.Payload = payload;
    this.AttachmentCount = attachment;
    this.Id = id;
  }

  public object[] Decode(IJsonEncoder encoder)
  {
    if (this.IsDecoded || encoder == null)
      return this.DecodedArgs;
    this.IsDecoded = true;
    if (string.IsNullOrEmpty(this.Payload))
      return this.DecodedArgs;
    List<object> objectList = encoder.Decode(this.Payload);
    if (objectList != null && objectList.Count > 0)
    {
      if (this.SocketIOEvent == SocketIOEventTypes.Ack || this.SocketIOEvent == SocketIOEventTypes.BinaryAck)
      {
        this.DecodedArgs = objectList.ToArray();
      }
      else
      {
        objectList.RemoveAt(0);
        this.DecodedArgs = objectList.ToArray();
      }
    }
    return this.DecodedArgs;
  }

  public string DecodeEventName()
  {
    if (!string.IsNullOrEmpty(this.EventName))
      return this.EventName;
    if (string.IsNullOrEmpty(this.Payload) || this.Payload[0] != '[')
      return string.Empty;
    int index1 = 1;
    while (this.Payload.Length > index1 && this.Payload[index1] != '"' && this.Payload[index1] != '\'')
      ++index1;
    if (this.Payload.Length <= index1)
      return string.Empty;
    int index2;
    int startIndex = index2 = index1 + 1;
    while (this.Payload.Length > index2 && this.Payload[index2] != '"' && this.Payload[index2] != '\'')
      ++index2;
    return this.Payload.Length <= index2 ? string.Empty : (this.EventName = this.Payload.Substring(startIndex, index2 - startIndex));
  }

  public string RemoveEventName(bool removeArrayMarks)
  {
    if (string.IsNullOrEmpty(this.Payload) || this.Payload[0] != '[')
      return string.Empty;
    int index = 1;
    while (this.Payload.Length > index && this.Payload[index] != '"' && this.Payload[index] != '\'')
      ++index;
    if (this.Payload.Length <= index)
      return string.Empty;
    int startIndex = index;
    while (this.Payload.Length > index && this.Payload[index] != ',' && this.Payload[index] != ']')
      ++index;
    int num;
    if (this.Payload.Length <= (num = index + 1))
      return string.Empty;
    string str = this.Payload.Remove(startIndex, num - startIndex);
    if (removeArrayMarks)
      str = str.Substring(1, str.Length - 2);
    return str;
  }

  public bool ReconstructAttachmentAsIndex()
  {
    return this.PlaceholderReplacer((Action<string, Dictionary<string, object>>) ((json, obj) =>
    {
      int int32 = Convert.ToInt32(obj["num"]);
      this.Payload = this.Payload.Replace(json, int32.ToString());
      this.IsDecoded = false;
    }));
  }

  public bool ReconstructAttachmentAsBase64()
  {
    return this.HasAllAttachment && this.PlaceholderReplacer((Action<string, Dictionary<string, object>>) ((json, obj) =>
    {
      int int32 = Convert.ToInt32(obj["num"]);
      this.Payload = this.Payload.Replace(json, $"\"{Convert.ToBase64String(this.Attachments[int32])}\"");
      this.IsDecoded = false;
    }));
  }

  internal void Parse(string from)
  {
    int num1 = 0;
    string s = from;
    int index = num1;
    int num2 = index + 1;
    this.TransportEvent = (TransportEventTypes) char.GetNumericValue(s, index);
    this.SocketIOEvent = from.Length <= num2 || char.GetNumericValue(from, num2) < 0.0 ? SocketIOEventTypes.Unknown : (SocketIOEventTypes) char.GetNumericValue(from, num2++);
    if (this.SocketIOEvent == SocketIOEventTypes.BinaryEvent || this.SocketIOEvent == SocketIOEventTypes.BinaryAck)
    {
      int num3 = from.IndexOf('-', num2);
      if (num3 == -1)
        num3 = from.Length;
      int result = 0;
      int.TryParse(from.Substring(num2, num3 - num2), out result);
      this.AttachmentCount = result;
      num2 = num3 + 1;
    }
    if (from.Length > num2 && from[num2] == '/')
    {
      int num4 = from.IndexOf(',', num2);
      if (num4 == -1)
        num4 = from.Length;
      this.Namespace = from.Substring(num2, num4 - num2);
      num2 = num4 + 1;
    }
    else
      this.Namespace = "/";
    if (from.Length > num2 && char.GetNumericValue(from[num2]) >= 0.0)
    {
      int startIndex = num2++;
      while (from.Length > num2 && char.GetNumericValue(from[num2]) >= 0.0)
        ++num2;
      int result = 0;
      int.TryParse(from.Substring(startIndex, num2 - startIndex), out result);
      this.Id = result;
    }
    if (from.Length > num2)
      this.Payload = from.Substring(num2);
    else
      this.Payload = string.Empty;
  }

  internal string Encode()
  {
    StringBuilder stringBuilder = new StringBuilder();
    if (this.TransportEvent == TransportEventTypes.Unknown && this.AttachmentCount > 0)
      this.TransportEvent = TransportEventTypes.Message;
    if (this.TransportEvent != TransportEventTypes.Unknown)
      stringBuilder.Append(((int) this.TransportEvent).ToString());
    if (this.SocketIOEvent == SocketIOEventTypes.Unknown && this.AttachmentCount > 0)
      this.SocketIOEvent = SocketIOEventTypes.BinaryEvent;
    if (this.SocketIOEvent != SocketIOEventTypes.Unknown)
      stringBuilder.Append(((int) this.SocketIOEvent).ToString());
    if (this.SocketIOEvent == SocketIOEventTypes.BinaryEvent || this.SocketIOEvent == SocketIOEventTypes.BinaryAck)
    {
      stringBuilder.Append(this.AttachmentCount.ToString());
      stringBuilder.Append("-");
    }
    bool flag = false;
    if (this.Namespace != "/")
    {
      stringBuilder.Append(this.Namespace);
      flag = true;
    }
    if (this.Id != 0)
    {
      if (flag)
      {
        stringBuilder.Append(",");
        flag = false;
      }
      stringBuilder.Append(this.Id.ToString());
    }
    if (!string.IsNullOrEmpty(this.Payload))
    {
      if (flag)
        stringBuilder.Append(",");
      stringBuilder.Append(this.Payload);
    }
    return stringBuilder.ToString();
  }

  internal byte[] EncodeBinary()
  {
    if (this.AttachmentCount != 0 || this.Attachments != null && this.Attachments.Count != 0)
    {
      if (this.Attachments == null)
        throw new ArgumentException("packet.Attachments are null!");
      if (this.AttachmentCount != this.Attachments.Count)
        throw new ArgumentException("packet.AttachmentCount != packet.Attachments.Count. Use the packet.AddAttachment function to add data to a packet!");
    }
    byte[] array = this.EncodeData(Encoding.UTF8.GetBytes(this.Encode()), Packet.PayloadTypes.Textual, (byte[]) null);
    if (this.AttachmentCount != 0)
    {
      int length = array.Length;
      List<byte[]> numArrayList = new List<byte[]>(this.AttachmentCount);
      int num = 0;
      for (int index = 0; index < this.AttachmentCount; ++index)
      {
        byte[] numArray = this.EncodeData(this.Attachments[index], Packet.PayloadTypes.Binary, new byte[1]
        {
          (byte) 4
        });
        numArrayList.Add(numArray);
        num += numArray.Length;
      }
      Array.Resize<byte>(ref array, array.Length + num);
      for (int index = 0; index < this.AttachmentCount; ++index)
      {
        byte[] sourceArray = numArrayList[index];
        Array.Copy((Array) sourceArray, 0, (Array) array, length, sourceArray.Length);
        length += sourceArray.Length;
      }
    }
    return array;
  }

  internal void AddAttachmentFromServer(byte[] data, bool copyFull)
  {
    if (data == null || data.Length == 0)
      return;
    if (this.attachments == null)
      this.attachments = new List<byte[]>(this.AttachmentCount);
    if (copyFull)
    {
      this.Attachments.Add(data);
    }
    else
    {
      byte[] destinationArray = new byte[data.Length - 1];
      Array.Copy((Array) data, 1, (Array) destinationArray, 0, data.Length - 1);
      this.Attachments.Add(destinationArray);
    }
  }

  private byte[] EncodeData(byte[] data, Packet.PayloadTypes type, byte[] afterHeaderData)
  {
    int length = afterHeaderData != null ? afterHeaderData.Length : 0;
    string str = (data.Length + length).ToString();
    byte[] numArray1 = new byte[str.Length];
    for (int index = 0; index < str.Length; ++index)
      numArray1[index] = (byte) char.GetNumericValue(str[index]);
    byte[] destinationArray = new byte[data.Length + numArray1.Length + 2 + length];
    destinationArray[0] = (byte) type;
    for (int index = 0; index < numArray1.Length; ++index)
      destinationArray[1 + index] = numArray1[index];
    int num = 1 + numArray1.Length;
    byte[] numArray2 = destinationArray;
    int index1 = num;
    int destinationIndex = index1 + 1;
    numArray2[index1] = byte.MaxValue;
    if (afterHeaderData != null && afterHeaderData.Length != 0)
    {
      Array.Copy((Array) afterHeaderData, 0, (Array) destinationArray, destinationIndex, afterHeaderData.Length);
      destinationIndex += afterHeaderData.Length;
    }
    Array.Copy((Array) data, 0, (Array) destinationArray, destinationIndex, data.Length);
    return destinationArray;
  }

  private bool PlaceholderReplacer(Action<string, Dictionary<string, object>> onFound)
  {
    if (string.IsNullOrEmpty(this.Payload))
      return false;
    for (int index1 = this.Payload.IndexOf("_placeholder"); index1 >= 0; index1 = this.Payload.IndexOf("_placeholder"))
    {
      int num = index1;
      while (this.Payload[num] != '{')
        --num;
      int index2 = index1;
      while (this.Payload.Length > index2 && this.Payload[index2] != '}')
        ++index2;
      if (this.Payload.Length <= index2)
        return false;
      string json = this.Payload.Substring(num, index2 - num + 1);
      bool success = false;
      Dictionary<string, object> dictionary = Json.Decode(json, ref success) as Dictionary<string, object>;
      object obj;
      if (!success || !dictionary.TryGetValue("_placeholder", out obj) || !(bool) obj || !dictionary.TryGetValue("num", out obj))
        return false;
      onFound(json, dictionary);
    }
    return true;
  }

  public override string ToString() => this.Payload;

  internal Packet Clone()
  {
    return new Packet(this.TransportEvent, this.SocketIOEvent, this.Namespace, this.Payload, id: this.Id)
    {
      EventName = this.EventName,
      AttachmentCount = this.AttachmentCount,
      attachments = this.attachments
    };
  }

  private enum PayloadTypes : byte
  {
    Textual,
    Binary,
  }
}
