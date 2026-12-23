// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Alidns20150109.Models
{
    public class DescribeIspFlushCacheInstancesResponseBody : TeaModel {
        /// <summary>
        /// <para>The ISP cache refresh instances that match the query conditions.</para>
        /// </summary>
        [NameInMap("IspFlushCacheInstances")]
        [Validation(Required=false)]
        public List<DescribeIspFlushCacheInstancesResponseBodyIspFlushCacheInstances> IspFlushCacheInstances { get; set; }
        public class DescribeIspFlushCacheInstancesResponseBodyIspFlushCacheInstances : TeaModel {
            /// <summary>
            /// <para>The time when the instance expires. The time is in UTC and follows the yyyy-MM-ddTHH:mmZ format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2024-06-14T00:00Z</para>
            /// </summary>
            [NameInMap("ExpireTime")]
            [Validation(Required=false)]
            public string ExpireTime { get; set; }

            /// <summary>
            /// <para>The UNIX timestamp in milliseconds when the instance expires.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1718323200000</para>
            /// </summary>
            [NameInMap("ExpireTimestamp")]
            [Validation(Required=false)]
            public long? ExpireTimestamp { get; set; }

            /// <summary>
            /// <para>The ID of the cache refresh instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>instance-123</para>
            /// </summary>
            [NameInMap("InstanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>The name of the cache refresh instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>updated-name</para>
            /// </summary>
            [NameInMap("InstanceName")]
            [Validation(Required=false)]
            public string InstanceName { get; set; }

            /// <summary>
            /// <para>The ISP to which the instance belongs. Valid values: TELECOM.</para>
            /// 
            /// <b>Example:</b>
            /// <para>TELECOM</para>
            /// </summary>
            [NameInMap("Isp")]
            [Validation(Required=false)]
            public string Isp { get; set; }

            /// <summary>
            /// <para>The cache refresh quota information for the instance.</para>
            /// </summary>
            [NameInMap("QuotaInfo")]
            [Validation(Required=false)]
            public DescribeIspFlushCacheInstancesResponseBodyIspFlushCacheInstancesQuotaInfo QuotaInfo { get; set; }
            public class DescribeIspFlushCacheInstancesResponseBodyIspFlushCacheInstancesQuotaInfo : TeaModel {
                /// <summary>
                /// <para>The total cache refresh quota available to the instance.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("InstanceQuota")]
                [Validation(Required=false)]
                public int? InstanceQuota { get; set; }

                /// <summary>
                /// <para>The used cache refresh quota of the instance.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("InstanceQuotaUsed")]
                [Validation(Required=false)]
                public int? InstanceQuotaUsed { get; set; }

            }

            /// <summary>
            /// <para>The instance status. Valid values: NORMAL for normal, EXHAUSTED for quota exhausted, and EXPIRED for expired.</para>
            /// 
            /// <b>Example:</b>
            /// <para>NORMAL</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The version code of the plan associated with the instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1.0</para>
            /// </summary>
            [NameInMap("VersionCode")]
            [Validation(Required=false)]
            public string VersionCode { get; set; }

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
        /// <para>The ID of the request.</para>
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
