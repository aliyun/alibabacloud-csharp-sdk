// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ListChokePointNodeResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of choke points.</para>
        /// </summary>
        [NameInMap("ChokePointNodeList")]
        [Validation(Required=false)]
        public List<ListChokePointNodeResponseBodyChokePointNodeList> ChokePointNodeList { get; set; }
        public class ListChokePointNodeResponseBodyChokePointNodeList : TeaModel {
            /// <summary>
            /// <para>The details of the node. The value is a JSON string, and the content varies based on the node type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;key&quot;:&quot;value&quot;}</para>
            /// </summary>
            [NameInMap("NodeDetail")]
            [Validation(Required=false)]
            public string NodeDetail { get; set; }

            /// <summary>
            /// <para>The name of the node.</para>
            /// 
            /// <b>Example:</b>
            /// <para>admin-role</para>
            /// </summary>
            [NameInMap("NodeName")]
            [Validation(Required=false)]
            public string NodeName { get; set; }

            /// <summary>
            /// <para>The node type. Valid values: role, user_group, access_key, host, bucket, mag, and credential. The actual values are subject to the server configuration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>host</para>
            /// </summary>
            [NameInMap("NodeType")]
            [Validation(Required=false)]
            public string NodeType { get; set; }

            /// <summary>
            /// <para>The UUID of the choke point.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cp-8vb3a9f2d1e0****</para>
            /// </summary>
            [NameInMap("NodeUuid")]
            [Validation(Required=false)]
            public string NodeUuid { get; set; }

            /// <summary>
            /// <para>The number of sensitive assets associated with the node.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("SensitiveAssetCount")]
            [Validation(Required=false)]
            public int? SensitiveAssetCount { get; set; }

            /// <summary>
            /// <para>The number of attack paths that pass through the node.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("ThroughPathCount")]
            [Validation(Required=false)]
            public int? ThroughPathCount { get; set; }

        }

        /// <summary>
        /// <para>The pagination information.</para>
        /// </summary>
        [NameInMap("PageInfo")]
        [Validation(Required=false)]
        public ListChokePointNodeResponseBodyPageInfo PageInfo { get; set; }
        public class ListChokePointNodeResponseBodyPageInfo : TeaModel {
            /// <summary>
            /// <para>The number of entries on the current page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("Count")]
            [Validation(Required=false)]
            public int? Count { get; set; }

            /// <summary>
            /// <para>The current page number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("CurrentPage")]
            [Validation(Required=false)]
            public int? CurrentPage { get; set; }

            /// <summary>
            /// <para>The number of entries returned per page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("PageSize")]
            [Validation(Required=false)]
            public int? PageSize { get; set; }

            /// <summary>
            /// <para>The total number of entries.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("TotalCount")]
            [Validation(Required=false)]
            public int? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3B3F3A90-46A5-4023-A2D8-D68B14262F96</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
