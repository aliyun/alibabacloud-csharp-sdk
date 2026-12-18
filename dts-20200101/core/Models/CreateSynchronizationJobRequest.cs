// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dts20200101.Models
{
    public class CreateSynchronizationJobRequest : TeaModel {
        [NameInMap("DestinationEndpoint")]
        [Validation(Required=false)]
        public CreateSynchronizationJobRequestDestinationEndpoint DestinationEndpoint { get; set; }
        public class CreateSynchronizationJobRequestDestinationEndpoint : TeaModel {
            /// <summary>
            /// <para>The instance type of the destination database. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>MySQL</b>: MySQL databases, including ApsaraDB RDS for MySQL instances and self-managed MySQL databases.</description></item>
            /// <item><description><b>PolarDB</b>: PolarDB clusters (only MySQL or engines compatible with Oracle syntax are supported).</description></item>
            /// <item><description><b>Redis</b>: Redis databases.</description></item>
            /// <item><description><b>MaxCompute</b>: MaxCompute instances.</description></item>
            /// </list>
            /// <remarks>
            /// <list type="bullet">
            /// <item><description>Default value: <b>MySQL</b>.</description></item>
            /// </list>
            /// </remarks>
            /// <list type="bullet">
            /// <item><description>For more information about the supported source and destination databases, see <a href="https://help.aliyun.com/document_detail/130744.html">Supported databases, initial synchronization types, and synchronization topology</a>.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>MySQL</para>
            /// </summary>
            [NameInMap("InstanceType")]
            [Validation(Required=false)]
            public string InstanceType { get; set; }

        }

        [NameInMap("SourceEndpoint")]
        [Validation(Required=false)]
        public CreateSynchronizationJobRequestSourceEndpoint SourceEndpoint { get; set; }
        public class CreateSynchronizationJobRequestSourceEndpoint : TeaModel {
            /// <summary>
            /// <para>The instance type of the source database. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>MySQL</b>: MySQL databases, including ApsaraDB RDS for MySQL instances and self-managed MySQL databases.</description></item>
            /// <item><description><b>PolarDB</b>: PolarDB clusters (only MySQL or engines compatible with Oracle syntax are supported).</description></item>
            /// <item><description><b>Redis</b>: Redis databases.</description></item>
            /// <item><description><b>DRDS</b>: cloud-native distributed database PolarDB-X 1.0.</description></item>
            /// </list>
            /// <remarks>
            /// <list type="bullet">
            /// <item><description>Default value: <b>MySQL</b>.</description></item>
            /// </list>
            /// </remarks>
            /// <list type="bullet">
            /// <item><description>For more information about the supported source and destination databases, see <a href="https://help.aliyun.com/document_detail/130744.html">Supported databases, initial synchronization types, and synchronization topology</a>.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>MySQL</para>
            /// </summary>
            [NameInMap("InstanceType")]
            [Validation(Required=false)]
            public string InstanceType { get; set; }

        }

        /// <summary>
        /// <para>The ID of the Alibaba Cloud account. You do not need to specify this parameter because it will be deprecated soon.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12323344****</para>
        /// </summary>
        [NameInMap("AccountId")]
        [Validation(Required=false)]
        public string AccountId { get; set; }

        /// <summary>
        /// <para>The client token that is used to ensure the idempotence of the request. You can use the client to generate the value, but you must ensure that it is unique among different requests. The token can contain only ASCII characters and cannot exceed 64 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0c593ea1-3bea-11e9-b96b-88e9fe63****</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The number of private custom ApsaraDB RDS instances attached to the source PolarDB-X instance. This parameter is required only when the <b>SourceEndpoint.InstanceType</b> parameter is set to <b>DRDS</b>. Default value: <b>1</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("DBInstanceCount")]
        [Validation(Required=false)]
        public int? DBInstanceCount { get; set; }

        /// <summary>
        /// <para>The region ID of the destination database. For more information, see <a href="https://help.aliyun.com/document_detail/141033.html">Supported regions</a>.</para>
        /// <remarks>
        /// <para>If the region specified by the <b>SourceRegion</b> parameter is Hong Kong (China) or outside China, you must specify the same region ID for this parameter.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("DestRegion")]
        [Validation(Required=false)]
        public string DestRegion { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public string OwnerId { get; set; }

        /// <summary>
        /// <para>The billing method. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>PrePaid</b>: upfront.</description></item>
        /// <item><description><b>PostPaid</b>: pay-as-you-go. This is the default value.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PostPaid</para>
        /// </summary>
        [NameInMap("PayType")]
        [Validation(Required=false)]
        public string PayType { get; set; }

        /// <summary>
        /// <para>The billing method of the upfront instance. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>Year</b>: yearly.</description></item>
        /// <item><description><b>Month</b>: monthly.</description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter is valid and required only when the <b>PayType</b> parameter is set to <b>PrePaid</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>Year</para>
        /// </summary>
        [NameInMap("Period")]
        [Validation(Required=false)]
        public string Period { get; set; }

        /// <summary>
        /// <para>The region ID of the data synchronization instance. The value must be the same as the value of the <b>DestRegion</b> parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The ID of the resource group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-acfmzawhxxc****</para>
        /// </summary>
        [NameInMap("ResourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        /// <summary>
        /// <para>The region ID of the source database. For more information, see <a href="https://help.aliyun.com/document_detail/141033.html">Supported regions</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("SourceRegion")]
        [Validation(Required=false)]
        public string SourceRegion { get; set; }

        /// <summary>
        /// <para>The specifications of the data synchronization link. Valid values: <b>micro</b>, <b>small</b>, <b>medium</b>, and <b>large</b>.</para>
        /// <remarks>
        /// <para>For more information about the specifications and performance tests of data synchronization links, see <a href="https://help.aliyun.com/document_detail/26605.html">Specifications of data synchronization links</a>.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>small</para>
        /// </summary>
        [NameInMap("SynchronizationJobClass")]
        [Validation(Required=false)]
        public string SynchronizationJobClass { get; set; }

        /// <summary>
        /// <para>The synchronization topology. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>oneway</b>: one-way synchronization.</description></item>
        /// <item><description><b>bidirectional</b>: two-way synchronization.</description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>Default value: <b>oneway</b>.</description></item>
        /// </list>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>You can set this parameter to <b>bidirectional</b> only when the <b>SourceEndpoint.InstanceType</b> and <b>DestinationEndpoint.InstanceType</b> parameters are set to <b>MySQL</b>, <b>PolarDB</b>, or <b>Redis</b>.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>oneway</para>
        /// </summary>
        [NameInMap("Topology")]
        [Validation(Required=false)]
        public string Topology { get; set; }

        /// <summary>
        /// <para>The subscription duration of the upfront instance.</para>
        /// <list type="bullet">
        /// <item><description>When the billing method is set to <b>Year</b> (yearly), valid values are <b>1</b> to <b>5</b>.</description></item>
        /// <item><description>When the billing method is set to <b>Month</b> (monthly), valid values are <b>1</b> to <b>60</b>.</description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter is valid and required only when the <b>PayType</b> parameter is set to <b>PrePaid</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("UsedTime")]
        [Validation(Required=false)]
        public int? UsedTime { get; set; }

        /// <summary>
        /// <para>The network type of Data Transmission Service. The value is fixed to <b>Intranet</b> (Express Connect circuit).</para>
        /// 
        /// <b>Example:</b>
        /// <para>Intranet</para>
        /// </summary>
        [NameInMap("networkType")]
        [Validation(Required=false)]
        public string NetworkType { get; set; }

    }

}
