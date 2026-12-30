// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Adb20211201.Models
{
    public class DescribeSqlPatternCompareReportsRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the AnalyticDB for MySQL instance.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>am-2ze1234567890****</para>
        /// </summary>
        [NameInMap("DBClusterId")]
        [Validation(Required=false)]
        public string DBClusterId { get; set; }

        /// <summary>
        /// <para>The number of entries per page for token pagination. Valid values: 1 to 100.</para>
        /// <para>Default value: 50.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>When you use NextToken to turn pages, this parameter must remain unchanged.</description></item>
        /// <item><description>When you use PageNumber and PageSize for pagination, this parameter does not take effect.</description></item>
        /// <item><description>Use PageNumber and PageSize for pagination.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>50</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The token for the next page.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>Do not specify this parameter for the first query. For subsequent queries, pass the NextToken value returned in the previous response.</description></item>
        /// <item><description>Do not use this parameter together with PageNumber or PageSize.</description></item>
        /// <item><description>Use PageNumber and PageSize for pagination.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>djE6Mjo1MA</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>Sorts the query results by a specified field. The value is a JSON array string, such as <c>[{&quot;Field&quot;:&quot;CreatedAt&quot;,&quot;Type&quot;:&quot;Desc&quot;}]</c>. The array can contain only one object. Parameters:</para>
        /// <list type="bullet">
        /// <item><description>Field: the field by which to sort. Valid values:<list type="bullet">
        /// <item><description>CreatedAt: the time when the report was created.</description></item>
        /// <item><description>StartTime: the start time of Time 1.</description></item>
        /// <item><description>CompareStartTime: the start time of Time 2.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Type: the sort order. The value is not case-sensitive. Valid values:<list type="bullet">
        /// <item><description>Asc: ascending order.</description></item>
        /// <item><description>Desc: descending order.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <para>If you do not specify this parameter, the results are sorted in descending order of the CreatedAt field by default.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;Field&quot;:&quot;CreatedAt&quot;,&quot;Type&quot;:&quot;Desc&quot;}]</para>
        /// </summary>
        [NameInMap("Order")]
        [Validation(Required=false)]
        public string Order { get; set; }

        /// <summary>
        /// <para>The page number. Pages start from 1.</para>
        /// <para>Default value: 1.</para>
        /// <remarks>
        /// <para>This parameter is used together with PageSize. When you specify this parameter, NextToken must be empty.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page. Valid values: 1 to 100.</para>
        /// <para>Default value: 50.</para>
        /// <remarks>
        /// <para>This parameter is used together with PageNumber. When you specify this parameter, NextToken must be empty.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>50</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The region ID of the instance.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-beijing</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

    }

}
