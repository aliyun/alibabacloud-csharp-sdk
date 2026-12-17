// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Appstream_center20210901.Models
{
    public class CreateWuyingServerRequest : TeaModel {
        /// <summary>
        /// <para>The number of workstations to create. Default value: 1. Valid values: 1 to 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Amount")]
        [Validation(Required=false)]
        public int? Amount { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable automatic payment. Default value: false.</para>
        /// <list type="bullet">
        /// <item><description>true: The system attempts to automatically pay the order when it is placed.</description></item>
        /// <item><description>false: You must manually pay the order after it is created.</description></item>
        /// </list>
        /// <para>A returned workstation ID does not indicate that the resource has been created. You must still confirm that the order payment is complete and query the workstation status.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("AutoPay")]
        [Validation(Required=false)]
        public bool? AutoPay { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable auto-renewal. Default value: false.</para>
        /// <list type="bullet">
        /// <item><description>true: Auto-renewal is enabled.</description></item>
        /// <item><description>false: Auto-renewal is not enabled.</description></item>
        /// </list>
        /// <para>Whether this parameter can be configured depends on the sales rules of the selected billing method.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("AutoRenew")]
        [Validation(Required=false)]
        public bool? AutoRenew { get; set; }

        /// <summary>
        /// <para>The bandwidth. Unit: Mbit/s. If this parameter is specified, the value must be greater than 0 and cannot exceed 1000.</para>
        /// <para>This parameter is required when NetworkStrategyType is set to DirectIp. The value must also meet the actual available configurations of the target region and office network.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("Bandwidth")]
        [Validation(Required=false)]
        public int? Bandwidth { get; set; }

        /// <summary>
        /// <para>The region ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("BizRegionId")]
        [Validation(Required=false)]
        public string BizRegionId { get; set; }

        /// <summary>
        /// <para>The billing method. <b>This parameter is required.</b> If this parameter is not specified or an unrecognized value is specified, InvalidParameter.chargeType is returned.</para>
        /// <list type="bullet">
        /// <item><description>PrePaid: subscription. You must also specify Period and PeriodUnit, and use the matching SubPayType value prePaid.</description></item>
        /// <item><description>PostPaid: pay-as-you-go. The sub-billing type and specification must support the corresponding sales method.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>PrePaid</para>
        /// </summary>
        [NameInMap("ChargeType")]
        [Validation(Required=false)]
        public string ChargeType { get; set; }

        /// <summary>
        /// <para>The list of data cloud disks. This parameter is optional. You can specify up to 16 data cloud disks, and the number cannot exceed the maximum number supported by the selected workstation specification. The data cloud disk type and performance level in the same request must be the same. The capacity of each data cloud disk is verified separately.</para>
        /// </summary>
        [NameInMap("DataDisk")]
        [Validation(Required=false)]
        public List<CreateWuyingServerRequestDataDisk> DataDisk { get; set; }
        public class CreateWuyingServerRequestDataDisk : TeaModel {
            /// <summary>
            /// <para>The type of the data cloud disk.</para>
            /// <list type="bullet">
            /// <item><description>cloud: basic cloud disk.</description></item>
            /// <item><description>cloud_efficiency: ultra disk.</description></item>
            /// <item><description>cloud_ssd: standard SSD.</description></item>
            /// <item><description>cloud_essd: ESSD.</description></item>
            /// <item><description>cloud_auto: ESSD AutoPL disk.</description></item>
            /// </list>
            /// <para>If this parameter is not specified, cloud is used. The final availability is subject to the limits of the specification, region, and cloud disk capacity.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cloud_auto</para>
            /// </summary>
            [NameInMap("DataDiskCategory")]
            [Validation(Required=false)]
            public string DataDiskCategory { get; set; }

            /// <summary>
            /// <para>The performance level of the ESSD data cloud disk. This parameter takes effect when cloud_essd is used. If this parameter is not specified, the default value PL1 is used.</para>
            /// <list type="bullet">
            /// <item><description>PL0: ESSD performance level 0.</description></item>
            /// <item><description>PL1: ESSD performance level 1.</description></item>
            /// <item><description>PL2: ESSD performance level 2.</description></item>
            /// <item><description>PL3: ESSD performance level 3.</description></item>
            /// </list>
            /// <para>Based on the 10 GiB step size for data cloud disks, the minimum capacity is 10 GiB for PL0, 20 GiB for PL1, 470 GiB for PL2, and 1270 GiB for PL3.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PL0</para>
            /// </summary>
            [NameInMap("DataDiskPerformanceLevel")]
            [Validation(Required=false)]
            public string DataDiskPerformanceLevel { get; set; }

            /// <summary>
            /// <para>The size of the data cloud disk. Unit: GiB. This parameter is required when you configure a data cloud disk. The value must be a positive integer and a multiple of 10, and cannot exceed 65536.</para>
            /// <para>The value must also fall within the capacity range of the selected cloud disk type: a basic cloud disk cannot exceed 2000 GiB, a standard SSD or ultra disk must be 20 to 32768 GiB, and an ESSD must also meet the minimum capacity requirement of the performance level.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("DataDiskSize")]
            [Validation(Required=false)]
            public int? DataDiskSize { get; set; }

        }

        /// <summary>
        /// <para>Specifies whether to enable the dedicated eRDMA network interface. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><c>true</c>: Enabled.</description></item>
        /// <item><description><c>false</c>: Disabled.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("ErdmaEnabled")]
        [Validation(Required=false)]
        public bool? ErdmaEnabled { get; set; }

        /// <summary>
        /// <para>The configuration version of the GPU driver, such as grid19.</para>
        /// 
        /// <b>Example:</b>
        /// <para>grid19</para>
        /// </summary>
        [NameInMap("GpuDriverVersion")]
        [Validation(Required=false)]
        public string GpuDriverVersion { get; set; }

        /// <summary>
        /// <para>The hostname. The limits are as follows:</para>
        /// <list type="bullet">
        /// <item><description><para>A half-width period (.) and a hyphen (-) cannot be used as the first or last character, and cannot be used consecutively.</para>
        /// </description></item>
        /// <item><description><para>Windows workstation: The hostname must be 2 to 15 characters in length. Half-width periods (.) are not supported. Hyphens cannot be used consecutively, and the hostname cannot contain only digits. The hostname can contain uppercase letters, lowercase letters, digits, and hyphens (-).</para>
        /// </description></item>
        /// <item><description><para>Linux workstation:</para>
        /// <list type="bullet">
        /// <item><description><para>The hostname must be 2 to 64 characters in length. Multiple half-width periods (.) are supported. The hostname is divided into segments by periods, and each segment can contain uppercase letters, lowercase letters, digits, and hyphens (-).</para>
        /// </description></item>
        /// <item><description><para>You can use the ${instance_id} placeholder to write the instance ID into the HostName parameter. For example, if HostName is set to k8s-${instance_id} and the created ECS instance ID is i-123abc****, the hostname of the instance is k8s-i-123abc****.</para>
        /// </description></item>
        /// </list>
        /// </description></item>
        /// <item><description><para>When you create multiple workstation instances at a time, you can use the name_prefix[begin_number,bits]name_suffix naming format to uniformly name the workstations. For example, if HostName is set to ecd-[1,4]-test, the hostname of the first workstation is ecd-0001-test, the hostname of the second workstation is ecd-0002-test, and so on.</para>
        /// <list type="bullet">
        /// <item><description><para>name_prefix: the prefix of the hostname.</para>
        /// </description></item>
        /// <item><description><para>[begin_number,bits]: the sequential number in the hostname.</para>
        /// <list type="bullet">
        /// <item><description><para>begin_number: the starting number. Valid values: 0 to 999999. Default value: 0. If the value is invalid, it is set to 0.</para>
        /// </description></item>
        /// <item><description><para>bits: the number of digits. Valid values: 1 to 6. Default value: 6. If the value is invalid, it is set to 6.</para>
        /// </description></item>
        /// </list>
        /// </description></item>
        /// <item><description><para>name_suffix: the suffix of the hostname.</para>
        /// </description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>testhost</para>
        /// </summary>
        [NameInMap("HostName")]
        [Validation(Required=false)]
        public string HostName { get; set; }

        /// <summary>
        /// <para>The idempotency token that ensures the uniqueness of the operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>6a1b8c3d</para>
        /// </summary>
        [NameInMap("IdempotenceToken")]
        [Validation(Required=false)]
        public string IdempotenceToken { get; set; }

        /// <summary>
        /// <para>The ID of the workstation image. <b>This parameter is required when you create a workstation by calling this operation.</b> If this parameter is not specified, InvalidParameter.imageId is returned.</para>
        /// <para>You can call <a href="~~ListImage~~">ListImage</a> to obtain the image ID applicable to the target workstation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>img-bp13mu****</para>
        /// </summary>
        [NameInMap("ImageId")]
        [Validation(Required=false)]
        public string ImageId { get; set; }

        /// <summary>
        /// <para>The maximum price for a preemptible workstation. This parameter is required when ChargeType is set to PostPaid and SubPayType is set to spot. If this parameter is not specified, InvalidParameter.maxPrice is returned. The final availability for purchase depends on the preemptible sales rules of the target specification.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0.05</para>
        /// </summary>
        [NameInMap("MaxPrice")]
        [Validation(Required=false)]
        public float? MaxPrice { get; set; }

        /// <summary>
        /// <para>The model configuration for a model workstation. This parameter is required when ProductType is set to WuyingModelServer. It includes the model identifier, access method, and runtime configuration.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;ModelId&quot;:&quot;demo-model&quot;,&quot;ModelAccessMethod&quot;:&quot;Lan&quot;,&quot;ServerRunConfig&quot;:{&quot;SettingMode&quot;:&quot;Basic&quot;,&quot;MaxModelLen&quot;:16384,&quot;MaxNumSeqs&quot;:4}}</para>
        /// </summary>
        [NameInMap("ModelConfig")]
        [Validation(Required=false)]
        public CreateWuyingServerRequestModelConfig ModelConfig { get; set; }
        public class CreateWuyingServerRequestModelConfig : TeaModel {
            /// <summary>
            /// <para>The model access method. Normal indicates standard access, and Lan indicates LAN access. Default value: Normal.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Lan</para>
            /// </summary>
            [NameInMap("ModelAccessMethod")]
            [Validation(Required=false)]
            public string ModelAccessMethod { get; set; }

            /// <summary>
            /// <para>The actual model ID, which is obtained from the model list. This parameter is required for model creation workstations.</para>
            /// 
            /// <b>Example:</b>
            /// <para>demo-model</para>
            /// </summary>
            [NameInMap("ModelId")]
            [Validation(Required=false)]
            public string ModelId { get; set; }

            /// <summary>
            /// <para>The custom model ID defined by the tenant. If this parameter is not specified, ModelId is used.</para>
            /// 
            /// <b>Example:</b>
            /// <para>demo-model</para>
            /// </summary>
            [NameInMap("ServedModelName")]
            [Validation(Required=false)]
            public string ServedModelName { get; set; }

            /// <summary>
            /// <para>The runtime configuration of the model service, including the Settings mode, maximum context length, and maximum concurrent sequences. This parameter is required for model creation workstations. To use the default values of the specification, you can specify {&quot;SettingMode&quot;:&quot;Basic&quot;}.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;SettingMode&quot;:&quot;Basic&quot;,&quot;MaxModelLen&quot;:16384,&quot;MaxNumSeqs&quot;:4}</para>
            /// </summary>
            [NameInMap("ServerRunConfig")]
            [Validation(Required=false)]
            public CreateWuyingServerRequestModelConfigServerRunConfig ServerRunConfig { get; set; }
            public class CreateWuyingServerRequestModelConfigServerRunConfig : TeaModel {
                /// <summary>
                /// <para>The maximum context length of the model service. If this parameter is omitted, the default value of the selected specification is used. The value must be within the range allowed by the selected specification.</para>
                /// 
                /// <b>Example:</b>
                /// <para>16384</para>
                /// </summary>
                [NameInMap("MaxModelLen")]
                [Validation(Required=false)]
                public long? MaxModelLen { get; set; }

                /// <summary>
                /// <para>The maximum concurrency of the model service. If this parameter is omitted, the recommended value RecommendedMaxNumSeqs of the selected specification is used. The value must be within the range allowed by the selected specification.</para>
                /// 
                /// <b>Example:</b>
                /// <para>4</para>
                /// </summary>
                [NameInMap("MaxNumSeqs")]
                [Validation(Required=false)]
                public int? MaxNumSeqs { get; set; }

                /// <summary>
                /// <para>The setting mode of the model service runtime configuration. Basic indicates basic settings, and CustomStartupCommand indicates a custom startup command. If this parameter is omitted or set to null, Basic is used.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Basic</para>
                /// </summary>
                [NameInMap("SettingMode")]
                [Validation(Required=false)]
                public string SettingMode { get; set; }

            }

            /// <summary>
            /// <para>The model runtime parameters submitted by specification. The key names and value types are consistent with the RunConfigDefaults returned by ListNodeInstanceType. If this parameter is specified together with ServerRunConfig, this parameter takes precedence and the values are not merged. An empty object indicates that the default values are used.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;serviceType&quot;:&quot;ref2va&quot;,&quot;steps&quot;:20,&quot;deploymentMode&quot;:&quot;replicas&quot;}</para>
            /// </summary>
            [NameInMap("ServerRunConfigMap")]
            [Validation(Required=false)]
            public Dictionary<string, object> ServerRunConfigMap { get; set; }

        }

        /// <summary>
        /// <para>The network policy type (invitational preview).</para>
        /// 
        /// <b>Example:</b>
        /// <para>DirectIp</para>
        /// </summary>
        [NameInMap("NetworkStrategyType")]
        [Validation(Required=false)]
        public string NetworkStrategyType { get; set; }

        /// <summary>
        /// <para>The ID of the office network. To specify an office network, specify the ID of an available office network for the current account in the target region.</para>
        /// <para>If this parameter is not specified, the service attempts to reuse a valid office network configured for the current account in the region. If no reusable network is available, a default office network is created. If this process fails, the workstation creation fails.</para>
        /// <para>The office network ID is different from the region ID and zone ID. You cannot use the zone ID returned by <a href="~~ListZones~~">ListZones</a> as a substitute.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou+dir-643067****</para>
        /// </summary>
        [NameInMap("OfficeSiteId")]
        [Validation(Required=false)]
        public string OfficeSiteId { get; set; }

        /// <summary>
        /// <para>The logon password of the workstation. <b>This parameter is required when you create a workstation by calling this operation.</b> If this parameter is not specified, InvalidParameter.password is returned.</para>
        /// <para>The password must be 8 to 30 characters in length and must contain at least three of the following character types: uppercase letters, lowercase letters, digits, and special characters. Spaces, Chinese characters, backslashes, and double quotation marks are not supported. The supported special characters are:</para>
        /// <pre><code class="language-text">()`~!@#$%^&amp;*-_+=|{}[]:;\&quot;&lt;&gt;,.?/
        /// </c></pre>
        /// <para>The password of a Windows workstation cannot start with a forward slash /.</para>
        /// 
        /// <b>Example:</b>
        /// <para>YourPassword123</para>
        /// </summary>
        [NameInMap("Password")]
        [Validation(Required=false)]
        public string Password { get; set; }

        /// <summary>
        /// <para>The numeric part of the subscription duration. This parameter is used together with PeriodUnit.</para>
        /// <para><b>This parameter is required when ChargeType is set to PrePaid, and you must also specify PeriodUnit. This parameter does not have a default value.</b> If this parameter is not specified, InvalidParameter.period is returned (HTTP status code: 400). For example, Period=1 and PeriodUnit=Month indicate a subscription duration of one month.</para>
        /// <para>The numeric value and unit are verified as a combination based on the request and are not automatically converted to other periods. The subscription duration must comply with the sales rules of the target workstation product. If the order verification determines that the combination exceeds the allowed range, OrderPeriod.Invalid is returned (HTTP status code: 400).</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Period")]
        [Validation(Required=false)]
        public int? Period { get; set; }

        /// <summary>
        /// <para>The unit of the subscription duration. This parameter is used together with Period.</para>
        /// <para><b>This parameter is required when ChargeType is set to PrePaid, and you must also specify Period.</b> If this parameter is not specified or an unrecognized unit is specified, InvalidParameter.periodUnit is returned (HTTP status code: 400). The value is case-sensitive.</para>
        /// <para>The following units are recognized by this operation:</para>
        /// <list type="bullet">
        /// <item><description>Hour: hour.</description></item>
        /// <item><description>Day: day.</description></item>
        /// <item><description>Week: week.</description></item>
        /// <item><description>Month: month.</description></item>
        /// <item><description>Year: year.</description></item>
        /// </list>
        /// <para>The actual combinations of units and numeric values that can be purchased must comply with the sales rules of the target workstation product. The fact that a unit is recognized does not mean that the combination can definitely be purchased.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Month</para>
        /// </summary>
        [NameInMap("PeriodUnit")]
        [Validation(Required=false)]
        public string PeriodUnit { get; set; }

        /// <summary>
        /// <para>The product type. For model creation workstations, set this parameter to WuyingModelServer.</para>
        /// 
        /// <b>Example:</b>
        /// <para>WuyingModelServer</para>
        /// </summary>
        [NameInMap("ProductType")]
        [Validation(Required=false)]
        public string ProductType { get; set; }

        /// <summary>
        /// <para>The ID of the discount.</para>
        /// <remarks>
        /// <para>If PromotionId is specified, the system attempts to apply the corresponding discount.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>17440009****</para>
        /// </summary>
        [NameInMap("PromotionId")]
        [Validation(Required=false)]
        public string PromotionId { get; set; }

        /// <summary>
        /// <para>The ID of the savings plan.</para>
        /// 
        /// <b>Example:</b>
        /// <para>spn-ce3f5b4fk**46CY</para>
        /// </summary>
        [NameInMap("SavingPlanId")]
        [Validation(Required=false)]
        public string SavingPlanId { get; set; }

        /// <summary>
        /// <para>The workstation specification. <b>This parameter is required.</b> If this parameter is not specified, InvalidParameter.serverInstanceType is returned.</para>
        /// <para>You can call <a href="~~ListNodeInstanceType~~">ListNodeInstanceType</a> to query the specifications available for purchase in the target region and confirm that they support the selected billing method.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eds.proworkstation_flagship_elite_ne.96c384g.192g4x</para>
        /// </summary>
        [NameInMap("ServerInstanceType")]
        [Validation(Required=false)]
        public string ServerInstanceType { get; set; }

        /// <summary>
        /// <para>The service port range.</para>
        /// 
        /// <b>Example:</b>
        /// <para>22/22</para>
        /// </summary>
        [NameInMap("ServerPortRange")]
        [Validation(Required=false)]
        public string ServerPortRange { get; set; }

        /// <summary>
        /// <para>The sub-billing type. This parameter must match ChargeType and the sales method of the target specification.</para>
        /// <para>Billing combinations for Enterprise Edition workstations:</para>
        /// <list type="bullet">
        /// <item><description>ChargeType=PrePaid: Use prePaid to indicate subscription. You cannot use postPaid.</description></item>
        /// <item><description>ChargeType=PostPaid: Use postPaid to indicate pay-as-you-go. To use spot for preemptible billing, you must also specify MaxPrice, and the target specification must support this method.</description></item>
        /// </list>
        /// <para>If this parameter is not specified, the default value for PrePaid is prePaid, and the default value for PostPaid is postPaid. Incompatible combinations may return InvalidOrder.CommodityCodeNotMatch.</para>
        /// <para>The enum values are as follows. The actual availability is subject to the sales method of the target resource. You cannot arbitrarily combine different billing types.</para>
        /// <list type="bullet">
        /// <item><description>prePaid: subscription.</description></item>
        /// <item><description>postPaid: pay-as-you-go.</description></item>
        /// <item><description>spot: preemptible billing.</description></item>
        /// <item><description>duration: duration package.</description></item>
        /// <item><description>mau: pay-as-you-go based on monthly active users.</description></item>
        /// <item><description>monthPackage: monthly package.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>prePaid</para>
        /// </summary>
        [NameInMap("SubPayType")]
        [Validation(Required=false)]
        public string SubPayType { get; set; }

        /// <summary>
        /// <para>The type of the system cloud disk. Default value: cloud_auto.</para>
        /// <list type="bullet">
        /// <item><description>cloud: basic cloud disk.</description></item>
        /// <item><description>cloud_efficiency: ultra disk.</description></item>
        /// <item><description>cloud_ssd: standard SSD.</description></item>
        /// <item><description>cloud_essd: ESSD.</description></item>
        /// <item><description>cloud_auto: ESSD AutoPL disk.</description></item>
        /// </list>
        /// <para>When you use cloud_essd, you must specify SystemDiskPerformanceLevel. The final availability is subject to the limits of the specification, region, and cloud disk capacity.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cloud_auto</para>
        /// </summary>
        [NameInMap("SystemDiskCategory")]
        [Validation(Required=false)]
        public string SystemDiskCategory { get; set; }

        /// <summary>
        /// <para>The performance level of the ESSD system cloud disk. This parameter is required when SystemDiskCategory is set to cloud_essd.</para>
        /// <list type="bullet">
        /// <item><description>PL0: ESSD performance level 0.</description></item>
        /// <item><description>PL1: ESSD performance level 1.</description></item>
        /// <item><description>PL2: ESSD performance level 2.</description></item>
        /// <item><description>PL3: ESSD performance level 3.</description></item>
        /// </list>
        /// <para>The capacity must also meet the 10 GiB step size for the system cloud disk: at least 20 GiB for PL0 and PL1, at least 470 GiB for PL2, and at least 1270 GiB for PL3.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PL0</para>
        /// </summary>
        [NameInMap("SystemDiskPerformanceLevel")]
        [Validation(Required=false)]
        public string SystemDiskPerformanceLevel { get; set; }

        /// <summary>
        /// <para>The size of the system cloud disk. Unit: GiB. Default value: 200. The value must be a multiple of 10. The general valid range is 20 to 65536. The value must also meet the capacity limits of the selected cloud disk type and performance level.</para>
        /// <para>The size of a basic cloud disk cannot exceed 2000 GiB. The size of a standard SSD or ultra disk cannot exceed 32768 GiB. If the system cloud disk capacity required by the selected image is greater than the requested value, the capacity required by the image is used during creation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("SystemDiskSize")]
        [Validation(Required=false)]
        public int? SystemDiskSize { get; set; }

        /// <summary>
        /// <para>The list of office network vSwitches.</para>
        /// </summary>
        [NameInMap("VSwitchIds")]
        [Validation(Required=false)]
        public List<string> VSwitchIds { get; set; }

        /// <summary>
        /// <para>The ID of the existing virtual node pool. This parameter is optional. If this parameter is specified, the node pool must exist and belong to the current account.</para>
        /// <para>This operation associates the workstation with an existing node pool and does not create a node pool. If this parameter is not specified, this association is not established.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vnp-0b************gyw</para>
        /// </summary>
        [NameInMap("VirtualNodePoolId")]
        [Validation(Required=false)]
        public string VirtualNodePoolId { get; set; }

        /// <summary>
        /// <para>The name of the workstation. If you create multiple workstations, a numeric suffix is automatically added.</para>
        /// 
        /// <b>Example:</b>
        /// <para>exampleServerName</para>
        /// </summary>
        [NameInMap("WuyingServerName")]
        [Validation(Required=false)]
        public string WuyingServerName { get; set; }

    }

}
