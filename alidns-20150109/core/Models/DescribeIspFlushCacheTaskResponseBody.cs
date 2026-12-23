// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Alidns20150109.Models
{
    public class DescribeIspFlushCacheTaskResponseBody : TeaModel {
        /// <summary>
        /// <para>The time when the task was created. The time is displayed in UTC in the yyyy-MM-ddTHH:mmZ format.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2024-06-14T00:00Z</para>
        /// </summary>
        [NameInMap("CreateTime")]
        [Validation(Required=false)]
        public string CreateTime { get; set; }

        /// <summary>
        /// <para>The timestamp of the task creation time in milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1718323200000</para>
        /// </summary>
        [NameInMap("CreateTimestamp")]
        [Validation(Required=false)]
        public long? CreateTimestamp { get; set; }

        /// <summary>
        /// <para>The domain name refreshed by the task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example.com</para>
        /// </summary>
        [NameInMap("DomainName")]
        [Validation(Required=false)]
        public string DomainName { get; set; }

        /// <summary>
        /// <para>The list of cache refresh results returned by region.</para>
        /// </summary>
        [NameInMap("FlushCacheResults")]
        [Validation(Required=false)]
        public List<DescribeIspFlushCacheTaskResponseBodyFlushCacheResults> FlushCacheResults { get; set; }
        public class DescribeIspFlushCacheTaskResponseBodyFlushCacheResults : TeaModel {
            /// <summary>
            /// <para>The list of DNS node refresh results in the region.</para>
            /// </summary>
            [NameInMap("DnsNodes")]
            [Validation(Required=false)]
            public List<DescribeIspFlushCacheTaskResponseBodyFlushCacheResultsDnsNodes> DnsNodes { get; set; }
            public class DescribeIspFlushCacheTaskResponseBodyFlushCacheResultsDnsNodes : TeaModel {
                /// <summary>
                /// <para>The list of DNS records returned by the DNS node.</para>
                /// </summary>
                [NameInMap("Answers")]
                [Validation(Required=false)]
                public List<DescribeIspFlushCacheTaskResponseBodyFlushCacheResultsDnsNodesAnswers> Answers { get; set; }
                public class DescribeIspFlushCacheTaskResponseBodyFlushCacheResultsDnsNodesAnswers : TeaModel {
                    /// <summary>
                    /// <para>The domain name of the DNS record.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>example.com</para>
                    /// </summary>
                    [NameInMap("Name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                    /// <summary>
                    /// <para>The value of the DNS record.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>192.0.2.1</para>
                    /// </summary>
                    [NameInMap("Record")]
                    [Validation(Required=false)]
                    public string Record { get; set; }

                    /// <summary>
                    /// <para>The TTL of the DNS record, in seconds.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>600</para>
                    /// </summary>
                    [NameInMap("Ttl")]
                    [Validation(Required=false)]
                    public long? Ttl { get; set; }

                    /// <summary>
                    /// <para>The type of the DNS record, such as an A record.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>A</para>
                    /// </summary>
                    [NameInMap("Type")]
                    [Validation(Required=false)]
                    public string Type { get; set; }

                }

                /// <summary>
                /// <para>The IP address of the DNS node.</para>
                /// 
                /// <b>Example:</b>
                /// <para>192.0.2.1</para>
                /// </summary>
                [NameInMap("NodeIp")]
                [Validation(Required=false)]
                public string NodeIp { get; set; }

                /// <summary>
                /// <para>The name of the ISP to which the DNS node belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>China Telecom</para>
                /// </summary>
                [NameInMap("SpName")]
                [Validation(Required=false)]
                public string SpName { get; set; }

                /// <summary>
                /// <para>The cache refresh status of the DNS node.</para>
                /// 
                /// <b>Example:</b>
                /// <para>NOERROR</para>
                /// </summary>
                [NameInMap("Status")]
                [Validation(Required=false)]
                public string Status { get; set; }

            }

            /// <summary>
            /// <para>The province to which the DNS node belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Zhejiang Province</para>
            /// </summary>
            [NameInMap("Province")]
            [Validation(Required=false)]
            public string Province { get; set; }

        }

        /// <summary>
        /// <para>The ID of the cache refresh instance to which the task belongs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>instance-123</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The name of the cache refresh instance to which the task belongs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>updated-name</para>
        /// </summary>
        [NameInMap("InstanceName")]
        [Validation(Required=false)]
        public string InstanceName { get; set; }

        /// <summary>
        /// <para>The ISP refreshed by the task. A value of TELECOM indicates China Telecom.</para>
        /// 
        /// <b>Example:</b>
        /// <para>TELECOM</para>
        /// </summary>
        [NameInMap("Isp")]
        [Validation(Required=false)]
        public string Isp { get; set; }

        /// <summary>
        /// <para>The unique request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>536E9CAD-DB30-4647-AC87-AA5CC38C5382</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The ID of the cache refresh task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123</para>
        /// </summary>
        [NameInMap("TaskId")]
        [Validation(Required=false)]
        public string TaskId { get; set; }

        /// <summary>
        /// <para>The status of the task. Valid values: EXECUTING, SUCCESSFUL, and FAILED.</para>
        /// 
        /// <b>Example:</b>
        /// <para>EXECUTING</para>
        /// </summary>
        [NameInMap("TaskStatus")]
        [Validation(Required=false)]
        public string TaskStatus { get; set; }

    }

}
