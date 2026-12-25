// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ddosbgp20180720.Models
{
    public class DescribeInstanceListResponseBody : TeaModel {
        /// <summary>
        /// <para>The details of the Anti-DDoS Origin instances.</para>
        /// </summary>
        [NameInMap("InstanceList")]
        [Validation(Required=false)]
        public List<DescribeInstanceListResponseBodyInstanceList> InstanceList { get; set; }
        public class DescribeInstanceListResponseBodyInstanceList : TeaModel {
            /// <summary>
            /// <para>Specifies whether the instance is an Agentic instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("AgenticSpec")]
            [Validation(Required=false)]
            public int? AgenticSpec { get; set; }

            /// <summary>
            /// <para>The conditions for automatic association.</para>
            /// </summary>
            [NameInMap("AutoProtectCondition")]
            [Validation(Required=false)]
            public DescribeInstanceListResponseBodyInstanceListAutoProtectCondition AutoProtectCondition { get; set; }
            public class DescribeInstanceListResponseBodyInstanceListAutoProtectCondition : TeaModel {
                /// <summary>
                /// <para>The events based on which automatic association is triggered.</para>
                /// </summary>
                [NameInMap("Events")]
                [Validation(Required=false)]
                public List<string> Events { get; set; }

            }

            /// <summary>
            /// <para>Specifies whether auto-renewal is enabled for the instance. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>true</b>: enabled.</description></item>
            /// <item><description><b>false</b>: disabled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("AutoRenewal")]
            [Validation(Required=false)]
            public bool? AutoRenewal { get; set; }

            /// <summary>
            /// <para>The number of assets that are assigned public IP addresses and protected by the instance that are in the blackhole filtering status.</para>
            /// <remarks>
            /// <para>You can invoke the <a href="https://help.aliyun.com/document_detail/118692.html">DeleteBlackhole</a> operation to deactivate the blackhole filtering status for a single protected IP address.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("BlackholdingCount")]
            [Validation(Required=false)]
            public string BlackholdingCount { get; set; }

            /// <summary>
            /// <para>The commodity type of the instance. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>ddos_ddosorigin_public_cn</b>: Anti-DDoS Origin 2.0 (Pay-as-you-go) on the Alibaba Cloud China site.</description></item>
            /// <item><description><b>ddos_ddosorigin_public_intl</b>: Anti-DDoS Origin 2.0 (Pay-as-you-go) on the Alibaba Cloud International site.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>ddos_ddosorigin_public_cn</para>
            /// </summary>
            [NameInMap("CommodityType")]
            [Validation(Required=false)]
            public string CommodityType { get; set; }

            /// <summary>
            /// <para>The Asset overwrite type of the instance. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>1</b>: assets that are assigned public IP addresses across multiple regions worldwide.</description></item>
            /// <item><description><b>2</b>: assets that are assigned public IP addresses across multiple regions in the Chinese mainland.</description></item>
            /// <item><description><b>3</b>: assets that are assigned public IP addresses across multiple regions outside the Chinese mainland.</description></item>
            /// <item><description><b>4</b>: assets that are assigned public IP addresses in a single region worldwide.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("CoverageType")]
            [Validation(Required=false)]
            public int? CoverageType { get; set; }

            /// <summary>
            /// <para>The overdue payment status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: no overdue payments.</description></item>
            /// <item><description><b>1</b>: overdue payment.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("DebtStatus")]
            [Validation(Required=false)]
            public long? DebtStatus { get; set; }

            /// <summary>
            /// <para>The expiration time of the instance. The value is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1640275200000</para>
            /// </summary>
            [NameInMap("ExpireTime")]
            [Validation(Required=false)]
            public long? ExpireTime { get; set; }

            /// <summary>
            /// <para>The purchase time of the instance. The value is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1592886047000</para>
            /// </summary>
            [NameInMap("GmtCreate")]
            [Validation(Required=false)]
            public long? GmtCreate { get; set; }

            /// <summary>
            /// <para>The instance ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ddosbgp-cn-oew1pjrk****</para>
            /// </summary>
            [NameInMap("InstanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>The protection plan type of the instance. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: Professional Edition.</description></item>
            /// <item><description><b>1</b>: Enterprise Edition.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("InstanceType")]
            [Validation(Required=false)]
            public string InstanceType { get; set; }

            /// <summary>
            /// <para>The protocol type of the IP assets protected by the instance. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>IPv4</b>: IPv4.</description></item>
            /// <item><description><b>IPv6</b>: IPv6.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>IPv4</para>
            /// </summary>
            [NameInMap("IpType")]
            [Validation(Required=false)]
            public string IpType { get; set; }

            /// <summary>
            /// <para>The properties of full logs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;mitigationAnalysis&quot;:&quot;on&quot;,&quot;mitigationAnalysisCapacity&quot;:1,&quot;ttl&quot;:180}</para>
            /// </summary>
            [NameInMap("LogExt")]
            [Validation(Required=false)]
            public string LogExt { get; set; }

            /// <summary>
            /// <para>The type of the cloud service associated with the instance. By default, this parameter is not returned. This parameter is returned only when the Anti-DDoS Origin instance is created by using another cloud service. In this case, the code of the cloud service is returned.</para>
            /// <para>Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>gamebox</b>: The Anti-DDoS Origin instance is created by using the Game Security Box service.</description></item>
            /// <item><description><b>eip</b>: The Anti-DDoS Origin instance is created by using an Elastic IP Address (EIP) with Anti-DDoS (Enhanced) enabled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>gamebox</para>
            /// </summary>
            [NameInMap("Product")]
            [Validation(Required=false)]
            public string Product { get; set; }

            /// <summary>
            /// <para>The remark of the instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test</para>
            /// </summary>
            [NameInMap("Remark")]
            [Validation(Required=false)]
            public string Remark { get; set; }

            /// <summary>
            /// <para>The ID of the resource group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>rg-aek3ccjxxxxx</para>
            /// </summary>
            [NameInMap("ResourceGroupId")]
            [Validation(Required=false)]
            public string ResourceGroupId { get; set; }

            /// <summary>
            /// <para>The status of the instance. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>1</b>: normal.</description></item>
            /// <item><description><b>2</b>: expired.</description></item>
            /// <item><description><b>3</b>: released.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>381D5D33-BB8F-395F-8EE4-AE3BB4B523C4</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of Anti-DDoS Origin instances returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Total")]
        [Validation(Required=false)]
        public long? Total { get; set; }

    }

}
