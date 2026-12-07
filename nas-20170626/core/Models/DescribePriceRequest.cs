// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.NAS20170626.Models
{
    public class DescribePriceRequest : TeaModel {
        /// <summary>
        /// <para>The capacity of the file system. Unit: GiB. The value must be a positive integer and meet the capacity constraints (minimum, maximum, and step size) of the corresponding StorageType.</para>
        /// <para>The minimum capacity is 500 GiB for General-purpose NAS, 100 GiB for Extreme NAS, and 10240 GiB for General-purpose CPFS. For CPFS for Lingjun, the capacity tiers vary based on StorageType. You can call DescribeSpecifications to query the capacity tiers.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>500</para>
        /// </summary>
        [NameInMap("Capacity")]
        [Validation(Required=false)]
        public long? Capacity { get; set; }

        /// <summary>
        /// <para>Specifies whether to perform a trial calculation (lightweight price inquiry). Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Trial calculation mode. Only the display price is returned as an estimated bill. Price.Order.OrderLines.ModuleInstance and Price.Rules are empty arrays. This mode is applicable to pure display scenarios such as calculators.</description></item>
        /// <item><description>false (default): Order price inquiry mode. The pricing result is completely consistent with the order placement process, and the billing module details and discount rules are returned.</description></item>
        /// </list>
        /// <para>Neither mode verifies inventory.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("DryRun")]
        [Validation(Required=false)]
        public bool? DryRun { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable lifecycle management rules. Default value: false. This parameter is supported only for Capacity NAS.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("EnableLifecycleRules")]
        [Validation(Required=false)]
        public bool? EnableLifecycleRules { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the recycle bin feature. Default value: false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("EnableRecycleBin")]
        [Validation(Required=false)]
        public bool? EnableRecycleBin { get; set; }

        /// <summary>
        /// <para>The encryption type of the file system. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>0 (default): Not encrypted.</description></item>
        /// <item><description>1: NAS-managed key. Supported when FileSystemType is set to standard or extreme.</description></item>
        /// <item><description>2: Custom Key (KMS). Supported when FileSystemType is set to standard or extreme.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("EncryptType")]
        [Validation(Required=false)]
        public int? EncryptType { get; set; }

        /// <summary>
        /// <para>The file system type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>standard: General-purpose NAS.</description></item>
        /// <item><description>extreme: Extreme NAS.</description></item>
        /// <item><description>cpfs: General-purpose CPFS.</description></item>
        /// <item><description>bmcpfs: CPFS for Lingjun.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>standard</para>
        /// </summary>
        [NameInMap("FileSystemType")]
        [Validation(Required=false)]
        public string FileSystemType { get; set; }

        /// <summary>
        /// <para>The cluster ID (high-performance network zone). This parameter is required when FileSystemType is set to bmcpfs. You can call DescribeSpecifications to query the available values.</para>
        /// 
        /// <b>Example:</b>
        /// <para>B1</para>
        /// </summary>
        [NameInMap("HpnZone")]
        [Validation(Required=false)]
        public string HpnZone { get; set; }

        /// <summary>
        /// <para>The file transfer protocol type.</para>
        /// <list type="bullet">
        /// <item><description>If FileSystemType is set to standard, valid values are NFS and SMB.</description></item>
        /// <item><description>If FileSystemType is set to extreme, the valid value is NFS.</description></item>
        /// <item><description>If FileSystemType is set to cpfs or bmcpfs, the valid value is cpfs.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>NFS</para>
        /// </summary>
        [NameInMap("ProtocolType")]
        [Validation(Required=false)]
        public string ProtocolType { get; set; }

        /// <summary>
        /// <para>The read cache capacity.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10240</para>
        /// </summary>
        [NameInMap("ReadCacheCapacity")]
        [Validation(Required=false)]
        public long? ReadCacheCapacity { get; set; }

        /// <summary>
        /// <para>The region ID.</para>
        /// <para>You can call DescribeRegions to query the most recent region list.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The storage type. The valid values vary based on the file system type:</para>
        /// <list type="bullet">
        /// <item><description>If FileSystemType is set to standard, valid values are Performance, Capacity, Premium, and AgenticFS.</description></item>
        /// <item><description>If FileSystemType is set to extreme, valid values are Standard and Advanced.</description></item>
        /// <item><description>If FileSystemType is set to cpfs, valid values are Standard, Advanced, Economic, and different baseline specifications.</description></item>
        /// <item><description>If FileSystemType is set to bmcpfs, valid values are storage specifications for CPFS for Lingjun.</description></item>
        /// </list>
        /// <para>You can call DescribeSpecifications to query the available storage types for the current configurations.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Capacity</para>
        /// </summary>
        [NameInMap("StorageType")]
        [Validation(Required=false)]
        public string StorageType { get; set; }

        /// <summary>
        /// <para>The zone ID.</para>
        /// <para>You can call DescribeZones to query the zone list. If this parameter is not specified, the price is queried based on the RegionId dimension.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou-a</para>
        /// </summary>
        [NameInMap("ZoneId")]
        [Validation(Required=false)]
        public string ZoneId { get; set; }

    }

}
