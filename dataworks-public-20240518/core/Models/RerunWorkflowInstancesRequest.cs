// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class RerunWorkflowInstancesRequest : TeaModel {
        /// <summary>
        /// <para>The business date of the manual workflow instances to be filtered. The value is a UNIX timestamp in milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1710239005403</para>
        /// </summary>
        [NameInMap("Bizdate")]
        [Validation(Required=false)]
        public long? Bizdate { get; set; }

        /// <summary>
        /// <para>The end time of the creation time range used to filter manual workflow instances. This parameter must be used together with StartTriggerTime. The value is a UNIX timestamp in milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1710239005403</para>
        /// </summary>
        [NameInMap("EndTriggerTime")]
        [Validation(Required=false)]
        public long? EndTriggerTime { get; set; }

        /// <summary>
        /// <para>The project environment. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Prod: production.</description></item>
        /// <item><description>Dev: development.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Prod</para>
        /// </summary>
        [NameInMap("EnvType")]
        [Validation(Required=false)]
        public string EnvType { get; set; }

        /// <summary>
        /// <para>The filter conditions for the internal instances of the manual workflow instance.</para>
        /// </summary>
        [NameInMap("Filter")]
        [Validation(Required=false)]
        public RerunWorkflowInstancesRequestFilter Filter { get; set; }
        public class RerunWorkflowInstancesRequestFilter : TeaModel {
            /// <summary>
            /// <para>Specifies whether to rerun the matched instances and all their downstream instances.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("RerunDownstreamEnabled")]
            [Validation(Required=false)]
            public bool? RerunDownstreamEnabled { get; set; }

            /// <summary>
            /// <para>The IDs of the internal tasks in the manual workflow to match.</para>
            /// </summary>
            [NameInMap("TaskIds")]
            [Validation(Required=false)]
            public List<long?> TaskIds { get; set; }

            /// <summary>
            /// <para>The running statuses of the internal instances of the manual workflow instance to match.</para>
            /// </summary>
            [NameInMap("TaskInstanceStatuses")]
            [Validation(Required=false)]
            public List<string> TaskInstanceStatuses { get; set; }

            /// <summary>
            /// <para>The name of the internal task in the manual workflow to match.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test</para>
            /// </summary>
            [NameInMap("TaskName")]
            [Validation(Required=false)]
            public string TaskName { get; set; }

            /// <summary>
            /// <para>The types of the internal tasks in the manual workflow to match.</para>
            /// </summary>
            [NameInMap("TaskTypes")]
            [Validation(Required=false)]
            public List<string> TaskTypes { get; set; }

        }

        /// <summary>
        /// <para>The list of manual workflow instance IDs to match.</para>
        /// </summary>
        [NameInMap("Ids")]
        [Validation(Required=false)]
        public List<long?> Ids { get; set; }

        /// <summary>
        /// <para>The name of the manual workflow for fuzzy matching.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The ID of the DataWorks workspace.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123</para>
        /// </summary>
        [NameInMap("ProjectId")]
        [Validation(Required=false)]
        public long? ProjectId { get; set; }

        /// <summary>
        /// <para>The start time of the creation time range used to filter manual workflow instances. This parameter must be used together with EndTriggerTime. The value is a UNIX timestamp in milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1710239005403</para>
        /// </summary>
        [NameInMap("StartTriggerTime")]
        [Validation(Required=false)]
        public long? StartTriggerTime { get; set; }

        /// <summary>
        /// <para>The running status of the manual workflow instances to match.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Failure</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The type of the workflow instance. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>ManualWorkflow: manual workflow.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ManualWorkflow</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

        /// <summary>
        /// <para>The ID of the workflow.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123</para>
        /// </summary>
        [NameInMap("WorkflowId")]
        [Validation(Required=false)]
        public long? WorkflowId { get; set; }

    }

}
