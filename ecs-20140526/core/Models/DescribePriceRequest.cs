// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ecs20140526.Models
{
    public class DescribePriceRequest : TeaModel {
        [NameInMap("DataDisk")]
        [Validation(Required=false)]
        public List<DescribePriceRequestDataDisk> DataDisk { get; set; }
        public class DescribePriceRequestDataDisk : TeaModel {
            /// <summary>
            /// <para>The category of data disk N. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>cloud: basic disk.</description></item>
            /// <item><description>cloud_efficiency: ultra disk.</description></item>
            /// <item><description>cloud_ssd: standard SSD.</description></item>
            /// <item><description>ephemeral_ssd: local SSD.</description></item>
            /// <item><description>cloud_essd: enterprise SSD.</description></item>
            /// <item><description>cloud_auto: ESSD AutoPL disk.
            /// &lt;props=&quot;china&quot;&gt;</description></item>
            /// <item><description>cloud_essd_entry: ESSD Entry disk.</description></item>
            /// </list>
            /// <para>Valid values of N: 1 to 16.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cloud_ssd</para>
            /// </summary>
            [NameInMap("Category")]
            [Validation(Required=false)]
            public string Category { get; set; }

            /// <summary>
            /// <para>The performance level of data disk N when the disk is an ESSD. This parameter takes effect only when <c>DataDisk.N.Category</c> is set to <c>cloud_essd</c>. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>PL0.</description></item>
            /// <item><description>PL1 (default).</description></item>
            /// <item><description>PL2.</description></item>
            /// <item><description>PL3.</description></item>
            /// </list>
            /// <para>Valid values of N: 1 to 16.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PL1</para>
            /// </summary>
            [NameInMap("PerformanceLevel")]
            [Validation(Required=false)]
            public string PerformanceLevel { get; set; }

            /// <summary>
            /// <para>The size of data disk N. Unit: GiB. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para>cloud: 5 to 2000.</para>
            /// </description></item>
            /// <item><description><para>cloud_efficiency: 20 to 32768.</para>
            /// </description></item>
            /// <item><description><para>cloud_ssd: 20 to 32768.</para>
            /// </description></item>
            /// <item><description><para>cloud_auto: 1 to 32768.
            /// &lt;props=&quot;china&quot;&gt;</para>
            /// </description></item>
            /// <item><description><para>cloud_essd_entry: 10 to 32768.</para>
            /// </description></item>
            /// <item><description><para>cloud_essd: The valid values vary based on the value of <c>DataDisk.N.PerformanceLevel</c>.	</para>
            /// <list type="bullet">
            /// <item><description>PL0: 1 to 32768.</description></item>
            /// <item><description>PL1: 20 to 32768.</description></item>
            /// <item><description>PL2: 461 to 32768.</description></item>
            /// <item><description>PL3: 1261 to 32768.</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><para>ephemeral_ssd: 5 to 800.</para>
            /// </description></item>
            /// </list>
            /// <para>Valid values of N: 1 to 16.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2000</para>
            /// </summary>
            [NameInMap("Size")]
            [Validation(Required=false)]
            public long? Size { get; set; }

            /// <summary>
            /// <para>The provisioned read and write IOPS of the ESSD AutoPL disk. Valid values: 0 to min{50,000, 1000 × Capacity - Baseline performance}.</para>
            /// <para>Baseline performance = min{1,800 + 50 × Capacity, 50,000}.</para>
            /// <remarks>
            /// <para>This parameter is supported only when <c>DiskCategory</c> is set to <c>cloud_auto</c>. For more information, see <a href="https://help.aliyun.com/document_detail/368372.html">ESSD AutoPL disks</a>.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>40000</para>
            /// </summary>
            [NameInMap("ProvisionedIops")]
            [Validation(Required=false)]
            public long? ProvisionedIops { get; set; }

            /// <summary>
            /// <para>The ID of the dedicated block storage cluster. If you want to use disk resources in a dedicated block storage cluster as data disks, set this parameter.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dbsc-j5e1sf2vaf5he8m2****</para>
            /// </summary>
            [NameInMap("StorageClusterId")]
            [Validation(Required=false)]
            public string StorageClusterId { get; set; }

        }

        [NameInMap("SchedulerOptions")]
        [Validation(Required=false)]
        public DescribePriceRequestSchedulerOptions SchedulerOptions { get; set; }
        public class DescribePriceRequestSchedulerOptions : TeaModel {
            /// <summary>
            /// <para>This parameter takes effect only when the ResourceType parameter is set to instance.</para>
            /// <para>The ID of the dedicated host. You can call the <a href="https://help.aliyun.com/document_detail/134242.html">DescribeDedicatedHosts</a> operation to query the list of dedicated host IDs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dh-bp67acfmxazb4p****</para>
            /// </summary>
            [NameInMap("DedicatedHostId")]
            [Validation(Required=false)]
            public string DedicatedHostId { get; set; }

            /// <summary>
            /// <para>The deployment set policy. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Availability: high availability policy.</description></item>
            /// <item><description>AvailabilityGroup: deployment set group high availability policy.</description></item>
            /// <item><description>LowLatency: low network latency policy.</description></item>
            /// <item><description>ProximityLooseDispersion: proximity loose dispersion policy.</description></item>
            /// </list>
            /// <remarks>
            /// <para>The API response includes the price details for <c>&quot;Resource&quot;: &quot;deploymentSet&quot;</c> only when the policy is set to ProximityLooseDispersion. Other deployment set policies are free of charge, so the API response does not include the price information for <c>&quot;Resource&quot;: &quot;deploymentSet&quot;</c>.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>ProximityLooseDispersion</para>
            /// </summary>
            [NameInMap("DeploymentSetStrategy")]
            [Validation(Required=false)]
            public string DeploymentSetStrategy { get; set; }

        }

        [NameInMap("SystemDisk")]
        [Validation(Required=false)]
        public DescribePriceRequestSystemDisk SystemDisk { get; set; }
        public class DescribePriceRequestSystemDisk : TeaModel {
            /// <summary>
            /// <para>The category of the system disk. When you query the price of the system disk, you must specify the <c>ImageId</c> parameter. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>cloud: basic disk.</description></item>
            /// <item><description>cloud_efficiency: ultra disk.</description></item>
            /// <item><description>cloud_ssd: standard SSD.</description></item>
            /// <item><description>ephemeral_ssd: local SSD.</description></item>
            /// <item><description>cloud_essd: enterprise SSD.</description></item>
            /// <item><description>cloud_auto: ESSD AutoPL disk.
            /// &lt;props=&quot;china&quot;&gt;</description></item>
            /// <item><description>cloud_essd_entry: ESSD Entry disk.</description></item>
            /// </list>
            /// <para>Default values:</para>
            /// <list type="bullet">
            /// <item><description>When the InstanceType parameter is set to a retired instance type and the <c>IoOptimized</c> parameter is set to <c>none</c>, the default value is <c>cloud</c>.</description></item>
            /// <item><description>In other cases, the default value is <c>cloud_efficiency</c>.&lt;props=&quot;china&quot;&gt; After January 30, 2026, for instance types that support only cloud_essd, the default value is changed from cloud_efficiency to cloud_essd PL0. For more information, see <a href="https://www.aliyun.com/notice/117844">Announcement</a>.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>cloud_ssd</para>
            /// </summary>
            [NameInMap("Category")]
            [Validation(Required=false)]
            public string Category { get; set; }

            /// <summary>
            /// <para>The performance level of the system disk when the system disk is an enterprise SSD. This parameter takes effect only when the <c>SystemDiskCategory</c> parameter is set to <c>cloud_essd</c>. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>PL0.</description></item>
            /// <item><description>PL1 (default).</description></item>
            /// <item><description>PL2.</description></item>
            /// <item><description>PL3.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>PL1</para>
            /// </summary>
            [NameInMap("PerformanceLevel")]
            [Validation(Required=false)]
            public string PerformanceLevel { get; set; }

            /// <summary>
            /// <para>The size of the system disk. Unit: GiB. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Basic disk: 20 to 500.</description></item>
            /// <item><description>Enterprise SSD:<list type="bullet">
            /// <item><description>PL0: 1 to 2048.</description></item>
            /// <item><description>PL1: 20 to 2048.</description></item>
            /// <item><description>PL2: 461 to 2048.</description></item>
            /// <item><description>PL3: 1261 to 2048.</description></item>
            /// </list>
            /// </description></item>
            /// <item><description>ESSD AutoPL disk: 1 to 2048.</description></item>
            /// <item><description>Other disk categories: 20 to 2048.</description></item>
            /// </list>
            /// <para>Default value: the maximum value between 20 and the size of the image specified by the ImageId parameter.</para>
            /// 
            /// <b>Example:</b>
            /// <para>80</para>
            /// </summary>
            [NameInMap("Size")]
            [Validation(Required=false)]
            public int? Size { get; set; }

            /// <summary>
            /// <para>The ID of the dedicated block storage cluster. If you want to use a disk in a dedicated block storage cluster as the system disk, specify this parameter.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dbsc-j5e1sf2vaf5he8m2****</para>
            /// </summary>
            [NameInMap("StorageClusterId")]
            [Validation(Required=false)]
            public string StorageClusterId { get; set; }

        }

        /// <summary>
        /// <para>The number of Elastic Compute Service (ECS) instances with specified configurations that you want to purchase in batch. Valid values: 1 to 1000.</para>
        /// <para>Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Amount")]
        [Validation(Required=false)]
        public int? Amount { get; set; }

        /// <summary>
        /// <para>The total number of elasticity assurances. Valid value: Unlimited. Currently, only the unlimited mode within the effective period of the service is supported.</para>
        /// <para>Default value: Unlimited.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Unlimited</para>
        /// </summary>
        [NameInMap("AssuranceTimes")]
        [Validation(Required=false)]
        public string AssuranceTimes { get; set; }

        /// <summary>
        /// <para>The capacity. Unit: GiB.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1024</para>
        /// </summary>
        [NameInMap("Capacity")]
        [Validation(Required=false)]
        public int? Capacity { get; set; }

        /// <summary>
        /// <para>The dedicated host type. You can call the <a href="https://help.aliyun.com/document_detail/134240.html">DescribeDedicatedHostTypes</a> operation to query the most recent dedicated host type list.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ddh.c5</para>
        /// </summary>
        [NameInMap("DedicatedHostType")]
        [Validation(Required=false)]
        public string DedicatedHostType { get; set; }

        /// <summary>
        /// <para>This parameter takes effect only when the ResourceType parameter is set to instance.</para>
        /// <para>The image ID, which specifies the runtime environment to be loaded when the instance is started. You can call the <a href="https://help.aliyun.com/document_detail/25534.html">DescribeImages</a> operation to query the available image resources. If you do not specify this parameter, the prices of Linux images are queried by default.</para>
        /// 
        /// <b>Example:</b>
        /// <para>centos_7_05_64_20G_alibase_20181212.vhd</para>
        /// </summary>
        [NameInMap("ImageId")]
        [Validation(Required=false)]
        public string ImageId { get; set; }

        /// <summary>
        /// <para>The total number of instances to be reserved within an instance type.</para>
        /// <para>Valid values: 1 to 1000.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("InstanceAmount")]
        [Validation(Required=false)]
        public int? InstanceAmount { get; set; }

        /// <summary>
        /// <para>The total number of vCPUs for instances supported by the elasticity assurance. When you call the API operation, the system calculates the number of instances to be supported by the elasticity assurance based on the specified InstanceType parameter and rounds up the result.</para>
        /// <remarks>
        /// <para>When you call the API operation to query the price of an elasticity assurance, you can specify only one of the InstanceCpuCoreCount and InstanceAmount parameters.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1024</para>
        /// </summary>
        [NameInMap("InstanceCpuCoreCount")]
        [Validation(Required=false)]
        public int? InstanceCpuCoreCount { get; set; }

        /// <summary>
        /// <para>The network type of the instance. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>vpc: VPC.</description></item>
        /// <item><description>classic: classic network. The classic network is discontinued. For more information, see <a href="https://help.aliyun.com/document_detail/2833134.html">Discontinuation notice</a>.</description></item>
        /// </list>
        /// <para>Default value: vpc.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vpc</para>
        /// </summary>
        [NameInMap("InstanceNetworkType")]
        [Validation(Required=false)]
        public string InstanceNetworkType { get; set; }

        /// <summary>
        /// <para>The instance type. When the <c>ResourceType</c> parameter is set to <c>instance</c>, you must specify this parameter. For more information, see <a href="https://help.aliyun.com/document_detail/25378.html">Instance families</a>. You can also call the <a href="https://help.aliyun.com/document_detail/25620.html">DescribeInstanceTypes</a> operation to obtain the most recent instance type list.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ecs.g6.large</para>
        /// </summary>
        [NameInMap("InstanceType")]
        [Validation(Required=false)]
        public string InstanceType { get; set; }

        /// <summary>
        /// <para>The instance type. Currently, only a single instance type can be specified for the unlimited assurance service.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;ecs.t6-c1m1.large&quot;]</para>
        /// </summary>
        [NameInMap("InstanceTypeList")]
        [Validation(Required=false)]
        public List<string> InstanceTypeList { get; set; }

        /// <summary>
        /// <para>The billing method for network bandwidth. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>PayByBandwidth: pay-by-bandwidth.</description></item>
        /// <item><description>PayByTraffic: pay-by-traffic.</description></item>
        /// </list>
        /// <para>Default value: PayByTraffic.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PayByTraffic</para>
        /// </summary>
        [NameInMap("InternetChargeType")]
        [Validation(Required=false)]
        public string InternetChargeType { get; set; }

        /// <summary>
        /// <para>The maximum outbound public bandwidth. Unit: Mbit/s. Valid values: 0 to 100.</para>
        /// <para>Default value: 0.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("InternetMaxBandwidthOut")]
        [Validation(Required=false)]
        public int? InternetMaxBandwidthOut { get; set; }

        /// <summary>
        /// <para>Specifies whether the queried instance is an I/O optimized instance. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>none: The instance is not I/O optimized.</description></item>
        /// <item><description>optimized: The instance is I/O optimized.</description></item>
        /// </list>
        /// <para>When the InstanceType parameter is set to a <a href="https://help.aliyun.com/document_detail/55263.html">Generation I</a> instance type, the default value is none.</para>
        /// <para>When the InstanceType parameter is set to a non-<a href="https://help.aliyun.com/document_detail/55263.html">Generation I</a> instance type, the default value is optimized.</para>
        /// 
        /// <b>Example:</b>
        /// <para>optimized</para>
        /// </summary>
        [NameInMap("IoOptimized")]
        [Validation(Required=false)]
        public string IoOptimized { get; set; }

        /// <summary>
        /// <para>The Internet service provider. Valid values: </para>
        /// <list type="bullet">
        /// <item><description>cmcc: China Mobile.</description></item>
        /// <item><description>telecom: China Telecom.</description></item>
        /// <item><description>unicom: China Unicom.</description></item>
        /// <item><description>multiCarrier: multi-ISP.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>cmcc</para>
        /// </summary>
        [NameInMap("Isp")]
        [Validation(Required=false)]
        public string Isp { get; set; }

        /// <summary>
        /// <para>The payment type of the reserved instance. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>No Upfront: no upfront.</description></item>
        /// <item><description>Partial Upfront: partial upfront.</description></item>
        /// <item><description>All Upfront: all upfront.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>All Upfront</para>
        /// </summary>
        [NameInMap("OfferingType")]
        [Validation(Required=false)]
        public string OfferingType { get; set; }

        [NameInMap("OwnerAccount")]
        [Validation(Required=false)]
        public string OwnerAccount { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        /// <summary>
        /// <para>The billing cycle of the Elastic Compute Service (ECS) instance. Valid values:</para>
        /// <para>&lt;props=&quot;china&quot;&gt;</para>
        /// <list type="bullet">
        /// <item><description>When the PriceUnit parameter is set to Month: 1 to 9.</description></item>
        /// <item><description>When the PriceUnit parameter is set to Year: 1 to 5.</description></item>
        /// <item><description>When the PriceUnit parameter is set to Hour: 1.</description></item>
        /// <item><description>When the PriceUnit parameter is set to Week: 1 to 4.</description></item>
        /// </list>
        /// <para>&lt;props=&quot;intl&quot;&gt;</para>
        /// <list type="bullet">
        /// <item><description>When the PriceUnit parameter is set to Month: 1 to 9.</description></item>
        /// <item><description>When the PriceUnit parameter is set to Year: 1 to 5.</description></item>
        /// <item><description>When the PriceUnit parameter is set to Hour: 1.</description></item>
        /// </list>
        /// <para>Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Period")]
        [Validation(Required=false)]
        public int? Period { get; set; }

        /// <summary>
        /// <para>The operating system type of the image used by the instance. Valid values: </para>
        /// <list type="bullet">
        /// <item><description>Windows: Windows Server operating systems.</description></item>
        /// <item><description>Linux: Linux and Unix-like operating systems.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Linux</para>
        /// </summary>
        [NameInMap("Platform")]
        [Validation(Required=false)]
        public string Platform { get; set; }

        /// <summary>
        /// <para>The unit of the billing cycle for Elastic Compute Service (ECS). Valid values:</para>
        /// <para>&lt;props=&quot;china&quot;&gt;</para>
        /// <list type="bullet">
        /// <item><description>Month: monthly billing.</description></item>
        /// <item><description>Year: yearly billing.</description></item>
        /// <item><description>Hour (default): hourly billing.</description></item>
        /// <item><description>Week: weekly billing.</description></item>
        /// </list>
        /// <para>&lt;props=&quot;intl&quot;&gt;</para>
        /// <list type="bullet">
        /// <item><description>Month: monthly billing.</description></item>
        /// <item><description>Year: yearly billing.</description></item>
        /// <item><description>Hour (default): hourly billing.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Year</para>
        /// </summary>
        [NameInMap("PriceUnit")]
        [Validation(Required=false)]
        public string PriceUnit { get; set; }

        /// <summary>
        /// <para>The recurrence rules for the scheduled elasticity assurance.</para>
        /// <para>&lt;props=&quot;china&quot;&gt;</para>
        /// <remarks>
        /// <para>The scheduled elasticity assurance feature is available only in specific regions and for specific users. If you want to use this feature, <a href="https://selfservice.console.aliyun.com/ticket/createIndex">submit a ticket</a>.</para>
        /// </remarks>
        /// <para>&lt;props=&quot;intl&quot;&gt;</para>
        /// <remarks>
        /// <para>The scheduled elasticity assurance feature is available only in specific regions and for specific users. If you want to use this feature, <a href="https://smartservice.console.aliyun.com/service/create-ticket-intl">submit a ticket</a>.</para>
        /// </remarks>
        /// </summary>
        [NameInMap("RecurrenceRules")]
        [Validation(Required=false)]
        public List<DescribePriceRequestRecurrenceRules> RecurrenceRules { get; set; }
        public class DescribePriceRequestRecurrenceRules : TeaModel {
            /// <summary>
            /// <para>The end hour of the scheduled assurance. The value must be an exact hour.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("EndHour")]
            [Validation(Required=false)]
            public int? EndHour { get; set; }

            /// <summary>
            /// <para>The policy type of the recurrence rule. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Daily: repeats daily.</description></item>
            /// <item><description>Weekly: repeats weekly.</description></item>
            /// <item><description>Monthly: repeats monthly.</description></item>
            /// </list>
            /// <remarks>
            /// <para>You must specify both <c>RecurrenceType</c> and <c>RecurrenceValue</c>.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>Daily</para>
            /// </summary>
            [NameInMap("RecurrenceType")]
            [Validation(Required=false)]
            public string RecurrenceType { get; set; }

            /// <summary>
            /// <para>The execution value of the recurrence rule.</para>
            /// <list type="bullet">
            /// <item><description>If <c>RecurrenceType</c> is set to <c>Daily</c>, you can specify only one value. Valid values: 1 to 31. This value indicates the interval in days.</description></item>
            /// <item><description>If <c>RecurrenceType</c> is set to <c>Weekly</c>, you can specify multiple values separated by commas (,). The values 0, 1, 2, 3, 4, 5, and 6 represent Sunday, Monday, Tuesday, Wednesday, Thursday, Friday, and Saturday. For example, <c>1,2</c> indicates Monday and Tuesday.</description></item>
            /// <item><description>If <c>RecurrenceType</c> is set to <c>Monthly</c>, the format is <c>A-B</c>. Valid values of A and B: 1 to 31. B must be greater than or equal to A. For example, <c>1-5</c> indicates the 1st to the 5th day of each month.</description></item>
            /// </list>
            /// <remarks>
            /// <para>You must specify both <c>RecurrenceType</c> and <c>RecurrenceValue</c>.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("RecurrenceValue")]
            [Validation(Required=false)]
            public string RecurrenceValue { get; set; }

            /// <summary>
            /// <para>The start hour of the effective period for the scheduled assurance. The value must be an exact hour.</para>
            /// <remarks>
            /// <para>You must specify both StartHour and EndHour, and the difference between them must be at least 4 hours.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>4</para>
            /// </summary>
            [NameInMap("StartHour")]
            [Validation(Required=false)]
            public int? StartHour { get; set; }

        }

        /// <summary>
        /// <para>The region ID. You can call the <a href="https://help.aliyun.com/document_detail/25609.html">DescribeRegions</a> operation to query the most recent region list.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The type of the target resource. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>instance: queries the latest prices of ECS instances. When this value is used, you must specify the <c>InstanceType</c> parameter.</description></item>
        /// <item><description>disk: queries the latest prices of cloud disks. When this value is used, you must specify the <c>DataDisk.1.Category</c> and <c>DataDisk.1.Size</c> parameters.</description></item>
        /// <item><description>diskperformance: queries the latest prices of the provisioned performance of ESSD AutoPL disks. You must specify the <c>DataDisk.1.Category</c> and <c>DataDisk.1.ProvisionedIops</c> parameters.</description></item>
        /// <item><description>bandwidth: queries the latest prices of bandwidth.</description></item>
        /// <item><description>ddh: queries the latest prices of dedicated hosts.</description></item>
        /// <item><description>ElasticityAssurance: queries the prices of elasticity assurances. When this value is used, you must specify the <c>InstanceType</c> parameter.</description></item>
        /// <item><description>CapacityReservation: queries the prices of capacity reservations. When this value is used, you must specify the <c>InstanceType</c> parameter.</description></item>
        /// </list>
        /// <para>Default value: instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>instance</para>
        /// </summary>
        [NameInMap("ResourceType")]
        [Validation(Required=false)]
        public string ResourceType { get; set; }

        /// <summary>
        /// <para>The scope of the reserved instance. Valid values: </para>
        /// <list type="bullet">
        /// <item><description>Region: region-level. </description></item>
        /// <item><description>Zone: zone-level.</description></item>
        /// </list>
        /// <para>Default value: Region.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Zone</para>
        /// </summary>
        [NameInMap("Scope")]
        [Validation(Required=false)]
        public string Scope { get; set; }

        /// <summary>
        /// <para>The protection period of the spot instance. Unit: hours. Default value: 1. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>1: Alibaba Cloud guarantees that the spot instance runs for 1 hour after it is created and is not subject to automatic release. After 1 hour, the system automatically compares your bid with the marketplace price and checks resource inventory to determine whether to retain or revoke the spot instance.</description></item>
        /// <item><description>0: Alibaba Cloud does not guarantee that the spot instance runs for 1 hour after it is created. The system automatically compares your bid with the marketplace price and checks resource inventory to determine whether to retain or revoke the spot instance.</description></item>
        /// </list>
        /// <para>Alibaba Cloud sends a notification through an ECS system event 5 minutes before the spot instance is revoked. Spot instances support billing by the second. We recommend that you select an appropriate protection period based on the execution duration of your specific tasks.</para>
        /// <remarks>
        /// <para>This parameter takes effect only when SpotStrategy is set to SpotWithPriceLimit or SpotAsPriceGo.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("SpotDuration")]
        [Validation(Required=false)]
        public int? SpotDuration { get; set; }

        /// <summary>
        /// <para>The preemption policy for the pay-as-you-go instance. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>NoSpot: regular pay-as-you-go instance.</description></item>
        /// <item><description>SpotWithPriceLimit: spot instance with a specified maximum price.</description></item>
        /// <item><description>SpotAsPriceGo: spot instance for which the system automatically bids up to the pay-as-you-go price.</description></item>
        /// </list>
        /// <para>Default value: NoSpot.</para>
        /// <remarks>
        /// <para>This parameter takes effect only when <c>PriceUnit</c> is set to <c>Hour</c> and <c>Period</c> is set to <c>1</c>. The default value of <c>PriceUnit</c> is <c>Hour</c> and the default value of <c>Period</c> is <c>1</c>. Therefore, you do not need to specify <c>PriceUnit</c> and <c>Period</c> when you configure this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>NoSpot</para>
        /// </summary>
        [NameInMap("SpotStrategy")]
        [Validation(Required=false)]
        public string SpotStrategy { get; set; }

        /// <summary>
        /// <para>The effective period of the scheduled elasticity assurance service. Specify the time in the ISO 8601 standard in the yyyy-MM-ddTHH:mm:ssZ format. The time must be in UTC. For more information, see <a href="https://help.aliyun.com/document_detail/25696.html">ISO 8601</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2020-10-30T06:32:00Z</para>
        /// </summary>
        [NameInMap("StartTime")]
        [Validation(Required=false)]
        public string StartTime { get; set; }

        /// <summary>
        /// <para>The zone ID.</para>
        /// <remarks>
        /// <para>The prices of spot instances may vary across zones. When you query the prices of spot instances, we recommend that you specify ZoneId to query the prices in a specific zone.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hagzhou-i</para>
        /// </summary>
        [NameInMap("ZoneId")]
        [Validation(Required=false)]
        public string ZoneId { get; set; }

    }

}
