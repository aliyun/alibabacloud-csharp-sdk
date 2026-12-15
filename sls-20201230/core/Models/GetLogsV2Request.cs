// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class GetLogsV2Request : TeaModel {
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
        /// <para>The start time of the query. This time refers to the log time specified when log data is written.</para>
        /// <para>The time range specified by the from and to request parameters follows the left-closed and right-open principle. This means the time range includes the start time but excludes the end time. If the values of from and to are the same, the time range is invalid and the function directly returns an error.
        /// The time is a UNIX timestamp representing the number of seconds that have elapsed since 00:00:00 UTC on January 1, 1970.</para>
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
        /// <para>The maximum number of logs to return. This parameter is valid only when the query parameter is set to a query statement rather than an analytic statement. Valid values: 0 to 100. Default value: 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("line")]
        [Validation(Required=false)]
        public long? Line { get; set; }

        /// <summary>
        /// <para>The start line of the query. This parameter is valid only when the query parameter is set to a query statement rather than an analytic statement. The value starts from 0. Default value: 0.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("offset")]
        [Validation(Required=false)]
        public long? Offset { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable Dedicated SQL. By default, Dedicated SQL is disabled.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("powerSql")]
        [Validation(Required=false)]
        public bool? PowerSql { get; set; }

        /// <summary>
        /// <para>The query statement or analytic statement. For more information, see <a href="https://help.aliyun.com/document_detail/43772.html">Query overview</a> and <a href="https://help.aliyun.com/document_detail/53608.html">Analysis overview</a>.</para>
        /// <para>To use Dedicated SQL, add set session parallel_sql=true; to the analytic statement in the query parameter. Example: * | set session parallel_sql=true; select count(*) as pv.</para>
        /// <para>Note: If the query parameter contains an analytic statement (SQL statement), the line and offset parameters of this API operation are invalid. We recommend that you set them to 0 and use the LIMIT syntax in the SQL statement to paginate results. For more information, see Paginate query and analysis results.</para>
        /// 
        /// <b>Example:</b>
        /// <para>status: 401 | SELECT remote_addr,COUNT(*) as pv GROUP by remote_addr ORDER by pv desc limit 5</para>
        /// </summary>
        [NameInMap("query")]
        [Validation(Required=false)]
        public string Query { get; set; }

        /// <summary>
        /// <para>Specifies whether to return logs in descending order of log timestamps, accurate to the minute. This parameter is valid only when the query parameter is set to a query statement rather than an analytic statement.</para>
        /// <list type="bullet">
        /// <item><description>true: Returns logs in descending order of log timestamps.</description></item>
        /// <item><description>false: Returns logs in ascending order of log timestamps. This is the default value.</description></item>
        /// </list>
        /// <para>To sort logs in an analytic statement, use the ORDER BY syntax. If ORDER BY is set to ASC, logs are sorted in ascending order. This is the default value. If ORDER BY is set to DESC, logs are sorted in descending order.</para>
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
        /// <para>The end time of the query. This time refers to the log time specified when log data is written.</para>
        /// <para>The time range specified by the from and to request parameters follows the left-closed and right-open principle. This means the time range includes the start time but excludes the end time. If the values of from and to are the same, the time range is invalid and the function directly returns an error.
        /// The time is a UNIX timestamp representing the number of seconds that have elapsed since 00:00:00 UTC on January 1, 1970.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1627268185</para>
        /// </summary>
        [NameInMap("to")]
        [Validation(Required=false)]
        public int? To { get; set; }

        /// <summary>
        /// <para>The log topic. Default value: empty.</para>
        /// 
        /// <b>Example:</b>
        /// <para>&quot;&quot;</para>
        /// </summary>
        [NameInMap("topic")]
        [Validation(Required=false)]
        public string Topic { get; set; }

    }

}
