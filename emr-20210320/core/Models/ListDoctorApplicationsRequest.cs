// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Emr20210320.Models
{
    public class ListDoctorApplicationsRequest : TeaModel {
        /// <summary>
        /// <para>The IDs of the tasks submitted to YARN. This parameter is used to filter the task list.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;application_1643475036865_******&quot;]</para>
        /// </summary>
        [NameInMap("AppIds")]
        [Validation(Required=false)]
        public List<string> AppIds { get; set; }

        /// <summary>
        /// <para>The cluster ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>c-b933c5aac8fe****</para>
        /// </summary>
        [NameInMap("ClusterId")]
        [Validation(Required=false)]
        public string ClusterId { get; set; }

        /// <summary>
        /// <para>The date and time in ISO 8601 format. Example: 2023-01-01 represents January 1, 2023.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2023-01-01</para>
        /// </summary>
        [NameInMap("DateTime")]
        [Validation(Required=false)]
        public string DateTime { get; set; }

        /// <summary>
        /// <para>The maximum number of records to return per request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The token that marks the starting position for reading.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DD6B1B2A-5837-5237-ABE4-FF0C89568980</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The sort field. Valid values:</para>
        /// <ol>
        /// <item><description>startTime: the task start time</description></item>
        /// <item><description>endTime: the task end time</description></item>
        /// <item><description>vcoreUtilization: the task CPU utilization</description></item>
        /// <item><description>memUtilization: the task memory utilization</description></item>
        /// <item><description>vcoreSeconds: the task CPU usage</description></item>
        /// <item><description>memSeconds: the task memory usage</description></item>
        /// <item><description>score: the task score</description></item>
        /// </ol>
        /// 
        /// <b>Example:</b>
        /// <para>score</para>
        /// </summary>
        [NameInMap("OrderBy")]
        [Validation(Required=false)]
        public string OrderBy { get; set; }

        /// <summary>
        /// <para>The sort direction. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>ASC: ascending order</para>
        /// </description></item>
        /// <item><description><para>DESC: descending order</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>ASC</para>
        /// </summary>
        [NameInMap("OrderType")]
        [Validation(Required=false)]
        public string OrderType { get; set; }

        /// <summary>
        /// <para>The list of YARN queues to which the tasks were submitted. This parameter is used to filter the task list.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;DW&quot;]</para>
        /// </summary>
        [NameInMap("Queues")]
        [Validation(Required=false)]
        public List<string> Queues { get; set; }

        /// <summary>
        /// <para>The region ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The list of engines used for the tasks submitted to YARN. This parameter is used to filter the task list.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;SPARK&quot;]</para>
        /// </summary>
        [NameInMap("Types")]
        [Validation(Required=false)]
        public List<string> Types { get; set; }

        /// <summary>
        /// <para>The list of users who submitted the tasks. This parameter is used to filter the task list.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;DW&quot;]</para>
        /// </summary>
        [NameInMap("Users")]
        [Validation(Required=false)]
        public List<string> Users { get; set; }

    }

}
