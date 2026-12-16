// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class AggregateAppDatabaseRecordsRequest : TeaModel {
        /// <summary>
        /// <para>The business ID of the target site. Specify a site that the current account has permissions to manage and for which standard CMS is initialized.</para>
        /// 
        /// <b>Example:</b>
        /// <para>WS20261215090000000001</para>
        /// </summary>
        [NameInMap("BizId")]
        [Validation(Required=false)]
        public string BizId { get; set; }

        /// <summary>
        /// <para>The name of the field used to query distinct values. This parameter applies only to the distinct_values mode.</para>
        /// 
        /// <b>Example:</b>
        /// <para>status</para>
        /// </summary>
        [NameInMap("DistinctField")]
        [Validation(Required=false)]
        public string DistinctField { get; set; }

        /// <summary>
        /// <para>The list of filter conditions. Each condition specifies a field (Field), an operator (Op), and a comparison value (Value).</para>
        /// </summary>
        [NameInMap("Filters")]
        [Validation(Required=false)]
        public List<Dictionary<string, object>> Filters { get; set; }

        /// <summary>
        /// <para>The list of grouping fields. You can specify up to two fields. This parameter is used only in group_agg mode.</para>
        /// </summary>
        [NameInMap("GroupBy")]
        [Validation(Required=false)]
        public List<string> GroupBy { get; set; }

        /// <summary>
        /// <para>Specifies whether to include soft-deleted primary records. Default value: false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("IncludeDeleted")]
        [Validation(Required=false)]
        public bool? IncludeDeleted { get; set; }

        /// <summary>
        /// <para>The maximum number of rows to return in the aggregation results. Maximum value: 2000.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("Limit")]
        [Validation(Required=false)]
        public int? Limit { get; set; }

        /// <summary>
        /// <para>The list of aggregation metrics. The Op parameter supports count, min, and max. The Field parameter specifies the field to be aggregated, and the Alias parameter specifies the name of the result column.</para>
        /// </summary>
        [NameInMap("Metrics")]
        [Validation(Required=false)]
        public List<Dictionary<string, object>> Metrics { get; set; }

        /// <summary>
        /// <para>The statistical method. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>group_agg: Performs grouping and aggregation by field.</description></item>
        /// <item><description>distinct_values: Queries values to deduplicate.</description></item>
        /// <item><description>jsonb_specs_summary: Summarizes product specifications.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>group_agg</para>
        /// </summary>
        [NameInMap("Mode")]
        [Validation(Required=false)]
        public string Mode { get; set; }

        /// <summary>
        /// <para>The name of the site content table. Use lowercase letters for the table name. The valid values depend on the operation. For example, products represents products.</para>
        /// 
        /// <b>Example:</b>
        /// <para>products</para>
        /// </summary>
        [NameInMap("Table")]
        [Validation(Required=false)]
        public string Table { get; set; }

    }

}
