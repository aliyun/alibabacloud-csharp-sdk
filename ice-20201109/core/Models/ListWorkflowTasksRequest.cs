// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class ListWorkflowTasksRequest : TeaModel {
        /// <summary>
        /// <para>The end time for the task creation time filter. Only the last 90 days are supported. Specify the time in ISO 8601 format in UTC (ending with Z).</para>
        /// 
        /// <b>Example:</b>
        /// <para>2025-07-15T00:00:00Z</para>
        /// </summary>
        [NameInMap("EndOfCreateTime")]
        [Validation(Required=false)]
        public string EndOfCreateTime { get; set; }

        /// <summary>
        /// <para>The file name or media asset ID. This parameter supports fuzzy match for TaskInput and has a maximum length of 32 characters.</para>
        /// 
        /// <b>Example:</b>
        /// <para><b><b><b>7aa4cc4459ada8ef35f7</b></b></b>
        /// or
        /// <b>TestVideo</b>*.flv</para>
        /// </summary>
        [NameInMap("KeyText")]
        [Validation(Required=false)]
        public string KeyText { get; set; }

        /// <summary>
        /// <para>The maximum number of media workflow task instances to return. Valid values: 1 to 100. Default value: 10.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The token for the next page in a continuous paging query. This parameter is not returned for the first page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>****<b><b><b><b><b>VRpbWUQARgBIpcBCgkA1bUtaAAAAAAKiQEDhAAAADFTMzg2NTY2NjU2MzM3NjU2NjYyMzkzMTYyMzI2MjYzNjY2</b></b></b></b></b></para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The start time for the task creation time filter. Only the last 90 days are supported. Specify the time in ISO 8601 format in UTC (ending with Z).</para>
        /// 
        /// <b>Example:</b>
        /// <para>2025-07-12T00:00:00Z</para>
        /// </summary>
        [NameInMap("StartOfCreateTime")]
        [Validation(Required=false)]
        public string StartOfCreateTime { get; set; }

        /// <summary>
        /// <para>The ID of the workflow template. You can view the template ID in the <a href="https://ims.console.aliyun.com/settings/workflow/list">Intelligent Media Services console</a> by choosing Configuration Management &gt; Workflow Templates.</para>
        /// 
        /// <b>Example:</b>
        /// <para><b><b><b>b4fb044839815d4f2cd8</b></b></b></para>
        /// </summary>
        [NameInMap("WorkflowId")]
        [Validation(Required=false)]
        public string WorkflowId { get; set; }

        /// <summary>
        /// <para>The name of the workflow template.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example-workflow-****</para>
        /// </summary>
        [NameInMap("WorkflowName")]
        [Validation(Required=false)]
        public string WorkflowName { get; set; }

    }

}
