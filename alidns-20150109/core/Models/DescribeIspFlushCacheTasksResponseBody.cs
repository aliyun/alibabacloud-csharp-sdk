// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Alidns20150109.Models
{
    public class DescribeIspFlushCacheTasksResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of cache refresh tasks that match the query conditions.</para>
        /// </summary>
        [NameInMap("IspFlushCacheTasks")]
        [Validation(Required=false)]
        public List<DescribeIspFlushCacheTasksResponseBodyIspFlushCacheTasks> IspFlushCacheTasks { get; set; }
        public class DescribeIspFlushCacheTasksResponseBodyIspFlushCacheTasks : TeaModel {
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
            /// <para>The timestamp when the task was created, in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1718323200000</para>
            /// </summary>
            [NameInMap("CreateTimestamp")]
            [Validation(Required=false)]
            public long? CreateTimestamp { get; set; }

            /// <summary>
            /// <para>The domain name that is refreshed by the task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example.com</para>
            /// </summary>
            [NameInMap("DomainName")]
            [Validation(Required=false)]
            public string DomainName { get; set; }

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

        /// <summary>
        /// <para>The current page number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries returned per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The unique ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>536E9CAD-DB30-4647-AC87-AA5CC38C5382</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of entries that match the query conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("TotalItems")]
        [Validation(Required=false)]
        public int? TotalItems { get; set; }

        /// <summary>
        /// <para>The total number of pages that match the query conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("TotalPages")]
        [Validation(Required=false)]
        public int? TotalPages { get; set; }

    }

}
