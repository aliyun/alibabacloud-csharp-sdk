// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ebs20210730.Models
{
    public class GetDiskPoolResponseBody : TeaModel {
        /// <summary>
        /// <para>The disk pool instances.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{}</para>
        /// </summary>
        [NameInMap("DiskPool")]
        [Validation(Required=false)]
        public GetDiskPoolResponseBodyDiskPool DiskPool { get; set; }
        public class GetDiskPoolResponseBodyDiskPool : TeaModel {
            /// <summary>
            /// <para>The user ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1587697898****</para>
            /// </summary>
            [NameInMap("AliUid")]
            [Validation(Required=false)]
            public string AliUid { get; set; }

            /// <summary>
            /// <para>The automatic expansion policy.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;enableAutoExpand&quot;:true,&quot;enableAutoShrink&quot;:false,&quot;expandTargetThreshold&quot;:0.1,&quot;expandTriggerFreeThreshold&quot;:0.2}</para>
            /// </summary>
            [NameInMap("AutoResizePolicy")]
            [Validation(Required=false)]
            public string AutoResizePolicy { get; set; }

            /// <summary>
            /// <para>The performance density, which is the throughput delivered per GiB.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0.1</para>
            /// </summary>
            [NameInMap("BpsPerGb")]
            [Validation(Required=false)]
            public double? BpsPerGb { get; set; }

            /// <summary>
            /// <para>The capacity of the disk pool in GiB.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10240</para>
            /// </summary>
            [NameInMap("CapacityGb")]
            [Validation(Required=false)]
            public long? CapacityGb { get; set; }

            /// <summary>
            /// <para>The creation timestamp.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1797584227</para>
            /// </summary>
            [NameInMap("CreateAt")]
            [Validation(Required=false)]
            public long? CreateAt { get; set; }

            /// <summary>
            /// <para>The release timestamp.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1797584227</para>
            /// </summary>
            [NameInMap("DeleteAt")]
            [Validation(Required=false)]
            public long? DeleteAt { get; set; }

            /// <summary>
            /// <para>The number of created cloud disks.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("DeviceCreatedCount")]
            [Validation(Required=false)]
            public long? DeviceCreatedCount { get; set; }

            /// <summary>
            /// <para>The total capacity of the created cloud disks.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1024</para>
            /// </summary>
            [NameInMap("DeviceCreatedSizeGb")]
            [Validation(Required=false)]
            public long? DeviceCreatedSizeGb { get; set; }

            /// <summary>
            /// <para>The cloud disk category. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>cloud_agentic_disk: Agentic Disk.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>cloud_agentic_disk</para>
            /// </summary>
            [NameInMap("DiskCategory")]
            [Validation(Required=false)]
            public string DiskCategory { get; set; }

            /// <summary>
            /// <para>The ID of the disk pool instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dp-xxxxx</para>
            /// </summary>
            [NameInMap("DiskPoolId")]
            [Validation(Required=false)]
            public string DiskPoolId { get; set; }

            /// <summary>
            /// <para>The name of the disk pool.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test</para>
            /// </summary>
            [NameInMap("DiskPoolName")]
            [Validation(Required=false)]
            public string DiskPoolName { get; set; }

            /// <summary>
            /// <para>Specifies whether automatic capacity expansion is enabled. Default value: false.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("EnableAutoExpand")]
            [Validation(Required=false)]
            public bool? EnableAutoExpand { get; set; }

            /// <summary>
            /// <para>Specifies whether automatic scale-in is enabled for the cluster. Default value: false. This parameter cannot be modified.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("EnableAutoShrink")]
            [Validation(Required=false)]
            public bool? EnableAutoShrink { get; set; }

            /// <summary>
            /// <para>The automatic expansion capacity is calculated by multiplying the total capacity of the disk pool by the expansion step. Valid values for the expansion step range from 0.1 to 1, which corresponds to 10% to 100%. Default value: 0.1. This field is currently returned in the AutoResizePolicy field and is not returned separately.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("ExpandTargetThreshold")]
            [Validation(Required=false)]
            public double? ExpandTargetThreshold { get; set; }

            /// <summary>
            /// <para>The percentage of remaining capacity in the disk pool that triggers expansion. Automatic expansion is triggered when the percentage of remaining capacity in the disk pool is less than or equal to this threshold. Valid values range from 0.1 to 0.5, which corresponds to 10% to 50%. Default value: 0.4. This field is currently returned in the AutoResizePolicy field and is not returned separately.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("ExpandTriggerFreeThreshold")]
            [Validation(Required=false)]
            public double? ExpandTriggerFreeThreshold { get; set; }

            /// <summary>
            /// <para>The timestamp of the last expansion.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1797584227</para>
            /// </summary>
            [NameInMap("LastResizeAt")]
            [Validation(Required=false)]
            public long? LastResizeAt { get; set; }

            /// <summary>
            /// <para>The modification timestamp.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1797584227</para>
            /// </summary>
            [NameInMap("ModifyAt")]
            [Validation(Required=false)]
            public long? ModifyAt { get; set; }

            /// <summary>
            /// <para>The billing method. Only pay-as-you-go is currently supported. Default value: POSTPAY. This field is currently not returned.</para>
            /// 
            /// <b>Example:</b>
            /// <para>POSTPAY</para>
            /// </summary>
            [NameInMap("PaymentType")]
            [Validation(Required=false)]
            public string PaymentType { get; set; }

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
            /// <para>The ID of the enterprise resource group to which the disk pool belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>rg-aek3lwgiiepiijq</para>
            /// </summary>
            [NameInMap("ResourceGroupId")]
            [Validation(Required=false)]
            public string ResourceGroupId { get; set; }

            /// <summary>
            /// <para>The status of the disk pool.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Running</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The list of tags, which contains up to 20 sub-items.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[]</para>
            /// </summary>
            [NameInMap("Tag")]
            [Validation(Required=false)]
            public List<GetDiskPoolResponseBodyDiskPoolTag> Tag { get; set; }
            public class GetDiskPoolResponseBodyDiskPoolTag : TeaModel {
                /// <summary>
                /// <para>The tag key of the dedicated cluster.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ack.aliyun.com</para>
                /// </summary>
                [NameInMap("Key")]
                [Validation(Required=false)]
                public string Key { get; set; }

                /// <summary>
                /// <para>The tag value of the dedicated cluster.</para>
                /// 
                /// <b>Example:</b>
                /// <para>jslcht</para>
                /// </summary>
                [NameInMap("Value")]
                [Validation(Required=false)]
                public string Value { get; set; }

            }

            /// <summary>
            /// <para>The disk pool type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Standard: Basic.
            /// Default value: Standard.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Standard</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

            /// <summary>
            /// <para>The timestamp of the type change.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1797584227</para>
            /// </summary>
            [NameInMap("TypeChangedAt")]
            [Validation(Required=false)]
            public long? TypeChangedAt { get; set; }

            /// <summary>
            /// <para>The zone ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou-k</para>
            /// </summary>
            [NameInMap("ZoneId")]
            [Validation(Required=false)]
            public string ZoneId { get; set; }

        }

        /// <summary>
        /// <para>The request ID. This ID is returned regardless of whether the API call is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>C123F94F-4E38-19AE-942A-A8D6F44F****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
