// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Alidns20150109.Models
{
    public class DescribePdnsOperateLogsResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of operation logs for Public DNS.</para>
        /// </summary>
        [NameInMap("Logs")]
        [Validation(Required=false)]
        public List<DescribePdnsOperateLogsResponseBodyLogs> Logs { get; set; }
        public class DescribePdnsOperateLogsResponseBodyLogs : TeaModel {
            /// <summary>
            /// <para>The operation action. For example, ADD indicates creation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ADD</para>
            /// </summary>
            [NameInMap("Action")]
            [Validation(Required=false)]
            public string Action { get; set; }

            /// <summary>
            /// <para>The time when the operation occurred. The time is in UTC+8. Format: yyyy-MM-dd HH:mm:ss.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2024-06-14 08:00:00</para>
            /// </summary>
            [NameInMap("OperateTime")]
            [Validation(Required=false)]
            public string OperateTime { get; set; }

            /// <summary>
            /// <para>The type of the business resource involved in the operation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>APP_KEY</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

            /// <summary>
            /// <para>The content of the operation log.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Operation log content</para>
            /// </summary>
            [NameInMap("content")]
            [Validation(Required=false)]
            public string Content { get; set; }

        }

        /// <summary>
        /// <para>The page number of the returned result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public long? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries returned on each page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public long? PageSize { get; set; }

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
        /// <para>49</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public long? TotalCount { get; set; }

    }

}
