// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Rds20140815.Models
{
    public class DescribeSQLCatalogTemplatesRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the ApsaraDB RDS instance.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rm-example</para>
        /// </summary>
        [NameInMap("DBInstanceId")]
        [Validation(Required=false)]
        public string DBInstanceId { get; set; }

        /// <summary>
        /// <para>The name of the primary database. This parameter supports single-value exact match filtering.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example_db</para>
        /// </summary>
        [NameInMap("DatabaseName")]
        [Validation(Required=false)]
        public string DatabaseName { get; set; }

        /// <summary>
        /// <para>The end time of the window. The time must be in RFC 3339 format and include the time zone. The window is left-closed and right-open, with a maximum duration of 7 days.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-12-01T00:00:00Z</para>
        /// </summary>
        [NameInMap("EndTime")]
        [Validation(Required=false)]
        public string EndTime { get; set; }

        /// <summary>
        /// <para>Specifies whether to return the parameterized SQL text in window mode. Default value: false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("IncludeSQL")]
        [Validation(Required=false)]
        public bool? IncludeSQL { get; set; }

        /// <summary>
        /// <para>Specifies whether to return the bucketed trend for the fixed top 5 members by total execution count in window mode.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("IncludeTrend")]
        [Validation(Required=false)]
        public bool? IncludeTrend { get; set; }

        /// <summary>
        /// <para>The maximum number of entries to return per page. Default value: 100. Maximum value: 500.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The opaque cursor for the next page. If the cursor becomes invalid due to catalog changes, retry the query from the first page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>opaque-token-from-previous-response</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The ID of the region where the instance resides. The request uses the ApsaraDB RDS endpoint of this region.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-beijing</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The SQL type. This parameter supports single-value exact match filtering, such as SELECT.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SELECT</para>
        /// </summary>
        [NameInMap("SQLType")]
        [Validation(Required=false)]
        public string SQLType { get; set; }

        /// <summary>
        /// <para>The field by which to sort the normal list. Valid values: EXECUTION_COUNT_7D, ERROR_RATE_7D, AVG_LATENCY_US_7D, MAX_LATENCY_US_7D, ROWS_EXAMINED_7D, FIRST_SEEN_AT, and LAST_SEEN_AT. For window analysis, the original interval enumerations are used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example</para>
        /// </summary>
        [NameInMap("SortBy")]
        [Validation(Required=false)]
        public string SortBy { get; set; }

        /// <summary>
        /// <para>The sort order for the normal template list. Valid values: ASC and DESC. Default value: DESC. This parameter is not supported for window analysis.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example</para>
        /// </summary>
        [NameInMap("SortOrder")]
        [Validation(Required=false)]
        public string SortOrder { get; set; }

        /// <summary>
        /// <para>The start time of the window. The time must be in RFC 3339 format and include the time zone. This parameter is required when WindowAnalysis is set to true.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-12-01T00:00:00Z</para>
        /// </summary>
        [NameInMap("StartTime")]
        [Validation(Required=false)]
        public string StartTime { get; set; }

        /// <summary>
        /// <para>The text keyword of the tables involved in the normal template list. The match is case-sensitive and literal. This parameter does not indicate table member matching and is not supported for window analysis.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example</para>
        /// </summary>
        [NameInMap("TableKeyword")]
        [Validation(Required=false)]
        public string TableKeyword { get; set; }

        /// <summary>
        /// <para>The bucket width for the window trend. Valid values: 1m, 5m, 15m, 1h, 6h, and 1d. By default, the bucket width is adaptive, and the total number of data points is up to 1,000.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1h</para>
        /// </summary>
        [NameInMap("TimeBucketInterval")]
        [Validation(Required=false)]
        public string TimeBucketInterval { get; set; }

        /// <summary>
        /// <para>Specifies whether to explicitly enable the selected window analysis. By default, the 7-day profile list is retained.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("WindowAnalysis")]
        [Validation(Required=false)]
        public bool? WindowAnalysis { get; set; }

    }

}
