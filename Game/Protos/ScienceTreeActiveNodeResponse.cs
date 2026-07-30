// Decompiled with JetBrains decompiler
// Type: Protos.ScienceTreeActiveNodeResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;
using System.Collections.Generic;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ScienceTreeActiveNodeResponse : 
  IMessage<ScienceTreeActiveNodeResponse>,
  IMessage,
  IEquatable<ScienceTreeActiveNodeResponse>,
  IDeepCloneable<ScienceTreeActiveNodeResponse>
{
  private static readonly MessageParser<ScienceTreeActiveNodeResponse> _parser = new MessageParser<ScienceTreeActiveNodeResponse>((Func<ScienceTreeActiveNodeResponse>) (() => new ScienceTreeActiveNodeResponse()));
  private UnknownFieldSet _unknownFields;
  public const int PointFieldNumber = 1;
  private int point_;
  public const int UpdateInfoFieldNumber = 2;
  private UpdateInfo updateInfo_;
  public const int UpdateNodesFieldNumber = 3;
  private static readonly FieldCodec<ScienceTreeNode> _repeated_updateNodes_codec = FieldCodec.ForMessage<ScienceTreeNode>(26U, ScienceTreeNode.Parser);
  private readonly RepeatedField<ScienceTreeNode> updateNodes_ = new RepeatedField<ScienceTreeNode>();

  [DebuggerNonUserCode]
  public static MessageParser<ScienceTreeActiveNodeResponse> Parser
  {
    get => ScienceTreeActiveNodeResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ScienceReflection.Descriptor.MessageTypes[20];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ScienceTreeActiveNodeResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public ScienceTreeActiveNodeResponse()
  {
  }

  [DebuggerNonUserCode]
  public ScienceTreeActiveNodeResponse(ScienceTreeActiveNodeResponse other)
    : this()
  {
    this.point_ = other.point_;
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this.updateNodes_ = other.updateNodes_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ScienceTreeActiveNodeResponse Clone() => new ScienceTreeActiveNodeResponse(this);

  [DebuggerNonUserCode]
  public int Point
  {
    get => this.point_;
    set => this.point_ = value;
  }

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<ScienceTreeNode> UpdateNodes => this.updateNodes_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ScienceTreeActiveNodeResponse);

  [DebuggerNonUserCode]
  public bool Equals(ScienceTreeActiveNodeResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Point == other.Point && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && this.updateNodes_.Equals(other.updateNodes_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.Point != 0)
      num ^= this.Point.GetHashCode();
    if (this.updateInfo_ != null)
      num ^= this.UpdateInfo.GetHashCode();
    int hashCode = num ^ this.updateNodes_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Point != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.Point);
    }
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 18);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    this.updateNodes_.WriteTo(output, ScienceTreeActiveNodeResponse._repeated_updateNodes_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.Point != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.Point);
    if (this.updateInfo_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    int size = num + this.updateNodes_.CalculateSize(ScienceTreeActiveNodeResponse._repeated_updateNodes_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ScienceTreeActiveNodeResponse other)
  {
    if (other == null)
      return;
    if (other.Point != 0)
      this.Point = other.Point;
    if (other.updateInfo_ != null)
    {
      if (this.updateInfo_ == null)
        this.UpdateInfo = new UpdateInfo();
      this.UpdateInfo.MergeFrom(other.UpdateInfo);
    }
    this.updateNodes_.Add((IEnumerable<ScienceTreeNode>) other.updateNodes_);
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
          this.Point = input.ReadInt32();
          continue;
        case 18:
          if (this.updateInfo_ == null)
            this.UpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.UpdateInfo);
          continue;
        case 26:
          this.updateNodes_.AddEntriesFrom(input, ScienceTreeActiveNodeResponse._repeated_updateNodes_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
