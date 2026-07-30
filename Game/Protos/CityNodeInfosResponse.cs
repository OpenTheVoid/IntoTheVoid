// Decompiled with JetBrains decompiler
// Type: Protos.CityNodeInfosResponse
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

public sealed class CityNodeInfosResponse : 
  IMessage<CityNodeInfosResponse>,
  IMessage,
  IEquatable<CityNodeInfosResponse>,
  IDeepCloneable<CityNodeInfosResponse>
{
  private static readonly MessageParser<CityNodeInfosResponse> _parser = new MessageParser<CityNodeInfosResponse>((Func<CityNodeInfosResponse>) (() => new CityNodeInfosResponse()));
  private UnknownFieldSet _unknownFields;
  public const int CurNodeIDFieldNumber = 1;
  private int curNodeID_;
  public const int CityIDsFieldNumber = 2;
  private static readonly FieldCodec<int> _repeated_cityIDs_codec = FieldCodec.ForInt32(18U);
  private readonly RepeatedField<int> cityIDs_ = new RepeatedField<int>();
  public const int NodeInfosFieldNumber = 3;
  private static readonly FieldCodec<NodeInfo> _repeated_nodeInfos_codec = FieldCodec.ForMessage<NodeInfo>(26U, NodeInfo.Parser);
  private readonly RepeatedField<NodeInfo> nodeInfos_ = new RepeatedField<NodeInfo>();
  public const int ChestlingCountFieldNumber = 4;
  private int chestlingCount_;

  [DebuggerNonUserCode]
  public static MessageParser<CityNodeInfosResponse> Parser => CityNodeInfosResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => CityReflection.Descriptor.MessageTypes[1];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CityNodeInfosResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public CityNodeInfosResponse()
  {
  }

  [DebuggerNonUserCode]
  public CityNodeInfosResponse(CityNodeInfosResponse other)
    : this()
  {
    this.curNodeID_ = other.curNodeID_;
    this.cityIDs_ = other.cityIDs_.Clone();
    this.nodeInfos_ = other.nodeInfos_.Clone();
    this.chestlingCount_ = other.chestlingCount_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CityNodeInfosResponse Clone() => new CityNodeInfosResponse(this);

  [DebuggerNonUserCode]
  public int CurNodeID
  {
    get => this.curNodeID_;
    set => this.curNodeID_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<int> CityIDs => this.cityIDs_;

  [DebuggerNonUserCode]
  public RepeatedField<NodeInfo> NodeInfos => this.nodeInfos_;

  [DebuggerNonUserCode]
  public int ChestlingCount
  {
    get => this.chestlingCount_;
    set => this.chestlingCount_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CityNodeInfosResponse);

  [DebuggerNonUserCode]
  public bool Equals(CityNodeInfosResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.CurNodeID == other.CurNodeID && this.cityIDs_.Equals(other.cityIDs_) && this.nodeInfos_.Equals(other.nodeInfos_) && this.ChestlingCount == other.ChestlingCount && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    int num2;
    if (this.CurNodeID != 0)
    {
      int num3 = num1;
      num2 = this.CurNodeID;
      int hashCode = num2.GetHashCode();
      num1 = num3 ^ hashCode;
    }
    int hashCode1 = num1 ^ this.cityIDs_.GetHashCode() ^ this.nodeInfos_.GetHashCode();
    if (this.ChestlingCount != 0)
    {
      int num4 = hashCode1;
      num2 = this.ChestlingCount;
      int hashCode2 = num2.GetHashCode();
      hashCode1 = num4 ^ hashCode2;
    }
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.CurNodeID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.CurNodeID);
    }
    this.cityIDs_.WriteTo(output, CityNodeInfosResponse._repeated_cityIDs_codec);
    this.nodeInfos_.WriteTo(output, CityNodeInfosResponse._repeated_nodeInfos_codec);
    if (this.ChestlingCount != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.ChestlingCount);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.CurNodeID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.CurNodeID);
    int size = num + this.cityIDs_.CalculateSize(CityNodeInfosResponse._repeated_cityIDs_codec) + this.nodeInfos_.CalculateSize(CityNodeInfosResponse._repeated_nodeInfos_codec);
    if (this.ChestlingCount != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ChestlingCount);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CityNodeInfosResponse other)
  {
    if (other == null)
      return;
    if (other.CurNodeID != 0)
      this.CurNodeID = other.CurNodeID;
    this.cityIDs_.Add((IEnumerable<int>) other.cityIDs_);
    this.nodeInfos_.Add((IEnumerable<NodeInfo>) other.nodeInfos_);
    if (other.ChestlingCount != 0)
      this.ChestlingCount = other.ChestlingCount;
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
          this.CurNodeID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
        case 18:
          this.cityIDs_.AddEntriesFrom(input, CityNodeInfosResponse._repeated_cityIDs_codec);
          continue;
        case 26:
          this.nodeInfos_.AddEntriesFrom(input, CityNodeInfosResponse._repeated_nodeInfos_codec);
          continue;
        case 32 /*0x20*/:
          this.ChestlingCount = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
