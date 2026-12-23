// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Imm20200930.Models
{
    public class ListTasksShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The time range for the task end time. You can use this parameter to filter tasks that ended within a specific time period.</para>
        /// </summary>
        [NameInMap("EndTimeRange")]
        [Validation(Required=false)]
        public string EndTimeRangeShrink { get; set; }

        /// <summary>
        /// <para>The maximum number of tasks to return. Valid values: 1 to 100. Default value: 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public long? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token.</para>
        /// <para>If the total number of files exceeds the specified MaxResults value, this token is used for pagination. The list of file information is returned in lexicographical order starting from the NextToken.</para>
        /// <remarks>
        /// <para>Leave this parameter empty when you call this operation for the first time in a query.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>MTIzNDU2Nzg6aW1tdGVzdDpleGFtcGxlYnVja2V0OmRhdGFzZXQwMDE6b3NzOi8vZXhhbXBsZWJ1Y2tldC9zYW1wbGVvYmplY3QxLmpwZw==</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The sort order. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>asc (default): ascending order</para>
        /// </description></item>
        /// <item><description><para>desc: descending order</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>asc</para>
        /// </summary>
        [NameInMap("Order")]
        [Validation(Required=false)]
        public string Order { get; set; }

        /// <summary>
        /// <para>The name of the project. For more information about how to obtain the project name, see <a href="https://help.aliyun.com/document_detail/478153.html">Create a project</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test-project</para>
        /// </summary>
        [NameInMap("ProjectName")]
        [Validation(Required=false)]
        public string ProjectName { get; set; }

        /// <summary>
        /// <para>Specifies whether to return the initial request parameters used to create the task. Default value: false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>True</para>
        /// </summary>
        [NameInMap("RequestDefinition")]
        [Validation(Required=false)]
        public bool? RequestDefinition { get; set; }

        /// <summary>
        /// <para>The sorting rules for the returned node information list. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>TaskId (default): the node ID.</para>
        /// </description></item>
        /// <item><description><para>StartTime: the node start time.</para>
        /// </description></item>
        /// <item><description><para>EndTime: the node end time.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>TaskId</para>
        /// </summary>
        [NameInMap("Sort")]
        [Validation(Required=false)]
        public string Sort { get; set; }

        /// <summary>
        /// <para>The time range for the task start time. You can use this parameter to filter tasks that started within a specific time period.</para>
        /// </summary>
        [NameInMap("StartTimeRange")]
        [Validation(Required=false)]
        public string StartTimeRangeShrink { get; set; }

        /// <summary>
        /// <para>The running status of the task. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>Running: The task is running.</para>
        /// </description></item>
        /// <item><description><para>Succeeded: The task execution succeeded.</para>
        /// </description></item>
        /// <item><description><para>Failed: The task execution failed.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Succeeded</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The custom task tag. If you specified the Tag parameter when creating a task, you can use this parameter to search for the task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test=val1</para>
        /// </summary>
        [NameInMap("TagSelector")]
        [Validation(Required=false)]
        public string TagSelector { get; set; }

        /// <summary>
        /// <para>The list of task types to query.</para>
        /// </summary>
        [NameInMap("TaskTypes")]
        [Validation(Required=false)]
        public string TaskTypesShrink { get; set; }

    }

}
