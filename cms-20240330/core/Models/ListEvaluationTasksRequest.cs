// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ListEvaluationTasksRequest : TeaModel {
        /// <summary>
        /// <para>The channel parameter used when querying evaluation tasks, passed as a string.</para>
        /// 
        /// <b>Example:</b>
        /// <para>console</para>
        /// </summary>
        [NameInMap("channel")]
        [Validation(Required=false)]
        public string Channel { get; set; }

        /// <summary>
        /// <para>The data source type used to filter evaluation tasks, such as application call traces.</para>
        /// 
        /// <b>Example:</b>
        /// <para>trace</para>
        /// </summary>
        [NameInMap("dataType")]
        [Validation(Required=false)]
        public string DataType { get; set; }

        /// <summary>
        /// <para>The maximum number of evaluation tasks to return per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token returned in the previous response to query the next page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJsYXN0SWQiOjEwMCwib2Zmc2V0IjoxMH0=</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The current status used to filter evaluation tasks, such as running.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Running</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The tags used to filter evaluation tasks. Passed as a string, with the example using JSON object text. URL encoding is handled by the client when required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;env&quot;:&quot;test&quot;}</para>
        /// </summary>
        [NameInMap("tags")]
        [Validation(Required=false)]
        public string Tags { get; set; }

        /// <summary>
        /// <para>The execution mode used to filter evaluation tasks.</para>
        /// 
        /// <b>Example:</b>
        /// <para>batch</para>
        /// </summary>
        [NameInMap("taskMode")]
        [Validation(Required=false)]
        public string TaskMode { get; set; }

        /// <summary>
        /// <para>The task name used to filter evaluation tasks.</para>
        /// 
        /// <b>Example:</b>
        /// <para>trace_quality_eval</para>
        /// </summary>
        [NameInMap("taskName")]
        [Validation(Required=false)]
        public string TaskName { get; set; }

        /// <summary>
        /// <para>The name of the workspace to which the evaluation tasks to be queried belong.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eval-demo</para>
        /// </summary>
        [NameInMap("workspace")]
        [Validation(Required=false)]
        public string Workspace { get; set; }

    }

}
