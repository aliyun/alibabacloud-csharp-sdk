// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.STAROps20260428.Models
{
    public class ListTasksRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the blueprint used to exactly filter tasks.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cron-daily-check</para>
        /// </summary>
        [NameInMap("blueprintId")]
        [Validation(Required=false)]
        public string BlueprintId { get; set; }

        /// <summary>
        /// <para>The end time of the query used to filter tasks by trigger time. The value is a UNIX timestamp in milliseconds, inclusive. If specified along with startTime, it must be greater than or equal to startTime.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1780358400000</para>
        /// </summary>
        [NameInMap("endTime")]
        [Validation(Required=false)]
        public long? EndTime { get; set; }

        /// <summary>
        /// <para>The maximum number of records to return per page. Valid values: 1 to 100. Default value: 20.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination cursor token. Pass the nextToken value returned from the previous query to retrieve the next page of results.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJpZCI6MTAwfQ</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The start time of the query used to filter tasks by trigger time. The value is a UNIX timestamp in milliseconds, inclusive. If you specify startTime, you must also specify endTime, and endTime must be greater than or equal to startTime.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1780272000000</para>
        /// </summary>
        [NameInMap("startTime")]
        [Validation(Required=false)]
        public long? StartTime { get; set; }

        /// <summary>
        /// <para>The task status used for filtering. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>ready: Pending.</description></item>
        /// <item><description>running: Running.</description></item>
        /// <item><description>completed: Completed.</description></item>
        /// <item><description>failed: Failed.</description></item>
        /// <item><description>cancelled: Canceled.</description></item>
        /// <item><description>timeout: Timed out.</description></item>
        /// <item><description>suspended: Suspended.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>completed</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

    }

}
