// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Imm20200930.Models
{
    public class ListTriggersRequest : TeaModel {
        /// <summary>
        /// <para>The maximum number of files to return. Valid values: 0 to 100.</para>
        /// <para>If this parameter is not specified or is set to 0, the default value is 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token.</para>
        /// <para>If the total number of files exceeds the value of MaxResults, this token is used for pagination. The list of file information is returned in lexicographical order starting from NextToken.</para>
        /// <para>Leave this parameter empty when you call this operation for the first time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MTIzNDU2Nzg6aW1tdGVzdDpleGFtcGxlYnVja2V0OmRhdGFzZXQwMDE6b3NzOi8vZXhhbXBsZWJ1Y2tldC9zYW1wbGVvYmplY3QxLmpwZw==</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The sort order. Default value: DESC. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>ASC: Ascending order.</description></item>
        /// <item><description>DESC: Descending order.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>ASC</para>
        /// </summary>
        [NameInMap("Order")]
        [Validation(Required=false)]
        public string Order { get; set; }

        /// <summary>
        /// <para>The name of the project. For information about how to obtain the project name, see <a href="https://help.aliyun.com/document_detail/478153.html">Create a project</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test-project</para>
        /// </summary>
        [NameInMap("ProjectName")]
        [Validation(Required=false)]
        public string ProjectName { get; set; }

        /// <summary>
        /// <para>The sort field. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>CreateTime: Sorts by task creation time.</para>
        /// </description></item>
        /// <item><description><para>UpdateTime: Sorts by task update time.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>2020-11-11T06:51:17.5Z</para>
        /// </summary>
        [NameInMap("Sort")]
        [Validation(Required=false)]
        public string Sort { get; set; }

        /// <summary>
        /// <para>The task status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Ready: The task is ready. Newly created tasks are in the Ready state.</description></item>
        /// <item><description>Running: The task is running. This is the normal state of a running task.</description></item>
        /// <item><description>Failed: The task failed. An error occurred during task execution and the task cannot be automatically recovered.</description></item>
        /// <item><description>Suspended: The task is suspended.</description></item>
        /// <item><description>Succeeded: The task is completed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Succeeded</para>
        /// </summary>
        [NameInMap("State")]
        [Validation(Required=false)]
        public string State { get; set; }

        /// <summary>
        /// <para>The custom task tags. If you specified the Tags parameter when creating a task, you can use this parameter to search for the task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test=val1</para>
        /// </summary>
        [NameInMap("TagSelector")]
        [Validation(Required=false)]
        public string TagSelector { get; set; }

    }

}
