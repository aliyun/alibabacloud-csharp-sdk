// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Alidns20150109.Models
{
    public class DescribeRecordStatisticsSummaryRequest : TeaModel {
        /// <summary>
        /// <para>The domain name.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example.top</para>
        /// </summary>
        [NameInMap("DomainName")]
        [Validation(Required=false)]
        public string DomainName { get; set; }

        /// <summary>
        /// <para>The domain name type. This parameter is case-insensitive. Valid values: </para>
        /// <list type="bullet">
        /// <item><description><para>PUBLIC: authoritative hosted domain name (default).</para>
        /// </description></item>
        /// <item><description><para>CACHE: authoritative proxy domain name.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>PUBLIC</para>
        /// </summary>
        [NameInMap("DomainType")]
        [Validation(Required=false)]
        public string DomainType { get; set; }

        /// <summary>
        /// <para>The end time of the query. Format: <b>YYYY-MM-DD</b>.</para>
        /// <para>Default value: the current day.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2019-07-04</para>
        /// </summary>
        [NameInMap("EndDate")]
        [Validation(Required=false)]
        public string EndDate { get; set; }

        /// <summary>
        /// <para>The keyword. The search is performed in the &quot;%Keyword%&quot; pattern and is case-insensitive.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("Keyword")]
        [Validation(Required=false)]
        public string Keyword { get; set; }

        /// <summary>
        /// <para>The language of the returned values. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>zh: Chinese.</description></item>
        /// <item><description>en: English.</description></item>
        /// </list>
        /// <para>Default value: en.</para>
        /// 
        /// <b>Example:</b>
        /// <para>en</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The current page number. Pages start from <b>1</b>. Default value: <b>1</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public long? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page in the paging Settings for a paged query. Maximum value: <b>100</b>. Minimum value: <b>1</b>. Default value: <b>20</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public long? PageSize { get; set; }

        /// <summary>
        /// <para>The search mode for keywords. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>LIKE</b>: fuzzy search (default).</description></item>
        /// <item><description><b>EXACT</b>: exact search.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>EXACT</para>
        /// </summary>
        [NameInMap("SearchMode")]
        [Validation(Required=false)]
        public string SearchMode { get; set; }

        /// <summary>
        /// <para>The start time of the query. Format: <b>YYYY-MM-DD</b>.</para>
        /// <para>You can only query records from the last 90 days. That is, StartDate &gt;= Now - 90.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2019-07-04</para>
        /// </summary>
        [NameInMap("StartDate")]
        [Validation(Required=false)]
        public string StartDate { get; set; }

        /// <summary>
        /// <para>The threshold for the number of DNS resolution requests. This parameter is used to query domain names whose number of resolution requests is less than or equal to the specified threshold. The value must be an integer greater than or equal to 0. Examples:</para>
        /// <list type="bullet">
        /// <item><description>If you set this parameter to 100, the system queries domain names that have 100 or fewer resolution requests within the specified time period.</description></item>
        /// <item><description>If you leave this parameter empty, the system queries all domain names that have resolution requests within the specified time period.</description></item>
        /// <item><description>If you set this parameter to 0, the system queries domain names that have no resolution requests within the specified time period. If a domain name is added on the current day and has no requests, you can query it the next day.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>12</para>
        /// </summary>
        [NameInMap("Threshold")]
        [Validation(Required=false)]
        public long? Threshold { get; set; }

    }

}
