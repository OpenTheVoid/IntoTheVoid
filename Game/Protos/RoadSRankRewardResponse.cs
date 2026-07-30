// Decompiled with JetBrains decompiler
// Type: Protos.RoadSRankRewardResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class RoadSRankRewardResponse : 
  IMessage<RoadSRankRewardResponse>,
  IMessage,
  IEquatable<RoadSRankRewardResponse>,
  IDeepCloneable<RoadSRankRewardResponse>
{
  private static readonly MessageParser<RoadSRankRewardResponse> _parser = new MessageParser<RoadSRankRewardResponse>((Func<RoadSRankRewardResponse>) (() => new RoadSRankRewardResponse()));
  private UnknownFieldSet _unknownFields;
  public const int RoadSRankFieldNumber = 1;
  private int roadSRank_;
  public const int UpdateInfoFieldNumber = 2;
  private UpdateInfo updateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<RoadSRankRewardResponse> Parser => RoadSRankRewardResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => RoadSRankReflection.Descriptor.MessageTypes[3];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => RoadSRankRewardResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public RoadSRankRewardResponse()
  {
  }

  [DebuggerNonUserCode]
  public RoadSRankRewardResponse(RoadSRankRewardResponse other)
    : this()
  {
    this.roadSRank_ = other.roadSRank_;
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public RoadSRankRewardResponse Clone() => new RoadSRankRewardResponse(this);

  [DebuggerNonUserCode]
  public int RoadSRank
  {
    get => this.roadSRank_;
    set => this.roadSRank_ = value;
  }

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as RoadSRankRewardResponse);

  [DebuggerNonUserCode]
  public bool Equals(RoadSRankRewardResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.RoadSRank == other.RoadSRank && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.RoadSRank != 0)
      hashCode ^= this.RoadSRank.GetHashCode();
    if (this.updateInfo_ != null)
      hashCode ^= this.UpdateInfo.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.RoadSRank != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.RoadSRank);
    }
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 18);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.RoadSRank != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.RoadSRank);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(RoadSRankRewardResponse other)
  {
    if (other == null)
      return;
    if (other.RoadSRank != 0)
      this.RoadSRank = other.RoadSRank;
    if (other.updateInfo_ != null)
    {
      if (this.updateInfo_ == null)
        this.UpdateInfo = new UpdateInfo();
      this.UpdateInfo.MergeFrom(other.UpdateInfo);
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
          this.RoadSRank = input.ReadInt32();
          continue;
        case 18:
          if (this.updateInfo_ == null)
            this.UpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.UpdateInfo);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
