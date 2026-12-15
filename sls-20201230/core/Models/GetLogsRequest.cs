// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class GetLogsRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to page forward or backward in a scan or phrase query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("forward")]
        [Validation(Required=false)]
        public bool? Forward { get; set; }

        /// <summary>
        /// <para>The start time of the query. This time refers to the log time specified when the log data is written.</para>
        /// <para>The time range defined by the from and to request parameters follows the left-closed and right-open principle, which means the time range includes the start time but excludes the end time. If the values of from and to are the same, the time range is invalid, and the function directly returns an error.
        /// The time is in the UNIX timestamp format, which indicates the number of seconds that have elapsed since 00:00:00 UTC on January 1, 1970.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1627268185</para>
        /// </summary>
        [NameInMap("from")]
        [Validation(Required=false)]
        public int? From { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable highlighting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("highlight")]
        [Validation(Required=false)]
        public bool? Highlight { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable nanosecond-level ordering.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("isAccurate")]
        [Validation(Required=false)]
        public bool? IsAccurate { get; set; }

        /// <summary>
        /// <para>The maximum number of logs to return. This parameter is valid only when the query parameter is a query statement. Minimum value: 0. Maximum value: 100. Default value: 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("line")]
        [Validation(Required=false)]
        public long? Line { get; set; }

        /// <summary>
        /// <para>The starting line of the query. This parameter is valid only when the query parameter is a query statement. Default value: 0.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("offset")]
        [Validation(Required=false)]
        public long? Offset { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable Dedicated SQL. Default value: false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("powerSql")]
        [Validation(Required=false)]
        public bool? PowerSql { get; set; }

        /// <summary>
        /// <para>The query statement or analytic statement. For more information, see Query overview and Analysis overview.</para>
        /// <para>Add <c>set session parallel_sql=true;</c> to the analytic statement in the query parameter to use Dedicated SQL. Example: <c>* | set session parallel_sql=true; select count(*) as pv</c>.</para>
        /// <para>Note: When the query parameter contains an analytic statement (SQL statement), the line and offset parameters of this operation are invalid. Set them to 0 and use the LIMIT syntax in the SQL statement for pagination. For more information, see Pagination of query and analysis results.</para>
        /// 
        /// <b>Example:</b>
        /// <para>status: 401 | SELECT remote_addr,COUNT(*) as pv GROUP by remote_addr ORDER by pv desc limit 5</para>
        /// </summary>
        [NameInMap("query")]
        [Validation(Required=false)]
        public string Query { get; set; }

        /// <summary>
        /// <para>Specifies whether to return logs in descending order of log UNIX timestamps. The precision is accurate to the minute.</para>
        /// <para>true: Returns logs in descending order of log UNIX timestamps.
        /// false (default): Returns logs in ascending order of log UNIX timestamps.
        /// Note
        /// When the query parameter is a query statement, the reverse parameter is valid and specifies the sorting of the returned logs.
        /// When the query parameter is a query and analytic statement, the reverse parameter is invalid. The sorting is specified by the ORDER BY syntax in the SQL analytic statement. If ORDER BY is set to ASC (default), the sorting is ascending. If ORDER BY is set to DESC, the sorting is descending.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("reverse")]
        [Validation(Required=false)]
        public bool? Reverse { get; set; }

        /// <summary>
        /// <para>The query parameters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>mode=scan</para>
        /// </summary>
        [NameInMap("session")]
        [Validation(Required=false)]
        public string Session { get; set; }

        /// <summary>
        /// <para>The end time of the query. This time refers to the log time specified when the log data is written.</para>
        /// <para>The time range defined by the from and to request parameters follows the left-closed and right-open principle, which means the time range includes the start time but excludes the end time. If the values of from and to are the same, the time range is invalid, and the function directly returns an error.
        /// The time is in the UNIX timestamp format, which indicates the number of seconds that have elapsed since 00:00:00 UTC on January 1, 1970.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1627268185</para>
        /// </summary>
        [NameInMap("to")]
        [Validation(Required=false)]
        public int? To { get; set; }

        /// <summary>
        /// <para>The log topic.</para>
        /// 
        /// <b>Example:</b>
        /// <para>topic</para>
        /// </summary>
        [NameInMap("topic")]
        [Validation(Required=false)]
        public string Topic { get; set; }

    }

}
