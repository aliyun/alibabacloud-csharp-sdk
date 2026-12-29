// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.IaCService20210806.Models
{
    public class GetStackTriggerResultResponseBody : TeaModel {
        /// <summary>
        /// <para>The unique identifier of the request, which is used for troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>B39B62C5-3A20-5AA3-8A1C-DBCFD50C9142</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The execution results of the specified stack in the current trigger operation.</para>
        /// </summary>
        [NameInMap("stackResult")]
        [Validation(Required=false)]
        public GetStackTriggerResultResponseBodyStackResult StackResult { get; set; }
        public class GetStackTriggerResultResponseBodyStackResult : TeaModel {
            /// <summary>
            /// <para>The list of deployment details for the current stack. This list may be empty if the deployment records have not been generated.</para>
            /// </summary>
            [NameInMap("deployments")]
            [Validation(Required=false)]
            public List<GetStackTriggerResultResponseBodyStackResultDeployments> Deployments { get; set; }
            public class GetStackTriggerResultResponseBodyStackResultDeployments : TeaModel {
                /// <summary>
                /// <para>The name of the deployment.</para>
                /// 
                /// <b>Example:</b>
                /// <para>production</para>
                /// </summary>
                [NameInMap("deploymentName")]
                [Validation(Required=false)]
                public string DeploymentName { get; set; }

                /// <summary>
                /// <para>The execution results or failure cause returned by the job.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Plan: 1 to add, 0 to change, 0 to destroy.</para>
                /// </summary>
                [NameInMap("jobResult")]
                [Validation(Required=false)]
                public string JobResult { get; set; }

                /// <summary>
                /// <para>The job status corresponding to the deployment. For example, <c>Planning</c> indicates that a plan is being generated, <c>Planned</c> indicates that the plan has been generated, and <c>Applied</c> indicates that the changes have been applied.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Planned</para>
                /// </summary>
                [NameInMap("status")]
                [Validation(Required=false)]
                public string Status { get; set; }

                /// <summary>
                /// <para>The URL used to view the execution details of the deployment.</para>
                /// </summary>
                [NameInMap("url")]
                [Validation(Required=false)]
                public string Url { get; set; }

            }

            /// <summary>
            /// <para>The error code returned when the execution of the current stack fails. For example, <c>StackDeployment.NotFound</c> may be returned if no deployment records are found.</para>
            /// 
            /// <b>Example:</b>
            /// <para>StackDeployment.NotFound</para>
            /// </summary>
            [NameInMap("errorCode")]
            [Validation(Required=false)]
            public string ErrorCode { get; set; }

            /// <summary>
            /// <para>The description of the execution results for the current stack. If the execution fails, you can troubleshoot the cause by checking the error code and deployment details.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Stack execution failed</para>
            /// </summary>
            [NameInMap("message")]
            [Validation(Required=false)]
            public string Message { get; set; }

            /// <summary>
            /// <para>The ID of the stack. You must use the stack ID specified during the trigger operation to query the results.</para>
            /// 
            /// <b>Example:</b>
            /// <para>stack-as151av2iacootes2k0****</para>
            /// </summary>
            [NameInMap("stackId")]
            [Validation(Required=false)]
            public string StackId { get; set; }

            /// <summary>
            /// <para>The name of the stack.</para>
            /// 
            /// <b>Example:</b>
            /// <para>demo-stack</para>
            /// </summary>
            [NameInMap("stackName")]
            [Validation(Required=false)]
            public string StackName { get; set; }

            /// <summary>
            /// <para>The execution status of the current stack. For example, <c>Waiting</c> indicates that the execution is pending, <c>Deploying</c> indicates that the execution is in progress, <c>Deployed</c> indicates that the current operation is complete, and <c>Errored</c> indicates that the execution failed. <c>Deployed</c> may also be returned when a plan is complete. Check the deployment details to determine whether the resource changes have been executed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Deployed</para>
            /// </summary>
            [NameInMap("stackStatus")]
            [Validation(Required=false)]
            public string StackStatus { get; set; }

            /// <summary>
            /// <para>The overall status of the trigger event. For example, <c>Running</c> indicates that the event continues to execute, <c>Success</c> indicates success, <c>Errored</c> indicates that the event failed, and <c>Canceled</c> indicates that the event was canceled. This field may not be returned for a historical record.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Success</para>
            /// </summary>
            [NameInMap("triggeredStatus")]
            [Validation(Required=false)]
            public string TriggeredStatus { get; set; }

        }

        /// <summary>
        /// <para>The ID of the trigger operation. This ID is used together with the stack ID to query the execution results.</para>
        /// 
        /// <b>Example:</b>
        /// <para>event-as151av2iadc5f6c2k0****</para>
        /// </summary>
        [NameInMap("triggerId")]
        [Validation(Required=false)]
        public string TriggerId { get; set; }

    }

}
