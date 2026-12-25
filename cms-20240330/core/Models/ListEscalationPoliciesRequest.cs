// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ListEscalationPoliciesRequest : TeaModel {
        /// <summary>
        /// <para>The sort order. Valid values: asc (ascending order) and desc (descending order). If this parameter is omitted, the results are sorted in descending order.</para>
        /// 
        /// <b>Example:</b>
        /// <para>desc</para>
        /// </summary>
        [NameInMap("direction")]
        [Validation(Required=false)]
        public string Direction { get; set; }

        /// <summary>
        /// <para>Filters policies by enabling status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Enabled.</description></item>
        /// <item><description>false: Disabled.
        /// If this parameter is omitted, policies are not filtered by enabling status.</description></item>
        /// </list>
        /// </summary>
        [NameInMap("enable")]
        [Validation(Required=false)]
        public bool? Enable { get; set; }

        /// <summary>
        /// <para>The maximum number of entries to return per request. Default value: 20. If you specify a non-positive number, the value is treated as 20. If you specify a number greater than 100, the value is treated as 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>Filters alert escalation policies by name using fuzzy match.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Production alert</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The pagination token. You can omit this parameter in the first request. To retrieve the next page, pass the nextToken value returned in the previous response.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ZXhhbXBsZS1jdXJzb3ItMQ==</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The field by which to sort the results. Valid values: createTime (creation time), updateTime (update time), and enable (enabling status). If this parameter is omitted, the results are sorted by creation time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>updateTime</para>
        /// </summary>
        [NameInMap("orderBy")]
        [Validation(Required=false)]
        public string OrderBy { get; set; }

        /// <summary>
        /// <para>The ID of the alert escalation policy. Filters alert escalation policies by ID using exact match.</para>
        /// 
        /// <b>Example:</b>
        /// <para>8592ef6129ce4fd7acb03584b51c726e</para>
        /// </summary>
        [NameInMap("uuid")]
        [Validation(Required=false)]
        public string Uuid { get; set; }

        /// <summary>
        /// <para>The name of the workspace to query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>my-workspace</para>
        /// </summary>
        [NameInMap("workspace")]
        [Validation(Required=false)]
        public string Workspace { get; set; }

    }

}
