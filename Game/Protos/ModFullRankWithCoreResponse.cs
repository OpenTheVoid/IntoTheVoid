// Decompiled with JetBrains decompiler
// Type: Protos.ModFullRankWithCoreResponse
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

public sealed class ModFullRankWithCoreResponse : 
  IMessage<ModFullRankWithCoreResponse>,
  IMessage,
  IEquatable<ModFullRankWithCoreResponse>,
  IDeepCloneable<ModFullRankWithCoreResponse>
{
  private static readonly MessageParser<ModFullRankWithCoreResponse> _parser = new MessageParser<ModFullRankWithCoreResponse>((Func<ModFullRankWithCoreResponse>) (() => new ModFullRankWithCoreResponse()));
  private UnknownFieldSet _unknownFields;
  public const int ModSeqIDFieldNumber = 1;
  private int modSeqID_;
  public const int ModLVFieldNumber = 2;
  private int modLV_;
  public const int ModUnLoadInfosFieldNumber = 3;
  private static readonly FieldCodec<ModChangeInfo> _repeated_modUnLoadInfos_codec = FieldCodec.ForMessage<ModChangeInfo>(26U, ModChangeInfo.Parser);
  private readonly RepeatedField<ModChangeInfo> modUnLoadInfos_ = new RepeatedField<ModChangeInfo>();
  public const int UpdateInfoFieldNumber = 4;
  private UpdateInfo updateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<ModFullRankWithCoreResponse> Parser
  {
    get => ModFullRankWithCoreResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ModReflection.Descriptor.MessageTypes[20];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ModFullRankWithCoreResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public ModFullRankWithCoreResponse()
  {
  }

  [DebuggerNonUserCode]
  public ModFullRankWithCoreResponse(ModFullRankWithCoreResponse other)
    : this()
  {
    this.modSeqID_ = other.modSeqID_;
    this.modLV_ = other.modLV_;
    this.modUnLoadInfos_ = other.modUnLoadInfos_.Clone();
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ModFullRankWithCoreResponse Clone() => new ModFullRankWithCoreResponse(this);

  [DebuggerNonUserCode]
  public int ModSeqID
  {
    get => this.modSeqID_;
    set => this.modSeqID_ = value;
  }

  [DebuggerNonUserCode]
  public int ModLV
  {
    get => this.modLV_;
    set => this.modLV_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<ModChangeInfo> ModUnLoadInfos => this.modUnLoadInfos_;

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ModFullRankWithCoreResponse);

  [DebuggerNonUserCode]
  public bool Equals(ModFullRankWithCoreResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.ModSeqID == other.ModSeqID && this.ModLV == other.ModLV && this.modUnLoadInfos_.Equals(other.modUnLoadInfos_) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    int num2;
    if (this.ModSeqID != 0)
    {
      int num3 = num1;
      num2 = this.ModSeqID;
      int hashCode = num2.GetHashCode();
      num1 = num3 ^ hashCode;
    }
    if (this.ModLV != 0)
    {
      int num4 = num1;
      num2 = this.ModLV;
      int hashCode = num2.GetHashCode();
      num1 = num4 ^ hashCode;
    }
    int hashCode1 = num1 ^ this.modUnLoadInfos_.GetHashCode();
    if (this.updateInfo_ != null)
      hashCode1 ^= this.UpdateInfo.GetHashCode();
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.ModSeqID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.ModSeqID);
    }
    if (this.ModLV != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.ModLV);
    }
    this.modUnLoadInfos_.WriteTo(output, ModFullRankWithCoreResponse._repeated_modUnLoadInfos_codec);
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
    if (this.ModSeqID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.ModSeqID);
    if (this.ModLV != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.ModLV);
    int size = num + this.modUnLoadInfos_.CalculateSize(ModFullRankWithCoreResponse._repeated_modUnLoadInfos_codec);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ModFullRankWithCoreResponse other)
  {
    if (other == null)
      return;
    if (other.ModSeqID != 0)
      this.ModSeqID = other.ModSeqID;
    if (other.ModLV != 0)
      this.ModLV = other.ModLV;
    this.modUnLoadInfos_.Add((IEnumerable<ModChangeInfo>) other.modUnLoadInfos_);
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
          this.ModSeqID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.ModLV = input.ReadInt32();
          continue;
        case 26:
          this.modUnLoadInfos_.AddEntriesFrom(input, ModFullRankWithCoreResponse._repeated_modUnLoadInfos_codec);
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
