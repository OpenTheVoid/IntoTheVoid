// Decompiled with JetBrains decompiler
// Type: Protos.SettleActivityLevelResponse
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

public sealed class SettleActivityLevelResponse : 
  IMessage<SettleActivityLevelResponse>,
  IMessage,
  IEquatable<SettleActivityLevelResponse>,
  IDeepCloneable<SettleActivityLevelResponse>
{
  private static readonly MessageParser<SettleActivityLevelResponse> _parser = new MessageParser<SettleActivityLevelResponse>((Func<SettleActivityLevelResponse>) (() => new SettleActivityLevelResponse()));
  private UnknownFieldSet _unknownFields;
  public const int LevelsFieldNumber = 1;
  private static readonly FieldCodec<int> _repeated_levels_codec = FieldCodec.ForInt32(10U);
  private readonly RepeatedField<int> levels_ = new RepeatedField<int>();
  public const int PointFieldNumber = 2;
  private int point_;
  public const int UpdateInfoFieldNumber = 3;
  private UpdateInfo updateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<SettleActivityLevelResponse> Parser
  {
    get => SettleActivityLevelResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ActivityShootReflection.Descriptor.MessageTypes[6];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SettleActivityLevelResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public SettleActivityLevelResponse()
  {
  }

  [DebuggerNonUserCode]
  public SettleActivityLevelResponse(SettleActivityLevelResponse other)
    : this()
  {
    this.levels_ = other.levels_.Clone();
    this.point_ = other.point_;
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SettleActivityLevelResponse Clone() => new SettleActivityLevelResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<int> Levels => this.levels_;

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
  public override bool Equals(object other) => this.Equals(other as SettleActivityLevelResponse);

  [DebuggerNonUserCode]
  public bool Equals(SettleActivityLevelResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.levels_.Equals(other.levels_) && this.Point == other.Point && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.levels_.GetHashCode();
    if (this.Point != 0)
      hashCode ^= this.Point.GetHashCode();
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
    this.levels_.WriteTo(output, SettleActivityLevelResponse._repeated_levels_codec);
    if (this.Point != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.Point);
    }
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 26);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.levels_.CalculateSize(SettleActivityLevelResponse._repeated_levels_codec);
    if (this.Point != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Point);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SettleActivityLevelResponse other)
  {
    if (other == null)
      return;
    this.levels_.Add((IEnumerable<int>) other.levels_);
    if (other.Point != 0)
      this.Point = other.Point;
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
        case 10:
          this.levels_.AddEntriesFrom(input, SettleActivityLevelResponse._repeated_levels_codec);
          continue;
        case 16 /*0x10*/:
          this.Point = input.ReadInt32();
          continue;
        case 26:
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
