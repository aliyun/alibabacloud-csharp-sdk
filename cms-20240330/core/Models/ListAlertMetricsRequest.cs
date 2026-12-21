// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ListAlertMetricsRequest : TeaModel {
        /// <summary>
        /// <para>The unique ID of the metric.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cpu.usage</para>
        /// </summary>
        [NameInMap("alertMetricId")]
        [Validation(Required=false)]
        public string AlertMetricId { get; set; }

        /// <summary>
        /// <para>The metric group ID used to filter metrics within the group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>web-service-group</para>
        /// </summary>
        [NameInMap("group")]
        [Validation(Required=false)]
        public string Group { get; set; }

        /// <summary>
        /// <para>Specifies whether to include detail fields such as exprTemplate, params, and filters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("includeDetails")]
        [Validation(Required=false)]
        public bool? IncludeDetails { get; set; }

        /// <summary>
        /// <para>Specifies the language for the alert metric text. If you pass <c>en</c> (case-insensitive), the English metric data is used. If you omit this parameter or pass other values, the default metric data is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>en</para>
        /// </summary>
        [NameInMap("lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The maximum number of results to return.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1004</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The page number to query, passed as a string. The starting page and default page are both page 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

    }

}
