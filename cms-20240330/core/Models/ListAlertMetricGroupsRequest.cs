// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ListAlertMetricGroupsRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the alert metric group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>group-ecs</para>
        /// </summary>
        [NameInMap("alertMetricGroupId")]
        [Validation(Required=false)]
        public string AlertMetricGroupId { get; set; }

        /// <summary>
        /// <para>Filters the results by the prefix of the alert metric group ID. If a non-empty value is specified, only groups whose IDs start with this value are returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>group-</para>
        /// </summary>
        [NameInMap("alertMetricGroupIdPrefix")]
        [Validation(Required=false)]
        public string AlertMetricGroupIdPrefix { get; set; }

        /// <summary>
        /// <para>The data source type used to filter alert metric groups that support a specific data source type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ecs</para>
        /// </summary>
        [NameInMap("datasourceType")]
        [Validation(Required=false)]
        public string DatasourceType { get; set; }

        /// <summary>
        /// <para>Specifies whether to include configuration details such as params and filters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("includeDetails")]
        [Validation(Required=false)]
        public bool? IncludeDetails { get; set; }

        /// <summary>
        /// <para>Specifies the display language for the alert metric group content. If you specify <c>en</c>, the English version of the group content is queried. The value <c>en</c> is case-insensitive.</para>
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
        /// <para>300</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token.</para>
        /// 
        /// <b>Example:</b>
        /// <para>aa9d0e569b880xxx</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

    }

}
