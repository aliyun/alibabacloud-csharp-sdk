// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.RocketMQ20220801.Models
{
    public class CreateInstanceRequest : TeaModel {
        /// <summary>
        /// <para>The access control information.</para>
        /// </summary>
        [NameInMap("aclInfo")]
        [Validation(Required=false)]
        public CreateInstanceRequestAclInfo AclInfo { get; set; }
        public class CreateInstanceRequestAclInfo : TeaModel {
            /// <summary>
            /// <para>Specifies whether to enable password-free access for VPC connections under the intelligent identity recognition type.</para>
            /// <list type="bullet">
            /// <item><description>true: Enables password-free access.</description></item>
            /// <item><description>false: Disables password-free access.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("defaultVpcAuthFree")]
            [Validation(Required=false)]
            public bool? DefaultVpcAuthFree { get; set; }

        }

        /// <summary>
        /// <para>Specifies whether to enable auto-renewal. This parameter takes effect only when the billing method of the instance is set to Subscription.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("autoRenew")]
        [Validation(Required=false)]
        public bool? AutoRenew { get; set; }

        /// <summary>
        /// <para>The auto-renewal epoch. This parameter takes effect only when auto-renewal is enabled. Unit: months.</para>
        /// <para>Valid values:</para>
        /// <list type="bullet">
        /// <item><description>By month: 1, 2, 3, 6, and 12.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("autoRenewPeriod")]
        [Validation(Required=false)]
        public int? AutoRenewPeriod { get; set; }

        /// <term><b>Obsolete</b></term>
        /// 
        /// <summary>
        /// <para>The commodity code.</para>
        /// <para>&lt;props=&quot;china&quot;&gt;- ons_rmqsub_public_cn: Subscription instance</para>
        /// <para>&lt;props=&quot;china&quot;&gt;- ons_rmqpost_public_cn: Pay-as-you-go instance</para>
        /// <para>&lt;props=&quot;china&quot;&gt;- ons_rmqsrvlesspost_public_cn: Serverless instance</para>
        /// <para>&lt;props=&quot;intl&quot;&gt;- ons_rmqpost_public_intl: Pay-as-you-go</para>
        /// <para>&lt;props=&quot;intl&quot;&gt;- ons_rmqsub_public_intl: Subscription
        /// &lt;props=&quot;intl&quot;&gt;- ons_rmqsrvlesspost_public_intl: Serverless instance
        /// This parameter is required for Serverless instances.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ons_ rmqpost_public_cn</para>
        /// </summary>
        [NameInMap("commodityCode")]
        [Validation(Required=false)]
        [Obsolete]
        public string CommodityCode { get; set; }

        /// <summary>
        /// <para>The name of the instance to be created.</para>
        /// <para>If you do not specify this parameter, the instance ID is used as the instance name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rmq-cn-72u3048uxxx</para>
        /// </summary>
        [NameInMap("instanceName")]
        [Validation(Required=false)]
        public string InstanceName { get; set; }

        /// <summary>
        /// <para>The network configuration information.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("networkInfo")]
        [Validation(Required=false)]
        public CreateInstanceRequestNetworkInfo NetworkInfo { get; set; }
        public class CreateInstanceRequestNetworkInfo : TeaModel {
            /// <summary>
            /// <para>The public network configuration information.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("internetInfo")]
            [Validation(Required=false)]
            public CreateInstanceRequestNetworkInfoInternetInfo InternetInfo { get; set; }
            public class CreateInstanceRequestNetworkInfoInternetInfo : TeaModel {
                /// <summary>
                /// <para>The Internet bandwidth. Unit: Mbit/s.</para>
                /// <para>This parameter is required only when the Internet billing method is pay-by-bandwidth.</para>
                /// <para>Valid values: 1 to 1000.</para>
                /// 
                /// <b>Example:</b>
                /// <para>100</para>
                /// </summary>
                [NameInMap("flowOutBandwidth")]
                [Validation(Required=false)]
                public int? FlowOutBandwidth { get; set; }

                /// <summary>
                /// <para>The Internet billing method.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>uninvolved</para>
                /// </summary>
                [NameInMap("flowOutType")]
                [Validation(Required=false)]
                public string FlowOutType { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable public network access.</para>
                /// <para>By default, instances support VPC access. If public network access is enabled, ApsaraMQ for RocketMQ (MSMQ) queue charges for public network downstream bandwidth. For billing details, see <a href="https://help.aliyun.com/document_detail/427240.html">Public network access fees</a>.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>disable</para>
                /// </summary>
                [NameInMap("internetSpec")]
                [Validation(Required=false)]
                public string InternetSpec { get; set; }

                /// <term><b>Obsolete</b></term>
                /// 
                /// <summary>
                /// <para>The IP address whitelist for public network access. Only public network endpoints support IP address whitelists. VPC endpoints do not support this feature.</para>
                /// <list type="bullet">
                /// <item><description>If you do not configure an IP address whitelist, all CIDR blocks are allowed to access the ApsaraMQ for RocketMQ (MSMQ) queue broker over the public network by default.</description></item>
                /// <item><description>If you configure an IP address whitelist, only the IP addresses in the whitelist are allowed to access the ApsaraMQ for RocketMQ (MSMQ) queue broker over the public network.</description></item>
                /// </list>
                /// </summary>
                [NameInMap("ipWhitelist")]
                [Validation(Required=false)]
                [Obsolete]
                public List<string> IpWhitelist { get; set; }

            }

            /// <summary>
            /// <para>The VPC configuration information.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("vpcInfo")]
            [Validation(Required=false)]
            public CreateInstanceRequestNetworkInfoVpcInfo VpcInfo { get; set; }
            public class CreateInstanceRequestNetworkInfoVpcInfo : TeaModel {
                /// <summary>
                /// <para>The IDs of the security groups.</para>
                /// 
                /// <b>Example:</b>
                /// <para>sg-bp17hpmgz96tvnsdy6so</para>
                /// </summary>
                [NameInMap("securityGroupIds")]
                [Validation(Required=false)]
                public string SecurityGroupIds { get; set; }

                /// <term><b>Obsolete</b></term>
                /// 
                /// <summary>
                /// <para>The ID of the vSwitch to which the instance is associated. If multiple vSwitches are specified, separate the IDs with vertical bars (|).</para>
                /// <remarks>
                /// <para>After an ApsaraMQ for RocketMQ (MSMQ) queue instance is created, the selected vSwitch cannot be changed. To change the associated vSwitch, you must release the purchased ApsaraMQ for RocketMQ (MSMQ) queue instance and purchase a new one.</para>
                /// </remarks>
                /// <para><notice>This field is deprecated. Use the vSwitches field instead.</notice></para>
                /// 
                /// <b>Example:</b>
                /// <para>vsw-uf6gwtbn6etadpv*******</para>
                /// </summary>
                [NameInMap("vSwitchId")]
                [Validation(Required=false)]
                [Obsolete]
                public string VSwitchId { get; set; }

                /// <summary>
                /// <para>The list of vSwitches.</para>
                /// <remarks>
                /// <para>After an ApsaraMQ for RocketMQ (MSMQ) queue instance is created, the selected vSwitch cannot be changed. To change the associated vSwitch, you must release the purchased ApsaraMQ for RocketMQ (MSMQ) queue instance and purchase a new one.</para>
                /// </remarks>
                /// <para><notice>Required field. Because the vSwitchId field is deprecated, use this field to configure the vSwitch Settings.</notice></para>
                /// </summary>
                [NameInMap("vSwitches")]
                [Validation(Required=false)]
                public List<CreateInstanceRequestNetworkInfoVpcInfoVSwitches> VSwitches { get; set; }
                public class CreateInstanceRequestNetworkInfoVpcInfoVSwitches : TeaModel {
                    /// <summary>
                    /// <para>The ID of the vSwitch to which the instance is associated.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>vsw-uf6gwtbn6etadpv*******</para>
                    /// </summary>
                    [NameInMap("vSwitchId")]
                    [Validation(Required=false)]
                    public string VSwitchId { get; set; }

                }

                /// <summary>
                /// <para>The ID of the VPC to which the instance to be created is associated.</para>
                /// <remarks>
                /// <para>After an ApsaraMQ for RocketMQ (MSMQ) queue instance is created, the selected VPC cannot be changed. To change the associated VPC, you must release the purchased ApsaraMQ for RocketMQ (MSMQ) queue instance and purchase a new one.</para>
                /// </remarks>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>vpc-wz9qt50xhtj9krb******</para>
                /// </summary>
                [NameInMap("vpcId")]
                [Validation(Required=false)]
                public string VpcId { get; set; }

            }

        }

        /// <summary>
        /// <para>The billing method of the instance. ApsaraMQ for RocketMQ supports subscription and pay-as-you-go billing methods.</para>
        /// <para>For more information, see <a href="https://help.aliyun.com/document_detail/427234.html">Billable methods</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Subscription</para>
        /// </summary>
        [NameInMap("paymentType")]
        [Validation(Required=false)]
        public string PaymentType { get; set; }

        /// <summary>
        /// <para>The subscription duration. This parameter takes effect only when the billing method of the instance is set to Subscription.</para>
        /// <para>Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>By month: 1, 2, 3, 4, 5, and 6.</para>
        /// </description></item>
        /// <item><description><para>By year: 1, 2, and 3.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("period")]
        [Validation(Required=false)]
        public int? Period { get; set; }

        /// <summary>
        /// <para>The minimum unit of the subscription duration.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Month</para>
        /// </summary>
        [NameInMap("periodUnit")]
        [Validation(Required=false)]
        public string PeriodUnit { get; set; }

        /// <summary>
        /// <para>The specification information of the instance.</para>
        /// </summary>
        [NameInMap("productInfo")]
        [Validation(Required=false)]
        public CreateInstanceRequestProductInfo ProductInfo { get; set; }
        public class CreateInstanceRequestProductInfo : TeaModel {
            /// <summary>
            /// <para>Specifies whether to enable the adaptive elasticity capability. A value of true indicates that the capability is enabled, and a value of false indicates that the capability is disabled.</para>
            /// </summary>
            [NameInMap("adaptiveElasticity")]
            [Validation(Required=false)]
            public bool? AdaptiveElasticity { get; set; }

            /// <summary>
            /// <para>Specifies is the burstable elastic capability beyond the base specification enabled.</para>
            /// <para>After you enable the burstable elastic capability, ApsaraMQ for RocketMQ allows the instance to exceed the TPS limit of the base specification within a certain range. You are charged additional fees for the burstable specification that exceeds the base specification. For more information about billing, see <a href="https://help.aliyun.com/document_detail/427237.html">Computing capability fees</a>.</para>
            /// <remarks>
            /// <para>Only instances of specific specifications support the burstable elastic specification capability. For more information about the supported instances, see <a href="https://help.aliyun.com/document_detail/444715.html">Instance specifications</a>.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("autoScaling")]
            [Validation(Required=false)]
            public bool? AutoScaling { get; set; }

            /// <summary>
            /// <para>The capacity mode.</para>
            /// 
            /// <b>Example:</b>
            /// <para>provisioned</para>
            /// </summary>
            [NameInMap("capacityType")]
            [Validation(Required=false)]
            public string CapacityType { get; set; }

            /// <summary>
            /// <para>The CPU architecture. This parameter is supported only by non-Serverless instances (subscription and pay-as-you-go instances). Among them, only Professional Edition and Platinum Edition instances support Hygon.</para>
            /// 
            /// <b>Example:</b>
            /// <para>general</para>
            /// </summary>
            [NameInMap("chipType")]
            [Validation(Required=false)]
            public string ChipType { get; set; }

            /// <summary>
            /// <para>The cross-region replication mode.</para>
            /// 
            /// <b>Example:</b>
            /// <para>async_cross_az</para>
            /// </summary>
            [NameInMap("drReplicationMode")]
            [Validation(Required=false)]
            public string DrReplicationMode { get; set; }

            /// <summary>
            /// <para>The message retention period. Unit: hours.</para>
            /// <para>For more information about the valid values, see the limit value for the message retention period in Resource quotas in <a href="https://help.aliyun.com/document_detail/440347.html">Limits</a>.</para>
            /// <para>The log broker in ApsaraMQ for RocketMQ is fully serverless and elastic, and you are charged based on the actual storage space used. You can control the storage capacity of messages by adjusting the message retention period. For more information, see <a href="https://help.aliyun.com/document_detail/427238.html">Storage fees</a>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>72</para>
            /// </summary>
            [NameInMap("messageRetentionTime")]
            [Validation(Required=false)]
            public int? MessageRetentionTime { get; set; }

            /// <summary>
            /// <para>The computing specification for sending and receiving messages. For more information about the maximum TPS for sending and receiving messages, see <a href="https://help.aliyun.com/document_detail/444715.html">Instance specifications</a>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>rmq.s2.2xlarge</para>
            /// </summary>
            [NameInMap("msgProcessSpec")]
            [Validation(Required=false)]
            public string MsgProcessSpec { get; set; }

            /// <summary>
            /// <para>The provisioned capacity.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5000</para>
            /// </summary>
            [NameInMap("provisionedCapacity")]
            [Validation(Required=false)]
            public long? ProvisionedCapacity { get; set; }

            /// <summary>
            /// <para>The ratio of the message sending TPS to the total message sending and receiving TPS of the instance.</para>
            /// <para>For example, if the maximum message sending and receiving TPS of the instance is 1,000 messages per second and the message sending ratio is 0.8, the maximum message sending TPS is 800 messages per second, and the maximum message receiving TPS is 200 messages per second.</para>
            /// <para>Valid values: 0.05 to 0.95. Default value: 0.5.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0.5</para>
            /// </summary>
            [NameInMap("sendReceiveRatio")]
            [Validation(Required=false)]
            public float? SendReceiveRatio { get; set; }

            /// <summary>
            /// <para>Specifies whether to enable storage encryption.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("storageEncryption")]
            [Validation(Required=false)]
            public bool? StorageEncryption { get; set; }

            /// <summary>
            /// <para>The storage encryption key.</para>
            /// 
            /// <b>Example:</b>
            /// <para>key-abcdefgh12345678ijkl</para>
            /// </summary>
            [NameInMap("storageSecretKey")]
            [Validation(Required=false)]
            public string StorageSecretKey { get; set; }

            /// <summary>
            /// <para>Specifies whether to enable the message trace feature. Valid values: true: enables the message trace feature. false: disables the message trace feature. This parameter takes effect only for Serverless instances. If you enable the message trace feature, you are charged for message traces. For more information about billing, see the Serverless billing documentation. For pay-as-you-go and subscription instances, this parameter does not take effect, and the message trace feature is enabled by default regardless of the parameter value.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("traceOn")]
            [Validation(Required=false)]
            public bool? TraceOn { get; set; }

        }

        /// <summary>
        /// <para>The remarks of the instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>This is the remark for test.</para>
        /// </summary>
        [NameInMap("remark")]
        [Validation(Required=false)]
        public string Remark { get; set; }

        /// <summary>
        /// <para>The ID of the resource group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-aekzy6pist7uuna</para>
        /// </summary>
        [NameInMap("resourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        /// <summary>
        /// <para>The primary series code of the instance. For more information about the differences between primary series, see <a href="https://help.aliyun.com/document_detail/444722.html">Product selection</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>standard</para>
        /// </summary>
        [NameInMap("seriesCode")]
        [Validation(Required=false)]
        public string SeriesCode { get; set; }

        /// <summary>
        /// <para>The service code of the service to which the instance belongs. The service code for ApsaraMQ for RocketMQ is rmq.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rmq</para>
        /// </summary>
        [NameInMap("serviceCode")]
        [Validation(Required=false)]
        public string ServiceCode { get; set; }

        /// <summary>
        /// <para>The subseries code of the instance. For more information about the differences between subseries, see <a href="https://help.aliyun.com/document_detail/444722.html">Product selection</a>.</para>
        /// <para>If the primary series is set to ultimate (Platinum Edition), the subseries can only be set to cluster_ha (Cluster High-availability Edition).</para>
        /// <remarks>
        /// <para>Notice: After the instance is created, the subseries cannot be changed.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cluster_ha</para>
        /// </summary>
        [NameInMap("subSeriesCode")]
        [Validation(Required=false)]
        public string SubSeriesCode { get; set; }

        /// <summary>
        /// <para>The list of resource tags.</para>
        /// </summary>
        [NameInMap("tags")]
        [Validation(Required=false)]
        public List<CreateInstanceRequestTags> Tags { get; set; }
        public class CreateInstanceRequestTags : TeaModel {
            /// <summary>
            /// <para>The key of the resource tag.</para>
            /// 
            /// <b>Example:</b>
            /// <para>xxxKey</para>
            /// </summary>
            [NameInMap("key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>The value of the resource tag.</para>
            /// 
            /// <b>Example:</b>
            /// <para>xxxValue</para>
            /// </summary>
            [NameInMap("value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

        /// <summary>
        /// <para>Ensures the idempotence of the request. The value is generated by the client and must be unique across different requests. The value can be up to 64 ASCII characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>c2c5d1274a8d4317a13bc5b0d4******</para>
        /// </summary>
        [NameInMap("clientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

    }

}
