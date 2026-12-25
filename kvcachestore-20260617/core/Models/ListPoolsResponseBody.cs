// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Kvcachestore20260617.Models
{
    public class ListPoolsResponseBody : TeaModel {
        /// <summary>
        /// <para>The maximum number of entries returned for a single pagination request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The cursor for the next page. This parameter is empty when no more data is available. This parameter is returned for cursor-based and default pagination, but is not returned when PageNumber and PageSize are explicitly specified.</para>
        /// 
        /// <b>Example:</b>
        /// <para>caeba0bbb2be03f84eb48b699f0a4883</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The current page number. This parameter is valid only when page number-based pagination is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page. This parameter is valid only when page number-based pagination is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The total number of pages. This parameter is returned only when page number-based pagination is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageTotal")]
        [Validation(Required=false)]
        public int? PageTotal { get; set; }

        /// <summary>
        /// <para>The list of pools.</para>
        /// </summary>
        [NameInMap("Pools")]
        [Validation(Required=false)]
        public List<ListPoolsResponseBodyPools> Pools { get; set; }
        public class ListPoolsResponseBodyPools : TeaModel {
            /// <summary>
            /// <para>The access endpoint, which is the user-side endpoint domain name. This parameter is returned only when the access link is active.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ep-xxxxx.epsrv-xxxxx.cn-hangzhou.privatelink.aliyuncs.com</para>
            /// </summary>
            [NameInMap("AccessEndpoint")]
            [Validation(Required=false)]
            public string AccessEndpoint { get; set; }

            /// <summary>
            /// <para>The creation time in ISO 8601 format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-06-18T10:00:00Z</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The pool description.</para>
            /// 
            /// <b>Example:</b>
            /// <para>production g3 pool</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The pool name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>production-pool</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>Pool ID</para>
            /// 
            /// <b>Example:</b>
            /// <para>g3p-xxxxx</para>
            /// </summary>
            [NameInMap("PoolId")]
            [Validation(Required=false)]
            public string PoolId { get; set; }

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
            /// <para>The pool status. Valid values: Creating, Created, Stopping, Stopped, Resuming, and Deleting.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Created</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The zone ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou-a</para>
            /// </summary>
            [NameInMap("ZoneId")]
            [Validation(Required=false)]
            public string ZoneId { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>request-id-xxx</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of pools. This parameter is returned only when page number-based pagination is used or no pagination parameters are specified. The value is -1 when cursor-based pagination is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}
