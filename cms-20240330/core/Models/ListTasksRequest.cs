// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ListTasksRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the blueprint used to filter tasks. Specify the ID of a blueprint in the mission to query the execution tasks of the blueprint.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ca</para>
        /// </summary>
        [NameInMap("blueprintId")]
        [Validation(Required=false)]
        public string BlueprintId { get; set; }

        /// <summary>
        /// <para>The upper limit of the task trigger time, inclusive. Use a UNIX timestamp in milliseconds. You can set the upper limit separately. When specified together with startTime, the value must be greater than or equal to startTime.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1769904000000</para>
        /// </summary>
        [NameInMap("endTime")]
        [Validation(Required=false)]
        public long? EndTime { get; set; }

        /// <summary>
        /// <para>The maximum number of tasks to return per page. Valid values: 1 to 100. Default value: 20.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token. You can leave this parameter empty when you query the first page. To query the next page, pass the nextToken value returned in the previous response as is.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cmF3LW90cy1uZXh0LXRva2Vu</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The lower limit of the task trigger time, inclusive. Use a UNIX timestamp in milliseconds. When you set a positive lower limit, you must also specify an endTime that is greater than or equal to it.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1767225600000</para>
        /// </summary>
        [NameInMap("startTime")]
        [Validation(Required=false)]
        public long? StartTime { get; set; }

        /// <summary>
        /// <para>The single status used to filter tasks. Common values include <c>ready</c> (pending), <c>running</c> (running), <c>completed</c> (completed), <c>failed</c> (failed), <c>cancelled</c> (cancelled), <c>timeout</c> (timed out), and <c>suspended</c> (suspended).</para>
        /// 
        /// <b>Example:</b>
        /// <para>failed</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

    }

}
