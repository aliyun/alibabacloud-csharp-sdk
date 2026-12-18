// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dts20200101.Models
{
    public class TransferPayTypeRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to enable auto-renewal upon expiration. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>false</b>: no. This is the default value.</description></item>
        /// <item><description><b>true</b>: yes.</description></item>
        /// </list>
        /// </summary>
        [NameInMap("AutoPay")]
        [Validation(Required=false)]
        public bool? AutoPay { get; set; }

        /// <summary>
        /// <para>The subscription duration of the instance.</para>
        /// <list type="bullet">
        /// <item><description>If <b>Period</b> is set to <b>Year</b>, valid values are <b>1</b> to <b>5</b>.</description></item>
        /// <item><description>If <b>Period</b> is set to <b>Month</b>, valid values are <b>1</b> to <b>60</b>.</description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter is valid and required only when <b>ChargeType</b> is set to <b>Prepaid</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("BuyCount")]
        [Validation(Required=false)]
        public string BuyCount { get; set; }

        /// <summary>
        /// <para>The new billing method. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>PrePaid</b>: subscription.</description></item>
        /// <item><description><b>PostPaid</b>: pay-as-you-go.
        /// &lt;props=&quot;china&quot;&gt;</description></item>
        /// <item><description><b>sync_serverless</b>: pay-as-you-go Serverless.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PostPaid</para>
        /// </summary>
        [NameInMap("ChargeType")]
        [Validation(Required=false)]
        public string ChargeType { get; set; }

        /// <summary>
        /// <para>The ID of the data synchronization or change tracking task. You can call the <a href="https://help.aliyun.com/document_detail/209702.html">DescribeDtsJobs</a> operation to query the task ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>o4nh3g7jg56****</para>
        /// </summary>
        [NameInMap("DtsJobId")]
        [Validation(Required=false)]
        public string DtsJobId { get; set; }

        /// <summary>
        /// <para>The instance type. Valid values: <b>large</b>, <b>medium</b>, <b>micro</b>, and <b>small</b>.</para>
        /// <remarks>
        /// <para>For more information about the performance of different instance types, see <a href="https://help.aliyun.com/document_detail/26605.html">Specifications of data synchronization links</a>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>large</para>
        /// </summary>
        [NameInMap("InstanceClass")]
        [Validation(Required=false)]
        public string InstanceClass { get; set; }

        /// <summary>
        /// <para>The maximum number of DUs for the Serverless instance. Valid values: 2, 4, 8, and 16.
        /// &lt;props=&quot;intl&quot;&gt;</para>
        /// <remarks>
        /// <para>This feature is not supported. Do not specify this parameter.
        /// &lt;props=&quot;china&quot;&gt;
        /// This parameter is valid and required only when <b>ChargeType</b> is set to <b>sync_serverless</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>16</para>
        /// </summary>
        [NameInMap("MaxDu")]
        [Validation(Required=false)]
        public int? MaxDu { get; set; }

        /// <summary>
        /// <para>The minimum number of DUs for the Serverless instance. Valid values: 1, 2, 4, 8, and 16.</para>
        /// <para>&lt;props=&quot;intl&quot;&gt;</para>
        /// <remarks>
        /// <para>This feature is not supported. Do not specify this parameter.
        /// &lt;props=&quot;china&quot;&gt;
        /// This parameter is valid and required only when <b>ChargeType</b> is set to <b>sync_serverless</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("MinDu")]
        [Validation(Required=false)]
        public int? MinDu { get; set; }

        /// <summary>
        /// <para>The billing method of the subscription instance. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>Year</b>: yearly.</description></item>
        /// <item><description><b>Month</b>: monthly.</description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter is valid and required only when <b>ChargeType</b> is set to <b>PrePaid</b> (subscription).</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>Year</para>
        /// </summary>
        [NameInMap("Period")]
        [Validation(Required=false)]
        public string Period { get; set; }

        /// <summary>
        /// <para>The region where the instance resides. For more information, see <a href="https://help.aliyun.com/document_detail/141033.html">Supported regions</a>.</para>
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

    }

}
