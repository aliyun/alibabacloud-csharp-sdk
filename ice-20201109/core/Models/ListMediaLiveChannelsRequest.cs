// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class ListMediaLiveChannelsRequest : TeaModel {
        /// <summary>
        /// <para>The keyword for the query. Fuzzy match is supported for channel IDs and names.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123</para>
        /// </summary>
        [NameInMap("Keyword")]
        [Validation(Required=false)]
        public string Keyword { get; set; }

        /// <summary>
        /// <para>The number of rows per page for paging in a paged query. Maximum value: 100.
        /// Default value:</para>
        /// <list type="bullet">
        /// <item><description>If the Settings are not specified or the specified value is less than 10, the default value is 10.</description></item>
        /// <item><description>If the specified value in the Settings is greater than 100, the default value is 100.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The query token. Set the value to the NextToken value returned by the previous API call.</para>
        /// 
        /// <b>Example:</b>
        /// <para>caeba0bbb2be03f84eb48b699f0a4883</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The number of entries to skip for a paged query.
        /// If the number of skipped entries exceeds the total number of matched entries, an empty list is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("Skip")]
        [Validation(Required=false)]
        public int? Skip { get; set; }

        /// <summary>
        /// <para>Specifies the collation for sorting channels by creation time. Default value: asc. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>desc: Descending order.</description></item>
        /// <item><description>asc: Ascending order.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>desc</para>
        /// </summary>
        [NameInMap("SortOrder")]
        [Validation(Required=false)]
        public string SortOrder { get; set; }

        /// <summary>
        /// <para>The channel states to query. You can specify multiple states in a JSON array, separated by commas (,).</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;IDLE&quot;,&quot;RUNNING&quot;]</para>
        /// </summary>
        [NameInMap("States")]
        [Validation(Required=false)]
        public string States { get; set; }

    }

}
