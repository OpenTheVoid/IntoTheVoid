// Decompiled with JetBrains decompiler
// Type: Protos.CS_HitFlyAdsorbedNotify
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class CS_HitFlyAdsorbedNotify : 
  IMessage<CS_HitFlyAdsorbedNotify>,
  IMessage,
  IEquatable<CS_HitFlyAdsorbedNotify>,
  IDeepCloneable<CS_HitFlyAdsorbedNotify>
{
  private static readonly MessageParser<CS_HitFlyAdsorbedNotify> _parser = new MessageParser<CS_HitFlyAdsorbedNotify>((Func<CS_HitFlyAdsorbedNotify>) (() => new CS_HitFlyAdsorbedNotify()));
  private UnknownFieldSet _unknownFields;
  public const int NetIdFieldNumber = 1;
  private int netId_;
  public const int DataFieldNumber = 2;
  private HitFlyAdsorbedData data_;

  [DebuggerNonUserCode]
  public static MessageParser<CS_HitFlyAdsorbedNotify> Parser => CS_HitFlyAdsorbedNotify._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[65];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CS_HitFlyAdsorbedNotify.Descriptor;
  }

  [DebuggerNonUserCode]
  public CS_HitFlyAdsorbedNotify()
  {
  }

  [DebuggerNonUserCode]
  public CS_HitFlyAdsorbedNotify(CS_HitFlyAdsorbedNotify other)
    : this()
  {
    this.netId_ = other.netId_;
    this.data_ = other.data_ != null ? other.data_.Clone() : (HitFlyAdsorbedData) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CS_HitFlyAdsorbedNotify Clone() => new CS_HitFlyAdsorbedNotify(this);

  [DebuggerNonUserCode]
  public int NetId
  {
    get => this.netId_;
    set => this.netId_ = value;
  }

  [DebuggerNonUserCode]
  public HitFlyAdsorbedData Data
  {
    get => this.data_;
    set => this.data_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CS_HitFlyAdsorbedNotify);

  [DebuggerNonUserCode]
  public bool Equals(CS_HitFlyAdsorbedNotify other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.NetId == other.NetId && object.Equals((object) this.Data, (object) other.Data) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.NetId != 0)
      hashCode ^= this.NetId.GetHashCode();
    if (this.data_ != null)
      hashCode ^= this.Data.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.NetId != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.NetId);
    }
    if (this.data_ != null)
    {
      output.WriteRawTag((byte) 18);
      output.WriteMessage((IMessage) this.Data);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.NetId != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.NetId);
    if (this.data_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Data);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CS_HitFlyAdsorbedNotify other)
  {
    if (other == null)
      return;
    if (other.NetId != 0)
      this.NetId = other.NetId;
    if (other.data_ != null)
    {
      if (this.data_ == null)
        this.Data = new HitFlyAdsorbedData();
      this.Data.MergeFrom(other.Data);
    }
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      switch (num)
      {
        case 8:
          this.NetId = input.ReadInt32();
          continue;
        case 18:
          if (this.data_ == null)
            this.Data = new HitFlyAdsorbedData();
          input.ReadMessage((IMessage) this.Data);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
