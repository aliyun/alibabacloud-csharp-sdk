// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ListOperationProcessRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the check item filtered in real-time mode. This parameter takes effect only when Realtime is set to true.</para>
        /// 
        /// <b>Example:</b>
        /// <para>133</para>
        /// </summary>
        [NameInMap("CheckId")]
        [Validation(Required=false)]
        public long? CheckId { get; set; }

        /// <summary>
        /// <para>The page number of the current page returned for a paged query during paging.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CurrentPage")]
        [Validation(Required=false)]
        public int? CurrentPage { get; set; }

        /// <summary>
        /// <para>The end time of the query based on the task completion time. Unit: milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1635575219000</para>
        /// </summary>
        [NameInMap("EndTime")]
        [Validation(Required=false)]
        public long? EndTime { get; set; }

        /// <summary>
        /// <para>The Asset instance ID filtered in real-time mode. This parameter takes effect only when Realtime is set to true.</para>
        /// 
        /// <b>Example:</b>
        /// <para>i-example001</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The page size.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>Specifies whether to query real-time check tasks. A value of true indicates that real-time tasks are queried. A value of false or an empty value indicates that the original task query is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Realtime")]
        [Validation(Required=false)]
        public bool? Realtime { get; set; }

        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The identifier of the cloud service that triggers the filter in real-time mode. This parameter takes effect only when Realtime is set to true.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Ecs</para>
        /// </summary>
        [NameInMap("ServiceName")]
        [Validation(Required=false)]
        public string ServiceName { get; set; }

        /// <summary>
        /// <para>The start time of the query based on the task creation time. Unit: milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1680919232000</para>
        /// </summary>
        [NameInMap("StartTime")]
        [Validation(Required=false)]
        public long? StartTime { get; set; }

        /// <summary>
        /// <para>The list of task status codes.</para>
        /// </summary>
        [NameInMap("StatusCodes")]
        [Validation(Required=false)]
        public List<int?> StatusCodes { get; set; }

        /// <summary>
        /// <para>The list of task IDs.</para>
        /// </summary>
        [NameInMap("TaskIds")]
        [Validation(Required=false)]
        public List<string> TaskIds { get; set; }

        /// <summary>
        /// <para>The list of task sources.</para>
        /// </summary>
        [NameInMap("TaskSources")]
        [Validation(Required=false)]
        public List<string> TaskSources { get; set; }

        /// <summary>
        /// <para>The task types. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>CHECK_ALL: Full check.</description></item>
        /// <item><description>CHECK_POLICY: Checks executed based on the check items in the configured policy.</description></item>
        /// <item><description>CHECK_SCHEDULE: Scheduled checks.</description></item>
        /// <item><description>CHECK_ITEM: Checks based on specified check items.</description></item>
        /// <item><description>CHECK_INSTANCE: Checks based on specified check items and instances.</description></item>
        /// </list>
        /// </summary>
        [NameInMap("TaskTypes")]
        [Validation(Required=false)]
        public List<string> TaskTypes { get; set; }

    }

}
