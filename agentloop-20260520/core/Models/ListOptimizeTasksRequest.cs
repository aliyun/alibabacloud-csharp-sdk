// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentLoop20260520.Models
{
    public class ListOptimizeTasksRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to query only tasks with active runs. If you set this parameter to true, only optimization tasks with queued or running instances are returned, including instances that are being published or automatically applied. If this parameter is omitted, tasks are not filtered by run status. The value false is not supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("hasActiveRun")]
        [Validation(Required=false)]
        public bool? HasActiveRun { get; set; }

        /// <summary>
        /// <para>The maximum number of entries to return. Default value: 20. Maximum value: 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The prefix of the task name used for exact match. The match is case-sensitive and supports up to 128 characters. Underscores and percent signs are matched as literal characters. If this parameter is omitted, no filtering is applied.</para>
        /// 
        /// <b>Example:</b>
        /// <para>opt_my_project_</para>
        /// </summary>
        [NameInMap("namePrefix")]
        [Validation(Required=false)]
        public string NamePrefix { get; set; }

        /// <summary>
        /// <para>The pagination token.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MTIzNDU2Nzg5MA==</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The task status used to filter results.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Enabled</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The task type used to filter results.</para>
        /// 
        /// <b>Example:</b>
        /// <para>EfficiencyAnalysis</para>
        /// </summary>
        [NameInMap("type")]
        [Validation(Required=false)]
        public string Type { get; set; }

    }

}
