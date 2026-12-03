// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.IaCService20210806.Models
{
    public class ListJobsRequest : TeaModel {
        /// <summary>
        /// <para>The job type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Default</para>
        /// </summary>
        [NameInMap("jobType")]
        [Validation(Required=false)]
        public string JobType { get; set; }

        /// <summary>
        /// <para>The page number. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("pageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of results returned per page. Default value: 20. Minimum value: 1. Maximum value: 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("pageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The job status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Pending: The initial state after the job is created.</description></item>
        /// <item><description>PlanQueued: The job is queued and waiting because no workflow is available after creation.</description></item>
        /// <item><description>Planning: The resource job is in the Plan execution phase.</description></item>
        /// <item><description>ConfigProactiveInProgress: The compliance pre-check is in progress. This requires the compliance pre-check feature to be enabled for the account.</description></item>
        /// <item><description>ConfigProactiveSuccess: The compliance pre-check is successful. This requires the compliance pre-check feature to be enabled for the account.</description></item>
        /// <item><description>Planned: The resource job has completed the Plan execution.</description></item>
        /// <item><description>PlannedAndFinished: No differences are found after the Plan execution is completed. This is a final state.</description></item>
        /// <item><description>Confirmed: The resource job is waiting for confirmation after the Plan execution is completed.</description></item>
        /// <item><description>ApplyQueued: The job is queued and waiting because no workflow is available during execution.</description></item>
        /// <item><description>Applying: The resource job is in the Apply execution phase.</description></item>
        /// <item><description>Applied: The resource job has completed the Apply execution. This is a final state.</description></item>
        /// <item><description>Errored: An error occurred during job execution. This is a final state.</description></item>
        /// <item><description>Canceled: The job execution is canceled. This is a final state.</description></item>
        /// <item><description>Discarded: The plan of the resource job is discarded. This is a final state.</description></item>
        /// <item><description>ConfigProactiveFailure: The compliance pre-check fails. This requires the compliance pre-check feature to be enabled for the account.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Errored</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The task type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Task: Regular task. This is the default value.</description></item>
        /// <item><description>SceneTestingTask: Scenario-based testing task.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>SceneTestingTask</para>
        /// </summary>
        [NameInMap("taskType")]
        [Validation(Required=false)]
        public string TaskType { get; set; }

    }

}
