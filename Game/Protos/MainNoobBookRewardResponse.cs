// Decompiled with JetBrains decompiler
// Type: Protos.MainNoobBookRewardResponse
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

public sealed class MainNoobBookRewardResponse : 
  IMessage<MainNoobBookRewardResponse>,
  IMessage,
  IEquatable<MainNoobBookRewardResponse>,
  IDeepCloneable<MainNoobBookRewardResponse>
{
  private static readonly MessageParser<MainNoobBookRewardResponse> _parser = new MessageParser<MainNoobBookRewardResponse>((Func<MainNoobBookRewardResponse>) (() => new MainNoobBookRewardResponse()));
  private UnknownFieldSet _unknownFields;
  public const int NextMainNoobBookIDFieldNumber = 1;
  private int nextMainNoobBookID_;
  public const int RewardedFieldNumber = 2;
  private bool rewarded_;
  public const int NextNoobBookItemsFieldNumber = 3;
  private static readonly FieldCodec<NoobBookItem> _repeated_nextNoobBookItems_codec = FieldCodec.ForMessage<NoobBookItem>(26U, NoobBookItem.Parser);
  private readonly RepeatedField<NoobBookItem> nextNoobBookItems_ = new RepeatedField<NoobBookItem>();
  public const int UpdateInfoFieldNumber = 4;
  private UpdateInfo updateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<MainNoobBookRewardResponse> Parser
  {
    get => MainNoobBookRewardResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[29];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => MainNoobBookRewardResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public MainNoobBookRewardResponse()
  {
  }

  [DebuggerNonUserCode]
  public MainNoobBookRewardResponse(MainNoobBookRewardResponse other)
    : this()
  {
    this.nextMainNoobBookID_ = other.nextMainNoobBookID_;
    this.rewarded_ = other.rewarded_;
    this.nextNoobBookItems_ = other.nextNoobBookItems_.Clone();
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public MainNoobBookRewardResponse Clone() => new MainNoobBookRewardResponse(this);

  [DebuggerNonUserCode]
  public int NextMainNoobBookID
  {
    get => this.nextMainNoobBookID_;
    set => this.nextMainNoobBookID_ = value;
  }

  [DebuggerNonUserCode]
  public bool Rewarded
  {
    get => this.rewarded_;
    set => this.rewarded_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<NoobBookItem> NextNoobBookItems => this.nextNoobBookItems_;

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as MainNoobBookRewardResponse);

  [DebuggerNonUserCode]
  public bool Equals(MainNoobBookRewardResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.NextMainNoobBookID == other.NextMainNoobBookID && this.Rewarded == other.Rewarded && this.nextNoobBookItems_.Equals(other.nextNoobBookItems_) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.NextMainNoobBookID != 0)
      num ^= this.NextMainNoobBookID.GetHashCode();
    if (this.Rewarded)
      num ^= this.Rewarded.GetHashCode();
    int hashCode = num ^ this.nextNoobBookItems_.GetHashCode();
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
    if (this.NextMainNoobBookID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.NextMainNoobBookID);
    }
    if (this.Rewarded)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteBool(this.Rewarded);
    }
    this.nextNoobBookItems_.WriteTo(output, MainNoobBookRewardResponse._repeated_nextNoobBookItems_codec);
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 34);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.NextMainNoobBookID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.NextMainNoobBookID);
    if (this.Rewarded)
      num += 2;
    int size = num + this.nextNoobBookItems_.CalculateSize(MainNoobBookRewardResponse._repeated_nextNoobBookItems_codec);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(MainNoobBookRewardResponse other)
  {
    if (other == null)
      return;
    if (other.NextMainNoobBookID != 0)
      this.NextMainNoobBookID = other.NextMainNoobBookID;
    if (other.Rewarded)
      this.Rewarded = other.Rewarded;
    this.nextNoobBookItems_.Add((IEnumerable<NoobBookItem>) other.nextNoobBookItems_);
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
          this.NextMainNoobBookID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.Rewarded = input.ReadBool();
          continue;
        case 26:
          this.nextNoobBookItems_.AddEntriesFrom(input, MainNoobBookRewardResponse._repeated_nextNoobBookItems_codec);
          continue;
        case 34:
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
