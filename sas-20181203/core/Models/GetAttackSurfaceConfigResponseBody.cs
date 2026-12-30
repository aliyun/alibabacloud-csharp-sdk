// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class GetAttackSurfaceConfigResponseBody : TeaModel {
        /// <summary>
        /// <para>The attack surface analysis billing configuration. This parameter is empty if the attack surface analysis service is not activated. In a Resource Directory (RD) billing scenario, billing fields such as the instance, quota, and switch belong to the purchaser account that pays the bill.</para>
        /// </summary>
        [NameInMap("AttackSurfaceConfig")]
        [Validation(Required=false)]
        public GetAttackSurfaceConfigResponseBodyAttackSurfaceConfig AttackSurfaceConfig { get; set; }
        public class GetAttackSurfaceConfigResponseBodyAttackSurfaceConfig : TeaModel {
            /// <summary>
            /// <para>The authorized quota for attack surface analysis, which indicates the number of assets that can be scanned.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("AuthCount")]
            [Validation(Required=false)]
            public long? AuthCount { get; set; }

            /// <summary>
            /// <para>The billing type. If resource folder (RD) member accounts are billed by the purchaser (delegated administrator), the value is <b>RESOURCE_DIRECTORY</b>. In other scenarios, this parameter is empty.</para>
            /// 
            /// <b>Example:</b>
            /// <para>RESOURCE_DIRECTORY</para>
            /// </summary>
            [NameInMap("BillingType")]
            [Validation(Required=false)]
            public string BillingType { get; set; }

            /// <summary>
            /// <para>The time when the instance expires. The value is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1827590400000</para>
            /// </summary>
            [NameInMap("CloseTime")]
            [Validation(Required=false)]
            public long? CloseTime { get; set; }

            /// <summary>
            /// <para>The commodity code of the subscription instance. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>sas_agenticasm_public_cn</b>: The commodity for the China site.</description></item>
            /// <item><description><b>sas_agenticasm_public_intl</b>: The commodity for the international site.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>sas_agenticasm_public_cn</para>
            /// </summary>
            [NameInMap("CommodityCode")]
            [Validation(Required=false)]
            public string CommodityCode { get; set; }

            /// <summary>
            /// <para>The credit quota for attack surface analysis, which indicates the quota for the number of scans. The value is the authorized quota multiplied by 6,000.</para>
            /// 
            /// <b>Example:</b>
            /// <para>600000</para>
            /// </summary>
            [NameInMap("Credits")]
            [Validation(Required=false)]
            public long? Credits { get; set; }

            /// <summary>
            /// <para>The instance ID of the upfront instance for attack surface analysis.</para>
            /// 
            /// <b>Example:</b>
            /// <para>asm-inst-001</para>
            /// </summary>
            [NameInMap("InstanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>Indicates whether the instance is a trial version. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: No.</description></item>
            /// <item><description><b>1</b>: Yes.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("OnTrial")]
            [Validation(Required=false)]
            public int? OnTrial { get; set; }

            /// <summary>
            /// <para>The time when the instance was activated. The value is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1796054400000</para>
            /// </summary>
            [NameInMap("OpenTime")]
            [Validation(Required=false)]
            public long? OpenTime { get; set; }

            /// <summary>
            /// <para>Indicates whether the user is a paid user. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>true</b>: Paid user.</description></item>
            /// <item><description><b>false</b>: Trial user.</description></item>
            /// </list>
            /// </summary>
            [NameInMap("PaidUser")]
            [Validation(Required=false)]
            public bool? PaidUser { get; set; }

            /// <summary>
            /// <para>The information about the pay-as-you-go instance for attack surface analysis. This parameter is returned when a pay-as-you-go instance exists and is mutually exclusive with the subscription instance.</para>
            /// </summary>
            [NameInMap("PostPaidInstance")]
            [Validation(Required=false)]
            public GetAttackSurfaceConfigResponseBodyAttackSurfaceConfigPostPaidInstance PostPaidInstance { get; set; }
            public class GetAttackSurfaceConfigResponseBodyAttackSurfaceConfigPostPaidInstance : TeaModel {
                /// <summary>
                /// <para>The time when the pay-as-you-go instance expires. The value is a UNIX timestamp in milliseconds. For pay-as-you-go instances, this is a distant future time.</para>
                /// 
                /// <b>Example:</b>
                /// <para>4102329600000</para>
                /// </summary>
                [NameInMap("CloseTime")]
                [Validation(Required=false)]
                public long? CloseTime { get; set; }

                /// <summary>
                /// <para>The commodity code of the pay-as-you-go instance. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>sas_agenticAsmPostpaid_public_cn</b>: The commodity for the China site.</description></item>
                /// <item><description><b>sas_agenticAsmPostpaid_public_intl</b>: The commodity for the international site.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>sas_agenticAsmPostpaid_public_cn</para>
                /// </summary>
                [NameInMap("CommodityCode")]
                [Validation(Required=false)]
                public string CommodityCode { get; set; }

                /// <summary>
                /// <para>Instance ID of the pay-as-you-go instance. Instance ID is prefixed with asm-postpaid-.</para>
                /// 
                /// <b>Example:</b>
                /// <para>asm-postpaid-abc</para>
                /// </summary>
                [NameInMap("InstanceId")]
                [Validation(Required=false)]
                public string InstanceId { get; set; }

                /// <summary>
                /// <para>The time when the pay-as-you-go instance was activated. The value is a UNIX timestamp in milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1796054400000</para>
                /// </summary>
                [NameInMap("OpenTime")]
                [Validation(Required=false)]
                public long? OpenTime { get; set; }

                /// <summary>
                /// <para>The instance status of the pay-as-you-go instance. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>0</b>: Released.</description></item>
                /// <item><description><b>1</b>: Normal.</description></item>
                /// <item><description><b>2</b>: Stopped (stopped due to overdue payment).</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Status")]
                [Validation(Required=false)]
                public int? Status { get; set; }

                /// <summary>
                /// <para>The metering and billing switch for the pay-as-you-go instance. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>0</b>: Disabled.</description></item>
                /// <item><description><b>1</b>: Enabled. Metering and billing are performed when the switch is enabled, and stopped when the switch is disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("TotalSwitch")]
                [Validation(Required=false)]
                public int? TotalSwitch { get; set; }

            }

            /// <summary>
            /// <para>The resource folder (RD) billing information. This parameter is returned only when resource folder (RD) member accounts are billed by the purchaser (delegated administrator). In other scenarios, this parameter is empty.</para>
            /// </summary>
            [NameInMap("ResourceDirectoryPurchaseInfo")]
            [Validation(Required=false)]
            public GetAttackSurfaceConfigResponseBodyAttackSurfaceConfigResourceDirectoryPurchaseInfo ResourceDirectoryPurchaseInfo { get; set; }
            public class GetAttackSurfaceConfigResponseBodyAttackSurfaceConfigResourceDirectoryPurchaseInfo : TeaModel {
                /// <summary>
                /// <para>The ID of the RD purchaser (delegated administrator) account that actually pays the bill.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1766185894104675</para>
                /// </summary>
                [NameInMap("BillingUid")]
                [Validation(Required=false)]
                public long? BillingUid { get; set; }

            }

            /// <summary>
            /// <para>The instance status of the upfront instance. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: Released.</description></item>
            /// <item><description><b>1</b>: Normal.</description></item>
            /// <item><description><b>2</b>: Stopped (stopped due to overdue payment).</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public int? Status { get; set; }

            /// <summary>
            /// <para>The master switch for elastic metering of the upfront instance. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: shutdown.</description></item>
            /// <item><description><b>1</b>: Enabled. Elastic metering is performed when the switch is enabled and the instance status is normal.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("TotalSwitch")]
            [Validation(Required=false)]
            public int? TotalSwitch { get; set; }

            /// <summary>
            /// <para>The version number of the instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Version")]
            [Validation(Required=false)]
            public int? Version { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request, which is a unique identifier generated by Alibaba Cloud for the request. You can use the ID to troubleshoot and locate issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3B3F3A90-46A5-4023-A2D8-D68B14262F96</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
