// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentLoop20260520.Models
{
    public class ListDatasetsResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of datasets on the current page.</para>
        /// </summary>
        [NameInMap("datasets")]
        [Validation(Required=false)]
        public List<ListDatasetsResponseBodyDatasets> Datasets { get; set; }
        public class ListDatasetsResponseBodyDatasets : TeaModel {
            /// <summary>
            /// <para>The name of the AgentSpace.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sop-agent</para>
            /// </summary>
            [NameInMap("agentSpace")]
            [Validation(Required=false)]
            public string AgentSpace { get; set; }

            /// <summary>
            /// <para>The time when the resource was created, in RFC 3339 format.</para>
            /// <para>Use the UTC time format: yyyy-MM-ddTHH:mm:ssZ</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-01-19T02:11:02Z</para>
            /// </summary>
            [NameInMap("createTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The name of the dataset.</para>
            /// 
            /// <b>Example:</b>
            /// <para>product_faq_dataset</para>
            /// </summary>
            [NameInMap("datasetName")]
            [Validation(Required=false)]
            public string DatasetName { get; set; }

            /// <summary>
            /// <para>The description of the dataset.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Product FAQ dataset for semantic search</para>
            /// </summary>
            [NameInMap("description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>Indicates whether the dataset is favorited.</para>
            /// </summary>
            [NameInMap("isFavorite")]
            [Validation(Required=false)]
            public bool? IsFavorite { get; set; }

            /// <summary>
            /// <para>The labels of the dataset.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{
            ///     &quot;Agent&quot;: [&quot;Member Marketing&quot;]
            /// }</para>
            /// </summary>
            [NameInMap("labels")]
            [Validation(Required=false)]
            public Dictionary<string, List<string>> Labels { get; set; }

            /// <summary>
            /// <para>The region ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-shanghai</para>
            /// </summary>
            [NameInMap("regionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The data retention period in days.</para>
            /// 
            /// <b>Example:</b>
            /// <para>7</para>
            /// </summary>
            [NameInMap("ttlDays")]
            [Validation(Required=false)]
            public int? TtlDays { get; set; }

            /// <summary>
            /// <para>The time when the resource was last updated, in RFC 3339 format.</para>
            /// <para>Use the UTC time format: yyyy-MM-ddTHH:mm:ssZ</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-05-18T02:21:32Z</para>
            /// </summary>
            [NameInMap("updateTime")]
            [Validation(Required=false)]
            public string UpdateTime { get; set; }

        }

        /// <summary>
        /// <para>The maximum number of entries to return for this request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The token for the next page of query results. If the total number of returned entries exceeds the maxResults limit, the data is truncated. You can use nextToken to query the next page of data.</para>
        /// 
        /// <b>Example:</b>
        /// <para>umaQfI7x758Ns4TgWrj8yA3fYlnk7dJgsfhMrSViRY8=</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>90F52F93-8800-5A71-8737-18F34BA90166</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of records.</para>
        /// 
        /// <b>Example:</b>
        /// <para>33</para>
        /// </summary>
        [NameInMap("total")]
        [Validation(Required=false)]
        public int? Total { get; set; }

    }

}
