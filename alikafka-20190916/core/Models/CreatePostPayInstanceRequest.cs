// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Alikafka20190916.Models
{
    public class CreatePostPayInstanceRequest : TeaModel {
        /// <summary>
        /// <para>The deployment type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>4</b>: Internet- and VPC-connected instance</para>
        /// </description></item>
        /// <item><description><para><b>5</b>: VPC-connected instance</para>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4</para>
        /// </summary>
        [NameInMap("DeployType")]
        [Validation(Required=false)]
        public int? DeployType { get; set; }

        /// <summary>
        /// <para>The cloud disk capacity.</para>
        /// <para>For valid values, see <a href="https://help.aliyun.com/document_detail/84737.html">Billing overview</a>.</para>
        /// <remarks>
        /// <para>This parameter is not required when you create a Serverless instance.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1500</para>
        /// </summary>
        [NameInMap("DiskSize")]
        [Validation(Required=false)]
        public int? DiskSize { get; set; }

        /// <summary>
        /// <para>The cloud disk type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>0</b>: premium performance disk</para>
        /// </description></item>
        /// <item><description><para><b>1</b>: SSD</para>
        /// <remarks>
        /// <para>This parameter is not required when you create a Serverless instance.</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("DiskType")]
        [Validation(Required=false)]
        public string DiskType { get; set; }

        /// <summary>
        /// <para>The Internet traffic.</para>
        /// <list type="bullet">
        /// <item><description><para>Required if <b>DeployType</b> is set to <b>4</b>.</para>
        /// </description></item>
        /// <item><description><para>For valid values, see <a href="https://help.aliyun.com/document_detail/84737.html">Billing overview</a>.</para>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter is not required when you create a Serverless instance.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("EipMax")]
        [Validation(Required=false)]
        public int? EipMax { get; set; }

        /// <summary>
        /// <para>The traffic specification.</para>
        /// <list type="bullet">
        /// <item><description>For valid values, see <a href="https://help.aliyun.com/document_detail/84737.html">Billing overview</a>.</description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter is not required when you create a Serverless instance.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>alikafka.hw.2xlarge</para>
        /// </summary>
        [NameInMap("IoMaxSpec")]
        [Validation(Required=false)]
        public string IoMaxSpec { get; set; }

        /// <summary>
        /// <para>The billing method. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>1 (default): pay-as-you-go for reserved instances.</description></item>
        /// <item><description>3: pay-as-you-go for reserved capacity of Serverless instances plus pay-as-you-go for Serverless elastic scaling.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("PaidType")]
        [Validation(Required=false)]
        public int? PaidType { get; set; }

        /// <summary>
        /// <para>The number of partitions to purchase.</para>
        /// <list type="bullet">
        /// <item><description>For valid values, see <a href="https://help.aliyun.com/document_detail/84737.html">Billing overview</a>.<remarks>
        /// <para>This parameter is not required for Serverless instances.</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("PartitionNum")]
        [Validation(Required=false)]
        public int? PartitionNum { get; set; }

        /// <summary>
        /// <para>The region ID of the instance.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The resource group ID.</para>
        /// <para>If not specified, the instance is added to the default resource group. You can view resource group IDs in the Resource Group console.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-ac***********7q</para>
        /// </summary>
        [NameInMap("ResourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        /// <summary>
        /// <para>The settings for the Serverless instance. Required when creating a Serverless instance.</para>
        /// </summary>
        [NameInMap("ServerlessConfig")]
        [Validation(Required=false)]
        public CreatePostPayInstanceRequestServerlessConfig ServerlessConfig { get; set; }
        public class CreatePostPayInstanceRequestServerlessConfig : TeaModel {
            /// <summary>
            /// <para>The reserved publish throughput specification. Only integers are supported. The minimum value is 60. Required for Serverless instances.</para>
            /// <remarks>
            /// <para>The actual upper limit is subject to available inventory in the current region. Refer to the available options on the purchase page.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>60</para>
            /// </summary>
            [NameInMap("ReservedPublishCapacity")]
            [Validation(Required=false)]
            public long? ReservedPublishCapacity { get; set; }

            /// <summary>
            /// <para>The reserved subscribe throughput specification. Only integers are supported. The minimum value is 20. Required for Serverless instances.</para>
            /// <remarks>
            /// <para>The actual upper limit is subject to available inventory in the current region. Refer to the available options on the purchase page.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("ReservedSubscribeCapacity")]
            [Validation(Required=false)]
            public long? ReservedSubscribeCapacity { get; set; }

        }

        /// <summary>
        /// <para>The instance type.</para>
        /// <para>When PaidType is set to 1 (pay-as-you-go for reserved instances), valid values are:</para>
        /// <list type="bullet">
        /// <item><description>normal: Standard Edition (high-write)</description></item>
        /// <item><description>professional: Professional Edition (high-write)</description></item>
        /// <item><description>professionalForHighRead: Professional Edition (high-read)</description></item>
        /// </list>
        /// <para>When PaidType is set to 3 (pay-as-you-go for reserved capacity of Serverless instances plus pay-as-you-go for Serverless elastic scaling), valid values are:</para>
        /// <list type="bullet">
        /// <item><description>basic: Serverless Basic Edition</description></item>
        /// <item><description>normal: Serverless Standard Edition</description></item>
        /// <item><description>professional: Serverless Professional Edition</description></item>
        /// </list>
        /// <para>For descriptions of the above instance types, see <a href="https://help.aliyun.com/document_detail/84737.html">Billing overview</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>professional</para>
        /// </summary>
        [NameInMap("SpecType")]
        [Validation(Required=false)]
        public string SpecType { get; set; }

        /// <summary>
        /// <para>The list of tags.</para>
        /// </summary>
        [NameInMap("Tag")]
        [Validation(Required=false)]
        public List<CreatePostPayInstanceRequestTag> Tag { get; set; }
        public class CreatePostPayInstanceRequestTag : TeaModel {
            /// <summary>
            /// <para>The tag key of the resource.</para>
            /// <list type="bullet">
            /// <item><description>N ranges from 1 to 20.</description></item>
            /// <item><description>If left empty, all tag keys are matched.</description></item>
            /// <item><description>The value can be up to 128 characters in length and cannot start with aliyun or acs:, or contain http:// or https://.</description></item>
            /// </list>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>FinanceDept</para>
            /// </summary>
            [NameInMap("Key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>The tag value of the resource.</para>
            /// <list type="bullet">
            /// <item><description>N ranges from 1 to 20.</description></item>
            /// <item><description>If the tag key is empty, this parameter must also be empty. If empty, all tag values are matched.</description></item>
            /// <item><description>The value can be up to 128 characters in length and cannot start with aliyun or acs:, or contain http:// or https://.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>test</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

    }

}
