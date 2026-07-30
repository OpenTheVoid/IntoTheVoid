// Decompiled with JetBrains decompiler
// Type: Protos.CheatSetMileScoreResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class CheatSetMileScoreResponse : 
  IMessage<CheatSetMileScoreResponse>,
  IMessage,
  IEquatable<CheatSetMileScoreResponse>,
  IDeepCloneable<CheatSetMileScoreResponse>
{
  private static readonly MessageParser<CheatSetMileScoreResponse> _parser = new MessageParser<CheatSetMileScoreResponse>((Func<CheatSetMileScoreResponse>) (() => new CheatSetMileScoreResponse()));
  private UnknownFieldSet _unknownFields;
  public const int MileInfoFieldNumber = 1;
  private SingleMilestoneInfo mileInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<CheatSetMileScoreResponse> Parser
  {
    get => CheatSetMileScoreResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => CheatReflection.Descriptor.MessageTypes[62];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CheatSetMileScoreResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public CheatSetMileScoreResponse()
  {
  }

  [DebuggerNonUserCode]
  public CheatSetMileScoreResponse(CheatSetMileScoreResponse other)
    : this()
  {
    this.mileInfo_ = other.mileInfo_ != null ? other.mileInfo_.Clone() : (SingleMilestoneInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CheatSetMileScoreResponse Clone() => new CheatSetMileScoreResponse(this);

  [DebuggerNonUserCode]
  public SingleMilestoneInfo MileInfo
  {
    get => this.mileInfo_;
    set => this.mileInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CheatSetMileScoreResponse);

  [DebuggerNonUserCode]
  public bool Equals(CheatSetMileScoreResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.MileInfo, (object) other.MileInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.mileInfo_ != null)
      hashCode ^= this.MileInfo.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.mileInfo_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.MileInfo);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.mileInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.MileInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CheatSetMileScoreResponse other)
  {
    if (other == null)
      return;
    if (other.mileInfo_ != null)
    {
      if (this.mileInfo_ == null)
        this.MileInfo = new SingleMilestoneInfo();
      this.MileInfo.MergeFrom(other.MileInfo);
    }
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 10U)
      {
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      }
      else
      {
        if (this.mileInfo_ == null)
          this.MileInfo = new SingleMilestoneInfo();
        input.ReadMessage((IMessage) this.MileInfo);
      }
    }
  }
}
