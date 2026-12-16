// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class AggregateAppDatabaseRecordsResponseBody : TeaModel {
        /// <summary>
        /// <para>The error code returned when the request fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SITE_ACCESS_DENIED</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The aggregation results of the site content records.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public AggregateAppDatabaseRecordsResponseBodyData Data { get; set; }
        public class AggregateAppDatabaseRecordsResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The grouping and aggregation results. Each row contains the grouping fields and the metrics named by the Alias parameter.</para>
            /// </summary>
            [NameInMap("Rows")]
            [Validation(Required=false)]
            public List<Dictionary<string, object>> Rows { get; set; }

            /// <summary>
            /// <para>The list of available values summarized by product specification name.</para>
            /// </summary>
            [NameInMap("Specs")]
            [Validation(Required=false)]
            public List<Dictionary<string, object>> Specs { get; set; }

            /// <summary>
            /// <para>The list of distinct values for the specified field.</para>
            /// </summary>
            [NameInMap("Values")]
            [Validation(Required=false)]
            public List<object> Values { get; set; }

        }

        /// <summary>
        /// <para>The error message returned when the request fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>You do not have permissions to access the target site</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request. You can use this ID to troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2BF206B1-8ACB-48D1-9578-3BEF56881FC9</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request was successful. For batch operations, also check the processing result of each record.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
