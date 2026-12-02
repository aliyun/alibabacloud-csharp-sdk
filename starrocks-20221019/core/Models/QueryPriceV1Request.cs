// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Starrocks20221019.Models
{
    public class QueryPriceV1Request : TeaModel {
        /// <summary>
        /// <para>The agent compute group.</para>
        /// </summary>
        [NameInMap("AgentNodeGroup")]
        [Validation(Required=false)]
        public QueryPriceV1RequestAgentNodeGroup AgentNodeGroup { get; set; }
        public class QueryPriceV1RequestAgentNodeGroup : TeaModel {
            /// <summary>
            /// <para>The number of compute units (CUs). A CU is the basic metering unit of the service. 1 CU = 1 vCPU + 4 GiB of memory.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("cu")]
            [Validation(Required=false)]
            public int? Cu { get; set; }

        }

        /// <summary>
        /// <para>The backend (BE) or compute node (CN) compute groups.</para>
        /// </summary>
        [NameInMap("BackendNodeGroups")]
        [Validation(Required=false)]
        public List<QueryPriceV1RequestBackendNodeGroups> BackendNodeGroups { get; set; }
        public class QueryPriceV1RequestBackendNodeGroups : TeaModel {
            /// <summary>
            /// <para>The number of CUs. A CU is the basic metering unit of the service. 1 CU = 1 vCPU + 4 GiB of memory. If SpecType is set to the memory-enhanced instance family, 1 CU = 1 vCPU + 8 GiB of memory.</para>
            /// 
            /// <b>Example:</b>
            /// <para>8</para>
            /// </summary>
            [NameInMap("cu")]
            [Validation(Required=false)]
            public string Cu { get; set; }

            /// <summary>
            /// <para>The number of disks.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("diskNumber")]
            [Validation(Required=false)]
            public int? DiskNumber { get; set; }

            /// <summary>
            /// <para>The disk type of the compute group. Set this parameter to essd for dual-disk KV compute groups.</para>
            /// 
            /// <b>Example:</b>
            /// <para>essd</para>
            /// </summary>
            [NameInMap("diskType")]
            [Validation(Required=false)]
            public string DiskType { get; set; }

            /// <summary>
            /// <para>The instance type of the local SSD for the node group. This parameter is valid only when the instance is ECS-based and SpecType is set to localSSD or bigData.</para>
            /// 
            /// <b>Example:</b>
            /// <para>local_ssd_4_4xlarge</para>
            /// </summary>
            [NameInMap("localStorageInstanceType")]
            [Validation(Required=false)]
            public string LocalStorageInstanceType { get; set; }

            /// <summary>
            /// <para>The name of the compute group. Use default_warehouse for the first compute group, and use unique names for other compute groups.</para>
            /// 
            /// <b>Example:</b>
            /// <para>analytics</para>
            /// </summary>
            [NameInMap("nodeGroupName")]
            [Validation(Required=false)]
            public string NodeGroupName { get; set; }

            /// <summary>
            /// <para>The number of nodes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("residentNodeNumber")]
            [Validation(Required=false)]
            public int? ResidentNodeNumber { get; set; }

            /// <summary>
            /// <para>The specification type of the compute group. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>standard: Standard Edition.</description></item>
            /// <item><description>localSSD: local SSD.</description></item>
            /// <item><description>bigData: large-capacity storage.</description></item>
            /// <item><description>ramEnhanced: memory-enhanced instance family.</description></item>
            /// <item><description>networkEnhanced: network-enhanced.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>standard</para>
            /// </summary>
            [NameInMap("specType")]
            [Validation(Required=false)]
            public string SpecType { get; set; }

            /// <summary>
            /// <para>The performance level (PL) of the cloud disk. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>pl0: up to 10,000 random read/write IOPS per disk.</description></item>
            /// <item><description>pl1: up to 50,000 random read/write IOPS per disk.</description></item>
            /// <item><description>pl2: up to 100,000 random read/write IOPS per disk.</description></item>
            /// <item><description>pl3: up to 1,000,000 random read/write IOPS per disk.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>pl1</para>
            /// </summary>
            [NameInMap("storagePerformanceLevel")]
            [Validation(Required=false)]
            public string StoragePerformanceLevel { get; set; }

            /// <summary>
            /// <para>The storage size. Unit: GiB.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("storageSize")]
            [Validation(Required=false)]
            public int? StorageSize { get; set; }

            /// <summary>
            /// <para>The number of write-ahead log (WAL) disks per node in a dual-disk KV compute group. Specify this parameter only when the target version supports dual disks.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("walDiskNumber")]
            [Validation(Required=false)]
            public int? WalDiskNumber { get; set; }

            /// <summary>
            /// <para>The ESSD performance level of the WAL disks in a dual-disk KV compute group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PL1</para>
            /// </summary>
            [NameInMap("walStoragePerformanceLevel")]
            [Validation(Required=false)]
            public string WalStoragePerformanceLevel { get; set; }

            /// <summary>
            /// <para>The capacity of a single WAL disk in a dual-disk KV compute group. Unit: GiB.</para>
            /// 
            /// <b>Example:</b>
            /// <para>50</para>
            /// </summary>
            [NameInMap("walStorageSize")]
            [Validation(Required=false)]
            public int? WalStorageSize { get; set; }

            /// <summary>
            /// <para>The type of the new compute group. If this parameter is not specified, the pricing is calculated based on the GENERAL type. KV indicates a row-store compute group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>KV</para>
            /// </summary>
            [NameInMap("warehouseType")]
            [Validation(Required=false)]
            public string WarehouseType { get; set; }

        }

        /// <summary>
        /// <para>The subscription duration. This parameter is valid only when PayType is set to prePaid.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Duration")]
        [Validation(Required=false)]
        public int? Duration { get; set; }

        /// <summary>
        /// <para>The frontend (FE) node groups.</para>
        /// </summary>
        [NameInMap("FrontendNodeGroups")]
        [Validation(Required=false)]
        public List<QueryPriceV1RequestFrontendNodeGroups> FrontendNodeGroups { get; set; }
        public class QueryPriceV1RequestFrontendNodeGroups : TeaModel {
            /// <summary>
            /// <para>The number of compute units (CUs). A CU is the basic metering unit of the service. 1 CU = 1 vCPU + 4 GiB of memory.</para>
            /// 
            /// <b>Example:</b>
            /// <para>8</para>
            /// </summary>
            [NameInMap("cu")]
            [Validation(Required=false)]
            public string Cu { get; set; }

            /// <summary>
            /// <para>The number of disks.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("diskNumber")]
            [Validation(Required=false)]
            public int? DiskNumber { get; set; }

            /// <summary>
            /// <para>The instance type of the local SSD. You do not need to set this parameter for FE compute groups.</para>
            /// 
            /// <b>Example:</b>
            /// <para>null</para>
            /// </summary>
            [NameInMap("localStorageInstanceType")]
            [Validation(Required=false)]
            public string LocalStorageInstanceType { get; set; }

            /// <summary>
            /// <para>The number of nodes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("residentNodeNumber")]
            [Validation(Required=false)]
            public int? ResidentNodeNumber { get; set; }

            /// <summary>
            /// <para>The specification type of the compute group. Only the standard type is supported.</para>
            /// 
            /// <b>Example:</b>
            /// <para>standard</para>
            /// </summary>
            [NameInMap("specType")]
            [Validation(Required=false)]
            public string SpecType { get; set; }

            /// <summary>
            /// <para>The performance level (PL) of the cloud disk. Only pl1 is supported, which provides a maximum of 50,000 random read/write IOPS per disk.</para>
            /// 
            /// <b>Example:</b>
            /// <para>pl1</para>
            /// </summary>
            [NameInMap("storagePerformanceLevel")]
            [Validation(Required=false)]
            public string StoragePerformanceLevel { get; set; }

            /// <summary>
            /// <para>The storage size. Unit: GiB.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("storageSize")]
            [Validation(Required=false)]
            public int? StorageSize { get; set; }

        }

        /// <summary>
        /// <para>The Observer compute groups.</para>
        /// </summary>
        [NameInMap("ObserverNodeGroups")]
        [Validation(Required=false)]
        public List<QueryPriceV1RequestObserverNodeGroups> ObserverNodeGroups { get; set; }
        public class QueryPriceV1RequestObserverNodeGroups : TeaModel {
            /// <summary>
            /// <para>The number of compute units (CUs). A CU is the basic metering unit of the service. 1 CU = 1 vCPU + 4 GiB of memory.</para>
            /// 
            /// <b>Example:</b>
            /// <para>8</para>
            /// </summary>
            [NameInMap("cu")]
            [Validation(Required=false)]
            public string Cu { get; set; }

            /// <summary>
            /// <para>The number of disks.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("diskNumber")]
            [Validation(Required=false)]
            public int? DiskNumber { get; set; }

            /// <summary>
            /// <para>The instance type of the local SSD. You do not need to set this parameter for Observer compute groups.</para>
            /// 
            /// <b>Example:</b>
            /// <para>null</para>
            /// </summary>
            [NameInMap("localStorageInstanceType")]
            [Validation(Required=false)]
            public string LocalStorageInstanceType { get; set; }

            /// <summary>
            /// <para>The number of nodes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("residentNodeNumber")]
            [Validation(Required=false)]
            public int? ResidentNodeNumber { get; set; }

            /// <summary>
            /// <para>The specification type of the compute group. Only the standard type is supported.</para>
            /// 
            /// <b>Example:</b>
            /// <para>standard</para>
            /// </summary>
            [NameInMap("specType")]
            [Validation(Required=false)]
            public string SpecType { get; set; }

            /// <summary>
            /// <para>The performance level (PL) of the cloud disk. Only pl1 is supported, which provides a maximum of 50,000 random read/write IOPS per disk.</para>
            /// 
            /// <b>Example:</b>
            /// <para>pl1</para>
            /// </summary>
            [NameInMap("storagePerformanceLevel")]
            [Validation(Required=false)]
            public string StoragePerformanceLevel { get; set; }

            /// <summary>
            /// <para>The storage size. Unit: GiB.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("storageSize")]
            [Validation(Required=false)]
            public int? StorageSize { get; set; }

        }

        /// <summary>
        /// <para>The instance edition. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>trial: Trial Edition.</description></item>
        /// <item><description>official: Standard Edition.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>official</para>
        /// </summary>
        [NameInMap("PackageType")]
        [Validation(Required=false)]
        public string PackageType { get; set; }

        /// <summary>
        /// <para>The billing method. Valid values:</para>
        /// <ol>
        /// <item><description>prePaid: subscription.</description></item>
        /// <item><description>postPaid: pay-as-you-go.</description></item>
        /// </ol>
        /// 
        /// <b>Example:</b>
        /// <para>prePaid</para>
        /// </summary>
        [NameInMap("PayType")]
        [Validation(Required=false)]
        public string PayType { get; set; }

        /// <summary>
        /// <para>The unit of the subscription duration. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Month</description></item>
        /// <item><description>Year</description></item>
        /// </list>
        /// This parameter is valid only when PayType is set to prePaid.
        /// 
        /// <b>Example:</b>
        /// <para>Month</para>
        /// </summary>
        [NameInMap("PricingCycle")]
        [Validation(Required=false)]
        public string PricingCycle { get; set; }

        /// <summary>
        /// <para>The ID of the coupon.</para>
        /// 
        /// <b>Example:</b>
        /// <para>youhuiquan_12378dfj6</para>
        /// </summary>
        [NameInMap("PromotionOptionNo")]
        [Validation(Required=false)]
        public string PromotionOptionNo { get; set; }

        /// <summary>
        /// <para>The region ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The running mode of the cluster. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>shared_nothing: shared-nothing architecture.</description></item>
        /// <item><description>shared_data: shared-data architecture.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>shared_data</para>
        /// </summary>
        [NameInMap("RunMode")]
        [Validation(Required=false)]
        public string RunMode { get; set; }

    }

}
