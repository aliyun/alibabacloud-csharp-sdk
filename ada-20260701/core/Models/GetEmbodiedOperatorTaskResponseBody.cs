// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ada20260701.Models
{
    public class GetEmbodiedOperatorTaskResponseBody : TeaModel {
        /// <summary>
        /// <para>Indicates whether a cancellation request has been accepted. A value of <c>true</c> does not mean that remote execution has stopped.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("CancelRequested")]
        [Validation(Required=false)]
        public bool? CancelRequested { get; set; }

        /// <summary>
        /// <para>The time when the task was accepted. The value is a UNIX timestamp in milliseconds.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1797590000000</para>
        /// </summary>
        [NameInMap("CreatedAt")]
        [Validation(Required=false)]
        public long? CreatedAt { get; set; }

        /// <summary>
        /// <para>The public error code for the task failure cause. <c>null</c> is returned if no task error occurs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>TaskTimeout</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>true</c>
        /// </summary>
        [NameInMap("ErrorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The task error description and recovery suggestions. <c>null</c> is returned if no known description is available, which does not indicate a data quality conclusion.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The task reached the 3,600-second time limit from acceptance (including input preparation and computing). Remote execution has been confirmed to stop</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>true</c>
        /// </summary>
        [NameInMap("ErrorMessage")]
        [Validation(Required=false)]
        public string ErrorMessage { get; set; }

        /// <summary>
        /// <para>The normalized frozen input object. For specific fields, refer to the additional response parameter descriptions.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Type&quot;:&quot;OSS_VIDEO&quot;,&quot;SourceId&quot;:&quot;esrc_0123456789abcdef&quot;,&quot;VideoUri&quot;:&quot;oss://example-bucket/videos/demo.mp4&quot;}</para>
        /// </summary>
        [NameInMap("Input")]
        [Validation(Required=false)]
        public GetEmbodiedOperatorTaskResponseBodyInput Input { get; set; }
        public class GetEmbodiedOperatorTaskResponseBodyInput : TeaModel {
            /// <summary>
            /// <para>Required for <c>DATASET_VERSION</c>. Specify the ID of the published embodied dataset.</para>
            /// 
            /// <b>Example:</b>
            /// <para>eds_0123456789abcdef</para>
            /// </summary>
            [NameInMap("DatasetId")]
            [Validation(Required=false)]
            public string DatasetId { get; set; }

            /// <summary>
            /// <para>Required for <c>OSS_PATH</c>. Specify non-overlapping OSS directory URIs within the same authorized data source. <c>embodied_precheck_mc</c> accepts only a single complete collection directory and automatically identifies its format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;oss://example-bucket/datasets/capture-001/&quot;]</para>
            /// </summary>
            [NameInMap("DatasetUris")]
            [Validation(Required=false)]
            public List<string> DatasetUris { get; set; }

            /// <summary>
            /// <para>Required for <c>OSS_PATH</c> and for <c>OSS_VIDEO</c> that uses the <c>oss://</c> protocol. Do not pass this parameter for <c>OSS_VIDEO</c> that uses native OSS HTTPS signed links or for <c>DATASET_VERSION</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>esrc_0123456789abcdef</para>
            /// </summary>
            [NameInMap("SourceId")]
            [Validation(Required=false)]
            public string SourceId { get; set; }

            /// <summary>
            /// <para>The input type, which corresponds to the input types supported by the operator version. Valid values: <c>OSS_VIDEO</c>, <c>OSS_PATH</c>, and <c>DATASET_VERSION</c>.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>OSS_VIDEO</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

            /// <summary>
            /// <para>Optional for <c>DATASET_VERSION</c>. Specify an explicit immutable version ID. If this parameter is omitted or an empty string is passed, the acceptance phase automatically resolves and freezes the latest published version. GetEmbodiedOperatorTask echoes the actual frozen version ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>edv_0123456789abcdef</para>
            /// </summary>
            [NameInMap("VersionId")]
            [Validation(Required=false)]
            public string VersionId { get; set; }

            /// <summary>
            /// <para>Required for <c>OSS_VIDEO</c>. Supports an authorized <c>oss://</c> MP4 path with SourceId (up to 2,048 characters) or a native OSS HTTPS MP4 signed download link without SourceId (up to 1 GiB per file and up to 16,384 characters). You can use TargetSourceId to write the results to the customer&quot;s own OSS.</para>
            /// 
            /// <b>Example:</b>
            /// <para>oss://example-bucket/videos/demo.mp4</para>
            /// </summary>
            [NameInMap("VideoUri")]
            [Validation(Required=false)]
            public string VideoUri { get; set; }

        }

        /// <summary>
        /// <para>The display name of the task. If Name is not specified during creation, TaskId is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>qc-demo-task</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The unique identifier of the operator used by the task.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>embodied_precheck_mc</para>
        /// </summary>
        [NameInMap("OperatorId")]
        [Validation(Required=false)]
        public string OperatorId { get; set; }

        /// <summary>
        /// <para>Optional. For single-video quality inspection tasks, if <c>OutputUri</c> is explicitly specified, the directory where the report is located is returned (the report file name is <c>&lt;TaskId&gt;.json</c>). If no directory is specified or batch input is used, the actual result directory is returned. This field is omitted for tasks that use platform-managed storage.</para>
        /// 
        /// <b>Example:</b>
        /// <para>oss://example-bucket/operator-outputs/</para>
        /// </summary>
        [NameInMap("OutputUri")]
        [Validation(Required=false)]
        public string OutputUri { get; set; }

        /// <summary>
        /// <para>The normalized business parameters of the task. For specific fields, refer to the additional response parameter descriptions.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;TimeoutSeconds&quot;:3600,&quot;Options&quot;:{&quot;DecisionThresholds&quot;:{&quot;R01&quot;:{&quot;Warning&quot;:0.05,&quot;Fail&quot;:0.1}}}}</para>
        /// </summary>
        [NameInMap("Parameters")]
        [Validation(Required=false)]
        public GetEmbodiedOperatorTaskResponseBodyParameters Parameters { get; set; }
        public class GetEmbodiedOperatorTaskResponseBodyParameters : TeaModel {
            /// <summary>
            /// <para>The dictionary of operator extension parameters, which retains inner key names and original JSON types. Optional for <c>embodied_precheck_mc</c>. You can use <c>DecisionThresholds</c> to adjust the judgment thresholds for <c>R01</c> to <c>R12</c>. For specific fields, refer to the supplementary request parameter descriptions.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;DecisionThresholds&quot;:{&quot;R01&quot;:{&quot;Warning&quot;:0.05,&quot;Fail&quot;:0.1}}}</para>
            /// </summary>
            [NameInMap("Options")]
            [Validation(Required=false)]
            public Dictionary<string, object> Options { get; set; }

            /// <summary>
            /// <para>The maximum allowed runtime duration in seconds for a single task, calculated from the acceptance time (<c>CreatedAt</c>). This includes queuing, input preparation, and remote computing. Valid values: 60 to 259200 (72 hours). The actual maximum upper limit is subject to the region configuration. If omitted, the default value of the current region is used. The default value for <c>embodied_precheck_mc</c> is 259200 seconds. After a timeout, the platform automatically triggers cancellation and sets <c>ErrorCode</c> to <c>TaskTimeout</c>. There may be a short delay in cancellation convergence.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3600</para>
            /// </summary>
            [NameInMap("TimeoutSeconds")]
            [Validation(Required=false)]
            public int? TimeoutSeconds { get; set; }

        }

        /// <summary>
        /// <para>Optional. The verified task progress after post-collection quality inspection. This field is omitted if the list is not frozen, the task is not <c>embodied_precheck_mc</c>, or the progress is unavailable. For specific fields, refer to the additional response parameter descriptions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Total&quot;:1,&quot;Remaining&quot;:0,&quot;Running&quot;:0,&quot;Succeeded&quot;:1,&quot;Failed&quot;:0}</para>
        /// </summary>
        [NameInMap("Progress")]
        [Validation(Required=false)]
        public GetEmbodiedOperatorTaskResponseBodyProgress Progress { get; set; }
        public class GetEmbodiedOperatorTaskResponseBodyProgress : TeaModel {
            /// <summary>
            /// <para>The number of logical details that failed to be processed.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("Failed")]
            [Validation(Required=false)]
            public long? Failed { get; set; }

            /// <summary>
            /// <para>The number of logical details that have not started or remain incomplete after task termination.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("Remaining")]
            [Validation(Required=false)]
            public long? Remaining { get; set; }

            /// <summary>
            /// <para>The number of logical details currently being processed.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("Running")]
            [Validation(Required=false)]
            public long? Running { get; set; }

            /// <summary>
            /// <para>The number of logical details for which valid evaluation results have been generated, including details identified with quality issues.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Succeeded")]
            [Validation(Required=false)]
            public long? Succeeded { get; set; }

            /// <summary>
            /// <para>The total number of frozen logical details, which is equal to the sum of Remaining, Running, Succeeded, and Failed.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Total")]
            [Validation(Required=false)]
            public long? Total { get; set; }

        }

        /// <summary>
        /// <para>The request ID, which is used for Tracing Analysis and troubleshooting.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0A1B2C3D-4E5F-6789-ABCD-EF0123456789</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The operator version fixed at the time of acceptance.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>v1.0.0</para>
        /// </summary>
        [NameInMap("ResolvedVersion")]
        [Validation(Required=false)]
        public string ResolvedVersion { get; set; }

        /// <summary>
        /// <para>The independent error code for the artifact archiving or export failure cause. <c>null</c> is returned if no archiving error occurs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ResultExportFailed</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>true</c>
        /// </summary>
        [NameInMap("ResultErrorCode")]
        [Validation(Required=false)]
        public string ResultErrorCode { get; set; }

        /// <summary>
        /// <para>The readiness status of the artifact, which is independent of the execution status. Valid values: <c>pending</c> (waiting for results), <c>available</c> (readable), <c>unavailable</c> (no available artifacts), and <c>failed</c> (archiving failed).</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>available</para>
        /// </summary>
        [NameInMap("ResultStatus")]
        [Validation(Required=false)]
        public string ResultStatus { get; set; }

        /// <summary>
        /// <para>The execution status of the task. Valid values: <c>accepted</c>, <c>submitting</c>, <c>queued</c>, <c>running</c>, <c>cancelling</c>, <c>succeeded</c>, <c>failed</c>, <c>cancelled</c>, and <c>unknown</c>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>succeeded</para>
        /// </summary>
        [NameInMap("State")]
        [Validation(Required=false)]
        public string State { get; set; }

        /// <summary>
        /// <para>Indicates whether the operation is successful. <c>true</c> is returned for a successful response, and an error response is returned upon failure.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        /// <summary>
        /// <para>The unique identifier of the task. The format is <c>opt_</c> followed by 32 lowercase hexadecimal characters.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>opt_0123456789abcdef0123456789abcdef</para>
        /// </summary>
        [NameInMap("TaskId")]
        [Validation(Required=false)]
        public string TaskId { get; set; }

        /// <summary>
        /// <para>The time when the task status was last updated. The value is a UNIX timestamp in milliseconds.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1797590120000</para>
        /// </summary>
        [NameInMap("UpdatedAt")]
        [Validation(Required=false)]
        public long? UpdatedAt { get; set; }

    }

}
