// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ons20190214.Models
{
    public class OnsInstanceBaseInfoResponseBody : TeaModel {
        /// <summary>
        /// <para>The instance information object.</para>
        /// </summary>
        [NameInMap("InstanceBaseInfo")]
        [Validation(Required=false)]
        public OnsInstanceBaseInfoResponseBodyInstanceBaseInfo InstanceBaseInfo { get; set; }
        public class OnsInstanceBaseInfoResponseBodyInstanceBaseInfo : TeaModel {
            /// <summary>
            /// <para>The time when the instance was created.
            /// The value of this parameter is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1570701259403</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The endpoints for different protocols.</para>
            /// </summary>
            [NameInMap("Endpoints")]
            [Validation(Required=false)]
            public OnsInstanceBaseInfoResponseBodyInstanceBaseInfoEndpoints Endpoints { get; set; }
            public class OnsInstanceBaseInfoResponseBodyInstanceBaseInfoEndpoints : TeaModel {
                /// <summary>
                /// <para>The internal endpoint for the HTTP protocol.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="http://138015630679****.mqrest.cn-chengdu-internal.aliyuncs.com">http://138015630679****.mqrest.cn-chengdu-internal.aliyuncs.com</a></para>
                /// </summary>
                [NameInMap("HttpInternalEndpoint")]
                [Validation(Required=false)]
                public string HttpInternalEndpoint { get; set; }

                /// <summary>
                /// <para>The public endpoint for the HTTP protocol.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="http://138015630679****.mqrest.cn-chengdu.aliyuncs.com">http://138015630679****.mqrest.cn-chengdu.aliyuncs.com</a></para>
                /// </summary>
                [NameInMap("HttpInternetEndpoint")]
                [Validation(Required=false)]
                public string HttpInternetEndpoint { get; set; }

                /// <summary>
                /// <para>The public endpoint for the HTTPS protocol.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://138015630679****.mqrest.cn-chengdu.aliyuncs.com">https://138015630679****.mqrest.cn-chengdu.aliyuncs.com</a></para>
                /// </summary>
                [NameInMap("HttpInternetSecureEndpoint")]
                [Validation(Required=false)]
                public string HttpInternetSecureEndpoint { get; set; }

                /// <summary>
                /// <para>The internal endpoint for the TCP protocol.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="http://MQ_INST_138015630679****_BAAy1Hac.cn-chengdu.mq-internal.aliyuncs.com:8080">http://MQ_INST_138015630679****_BAAy1Hac.cn-chengdu.mq-internal.aliyuncs.com:8080</a></para>
                /// </summary>
                [NameInMap("TcpEndpoint")]
                [Validation(Required=false)]
                public string TcpEndpoint { get; set; }

                /// <summary>
                /// <para>The public endpoint for the TCP protocol.</para>
                /// <list type="bullet">
                /// <item><description>Only instances in the China (Chengdu), China (Qingdao), or China (Shenzhen) region support public endpoints for the TCP protocol.</description></item>
                /// <item><description>To use a public endpoint for the TCP protocol, you must upgrade the client SDK to the corresponding version:<list type="bullet">
                /// <item><description>TCP SDK for Java: version 2.0.0.Final or later. For more information, see <a href="https://help.aliyun.com/document_detail/325569.html">Release notes for TCP SDK for Java</a>.</description></item>
                /// <item><description>TCP SDK for C++: version 3.0.0 or later. For more information, see <a href="https://help.aliyun.com/document_detail/325570.html">Release notes for TCP SDK for C++</a>.</description></item>
                /// </list>
                /// </description></item>
                /// <item><description>You are charged for Internet traffic when you use a public endpoint for the TCP protocol. For more information about billing, see <a href="https://help.aliyun.com/document_detail/325571.html">Internet traffic fees</a>.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para><a href="http://MQ_INST_138015630679****_BAAy1Hac.mq.cn-chengdu.aliyuncs.com:80">http://MQ_INST_138015630679****_BAAy1Hac.mq.cn-chengdu.aliyuncs.com:80</a></para>
                /// </summary>
                [NameInMap("TcpInternetEndpoint")]
                [Validation(Required=false)]
                public string TcpInternetEndpoint { get; set; }

            }

            /// <summary>
            /// <para>Specifies whether the instance has a namespace. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><b>true</b>: The instance has an independent namespace. Resource names must be unique within the instance but can be duplicated across instances.</para>
            /// </description></item>
            /// <item><description><para><b>false</b>: The instance does not have an independent namespace. Resource names must be globally unique within and across instances.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("IndependentNaming")]
            [Validation(Required=false)]
            public bool? IndependentNaming { get; set; }

            /// <summary>
            /// <para>The instance ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>MQ_INST_138015630679****_BAAy1Hac</para>
            /// </summary>
            [NameInMap("InstanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>The name of the instance.</para>
            /// <para>The name must be 3 to 64 characters in length and can contain letters, digits, hyphens (-), and underscores (_).</para>
            /// 
            /// <b>Example:</b>
            /// <para>test</para>
            /// </summary>
            [NameInMap("InstanceName")]
            [Validation(Required=false)]
            public string InstanceName { get; set; }

            /// <summary>
            /// <para>The instance status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><b>0</b>: The Enterprise Platinum Edition instance is in deployment.</para>
            /// </description></item>
            /// <item><description><para><b>2</b>: The standard instance has an overdue payment.</para>
            /// </description></item>
            /// <item><description><para><b>5</b>: The standard instance or Enterprise Platinum Edition instance is running.</para>
            /// </description></item>
            /// <item><description><para><b>7</b>: The Enterprise Platinum Edition instance is being upgraded and is active.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("InstanceStatus")]
            [Validation(Required=false)]
            public int? InstanceStatus { get; set; }

            /// <summary>
            /// <para>The type of the instance. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><b>1</b>: standard (pay-as-you-go) instance</para>
            /// </description></item>
            /// <item><description><para><b>2</b>: Enterprise Platinum Edition (subscription) instance</para>
            /// </description></item>
            /// </list>
            /// <para>For more information about the instance types and specifications of ApsaraMQ for RocketMQ, see <a href="https://help.aliyun.com/document_detail/185261.html">Instance specifications</a>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("InstanceType")]
            [Validation(Required=false)]
            public int? InstanceType { get; set; }

            /// <summary>
            /// <para>The maximum transactions per second (TPS) for sending and receiving messages. Valid values:
            /// 5000, 10000, 20000, 50000, 100000, 200000, 300000, 500000, 800000, and 1000000.</para>
            /// <para>For more information, see the buy page.</para>
            /// <remarks>
            /// <para>This parameter applies only to ApsaraMQ for RocketMQ Enterprise Platinum Edition instances.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>10000</para>
            /// </summary>
            [NameInMap("MaxTps")]
            [Validation(Required=false)]
            public long? MaxTps { get; set; }

            /// <summary>
            /// <para>The expiration time of the Enterprise Platinum Edition instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1603555200000</para>
            /// </summary>
            [NameInMap("ReleaseTime")]
            [Validation(Required=false)]
            public long? ReleaseTime { get; set; }

            /// <summary>
            /// <para>The remarks.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ons-cn-m7r1r5f****</para>
            /// </summary>
            [NameInMap("Remark")]
            [Validation(Required=false)]
            public string Remark { get; set; }

            /// <summary>
            /// <para>Specifies whether the classic network is supported. Valid values:
            /// 0: Unknown
            /// 1: Supported
            /// 2: Not supported</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("SupportClassic")]
            [Validation(Required=false)]
            public int? SupportClassic { get; set; }

            /// <summary>
            /// <para>The maximum number of topics that can be created in the instance. Valid values:
            /// 25, 50, 100, 300, and 500.</para>
            /// <remarks>
            /// <para>This parameter applies only to ApsaraMQ for RocketMQ Enterprise Platinum Edition instances.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>50</para>
            /// </summary>
            [NameInMap("TopicCapacity")]
            [Validation(Required=false)]
            public int? TopicCapacity { get; set; }

            /// <summary>
            /// <para>The commodity ID of the instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ons-cn-m7r1r5f****</para>
            /// </summary>
            [NameInMap("spInstanceId")]
            [Validation(Required=false)]
            public string SpInstanceId { get; set; }

            /// <summary>
            /// <para>The sales type of the instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("spInstanceType")]
            [Validation(Required=false)]
            public int? SpInstanceType { get; set; }

        }

        /// <summary>
        /// <para>The common parameter. The ID of each request is unique and can be used for troubleshooting and locating issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>6CC46974-65E8-4C20-AB07-D20D102E****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
