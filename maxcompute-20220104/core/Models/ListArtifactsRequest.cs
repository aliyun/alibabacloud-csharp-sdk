// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class ListArtifactsRequest : TeaModel {
        /// <summary>
        /// <para>The archive filter condition for managed dashboards. This parameter requires managedOnly to be set to true. A value of true queries archived dashboards, and a value of false queries unarchived dashboards. If omitted, dashboards in both states are returned.</para>
        /// </summary>
        [NameInMap("archived")]
        [Validation(Required=false)]
        public bool? Archived { get; set; }

        /// <summary>
        /// <para>Filters the results by conversation ID to return only the artifacts generated in the specified conversation. If left empty, all artifacts of the current account are returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123456789012****#cn-shanghai#1ee04bea-0488-46b6-b85b-827e3cd37e55</para>
        /// </summary>
        [NameInMap("conversationId")]
        [Validation(Required=false)]
        public string ConversationId { get; set; }

        /// <summary>
        /// <para>Specifies whether to return only managed dashboards. Default value: false. If set to true, you can use the archived parameter to filter dashboards by archive status.</para>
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
        /// <para>The file path of the shared report for a system task, which is obtained from the artifact list of the same system task conversation. If you specify this parameter, you must also specify conversationId.</para>
        /// 
        /// <b>Example:</b>
        /// <para>artifacts/1000000000000000#cn-shanghai#ma-exec-01jf8t2k6z1r3h5n7q9xb2cd4e/8f3e4a1c7b582d0690e2f431-m.md</para>
        /// </summary>
        [NameInMap("reportPath")]
        [Validation(Required=false)]
        public string ReportPath { get; set; }

        /// <summary>
        /// <para>Searches for records whose artifact titles contain the specified text. The text can be up to 200 characters in length. The filter conditions from the initial query are retained during pagination.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Order Dashboard</para>
        /// </summary>
        [NameInMap("search")]
        [Validation(Required=false)]
        public string Search { get; set; }

        /// <summary>
        /// <para>Filters the results by artifact type. Valid values: dataset, table, chart, dashboard, report, sql, python, maxframe, and udf. If left empty, artifacts of all types are returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>report</para>
        /// </summary>
        [NameInMap("type")]
        [Validation(Required=false)]
        public string Type { get; set; }

    }

}
