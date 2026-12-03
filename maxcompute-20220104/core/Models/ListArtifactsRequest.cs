// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class ListArtifactsRequest : TeaModel {
        /// <summary>
        /// <para>The archive filter condition for managed dashboards. This parameter requires <c>managedOnly=true</c>. Set this parameter to <c>true</c> to query archived dashboards, or <c>false</c> to query unarchived dashboards. If you omit this parameter, dashboards in both states are returned.</para>
        /// </summary>
        [NameInMap("archived")]
        [Validation(Required=false)]
        public bool? Archived { get; set; }

        /// <summary>
        /// <para>Filters the results by conversation ID. Only artifacts generated in the specified conversation are returned. If you leave this parameter empty, all artifacts for the current account are returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123456789012****#cn-shanghai#1ee04bea-0488-46b6-b85b-827e3cd37e55</para>
        /// </summary>
        [NameInMap("conversationId")]
        [Validation(Required=false)]
        public string ConversationId { get; set; }

        /// <summary>
        /// <para>Specifies whether to return only managed dashboards. Default value: <c>false</c>. If you set this parameter to <c>true</c>, you can use the <c>archived</c> parameter to filter dashboards by archive status.</para>
        /// </summary>
        [NameInMap("managedOnly")]
        [Validation(Required=false)]
        public bool? ManagedOnly { get; set; }

        /// <summary>
        /// <para>The maximum number of artifacts to return in the current request. Valid values: 1 to 200. Default value: 50.</para>
        /// 
        /// <b>Example:</b>
        /// <para>50</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token. Leave this parameter empty for the first query. For subsequent queries, pass the nextToken value returned in the previous response. If the returned nextToken is empty, no more data is available.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJvZmZzZXQiOjUwfQ==</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>Queries records whose artifact titles contain the specified text. The text can be up to 200 characters in length. When you paginate through the results, use the same filter conditions as the first query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Order dashboard</para>
        /// </summary>
        [NameInMap("search")]
        [Validation(Required=false)]
        public string Search { get; set; }

        /// <summary>
        /// <para>Filters the results by artifact type. Valid values: dataset, table, chart, dashboard, report, sql, python, maxframe, and udf. If you leave this parameter empty, artifacts of all types are returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>report</para>
        /// </summary>
        [NameInMap("type")]
        [Validation(Required=false)]
        public string Type { get; set; }

    }

}
