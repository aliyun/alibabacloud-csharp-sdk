// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ada20260701.Models
{
    public class SubmitEmbodiedOperatorTaskRequest : TeaModel {
        /// <summary>
        /// <para>The creator-scoped idempotency token. It must be 1 to 128 characters in length and can contain letters, digits, periods, underscores, colons, and hyphens. Identical requests return the original task, while different requests return 409 EmbodiedOperator.IdempotencyConflict.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>client-token-20261218-001</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The task input object. Pass the corresponding fields based on <c>Input.Type</c>: <c>OSS_VIDEO</c> (an <c>oss://</c> MP4 path with <c>SourceId</c> or a native OSS HTTPS MP4 signed URL without <c>SourceId</c>), <c>OSS_PATH</c> (a single collection directory with <c>SourceId</c>), or <c>DATASET_VERSION</c> (a published dataset, where <c>VersionId</c> can be omitted). For specific fields, refer to the supplementary request parameter descriptions.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Type&quot;:&quot;OSS_VIDEO&quot;,&quot;SourceId&quot;:&quot;esrc_0123456789abcdef&quot;,&quot;VideoUri&quot;:&quot;oss://example-bucket/videos/demo.mp4&quot;}</para>
        /// </summary>
        [NameInMap("Input")]
        [Validation(Required=false)]
        public SubmitEmbodiedOperatorTaskRequestInput Input { get; set; }
        public class SubmitEmbodiedOperatorTaskRequestInput : TeaModel {
            /// <summary>
            /// <para>Required for <c>DATASET_VERSION</c>. The ID of the published embodied dataset.</para>
            /// 
            /// <b>Example:</b>
            /// <para>eds_0123456789abcdef</para>
            /// </summary>
            [NameInMap("DatasetId")]
            [Validation(Required=false)]
            public string DatasetId { get; set; }

            /// <summary>
            /// <para>Required for <c>OSS_PATH</c>. The non-overlapping OSS directory URIs within the same authorized data source. <c>embodied_precheck_mc</c> accepts only a single complete collection directory and automatically identifies its format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;oss://example-bucket/datasets/capture-001/&quot;]</para>
            /// </summary>
            [NameInMap("DatasetUris")]
            [Validation(Required=false)]
            public List<string> DatasetUris { get; set; }

            /// <summary>
            /// <para>Required for <c>OSS_PATH</c> and <c>OSS_VIDEO</c> that uses the <c>oss://</c> protocol. Do not pass this parameter for <c>OSS_VIDEO</c> that uses native OSS HTTPS signed URLs or for <c>DATASET_VERSION</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>esrc_0123456789abcdef</para>
            /// </summary>
            [NameInMap("SourceId")]
            [Validation(Required=false)]
            public string SourceId { get; set; }

            /// <summary>
            /// <para>The input type supported by the operator version. Valid values: <c>OSS_VIDEO</c>, <c>OSS_PATH</c>, and <c>DATASET_VERSION</c>.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>OSS_VIDEO</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

            /// <summary>
            /// <para>Optional for <c>DATASET_VERSION</c>. The explicit immutable version ID. If omitted or an empty string is passed, the acceptance phase automatically resolves and freezes the latest published version. <c>GetEmbodiedOperatorTask</c> echoes the actually frozen version ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>edv_0123456789abcdef</para>
            /// </summary>
            [NameInMap("VersionId")]
            [Validation(Required=false)]
            public string VersionId { get; set; }

            /// <summary>
            /// <para>Required for <c>OSS_VIDEO</c>. Supports an authorized <c>oss://</c> MP4 path with <c>SourceId</c> (up to 2,048 characters) or a native OSS HTTPS MP4 signed download URL without <c>SourceId</c> (up to 1 GiB per file, up to 16,384 characters. Can be used with <c>TargetSourceId</c> to write results to the customer&quot;s own OSS).</para>
            /// 
            /// <b>Example:</b>
            /// <para>oss://example-bucket/videos/demo.mp4</para>
            /// </summary>
            [NameInMap("VideoUri")]
            [Validation(Required=false)]
            public string VideoUri { get; set; }

        }

        /// <summary>
        /// <para>Optional. The name must be 1 to 128 characters in length, cannot be empty after leading and trailing spaces are removed, and cannot contain control characters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>qc-demo-task</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The unique identifier of the operator. It must be 1 to 128 characters in length and can contain letters, digits, underscores, and hyphens. Currently, only <c>embodied_precheck_mc</c> is available.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>embodied_precheck_mc</para>
        /// </summary>
        [NameInMap("OperatorId")]
        [Validation(Required=false)]
        public string OperatorId { get; set; }

        /// <summary>
        /// <para>Optional. The explicit semantic version (for example, <c>v1.0.0</c> for <c>embodied_precheck_mc</c>). If omitted, the current default version is automatically fixed during the acceptance phase. For idempotent retries, this parameter must be omitted or match the initially fixed version.</para>
        /// 
        /// <b>Example:</b>
        /// <para>v1.0.0</para>
        /// </summary>
        [NameInMap("OperatorVersion")]
        [Validation(Required=false)]
        public string OperatorVersion { get; set; }

        /// <summary>
        /// <para>The optional OSS result output directory. It must be within the scope of a customer-authorized writable data source. For a single-video quality check task (<c>OSS_VIDEO</c>), if explicitly specified, the report is written to this directory with the file name <c>&lt;TaskId&gt;.json</c>. If not specified or for batch input, refer to the actual result directory returned by <c>GetEmbodiedOperatorTask</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>oss://example-bucket/operator-outputs/</para>
        /// </summary>
        [NameInMap("OutputUri")]
        [Validation(Required=false)]
        public string OutputUri { get; set; }

        /// <summary>
        /// <para>Optional. The unified task parameter object, which includes the timeout period <c>TimeoutSeconds</c> and the extended operator dictionary <c>Options</c>. If omitted, default values are used. For specific fields, refer to the supplementary request parameter descriptions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;TimeoutSeconds&quot;:3600,&quot;Options&quot;:{&quot;DecisionThresholds&quot;:{&quot;R01&quot;:{&quot;Warning&quot;:0.05,&quot;Fail&quot;:0.1}}}}</para>
        /// </summary>
        [NameInMap("Parameters")]
        [Validation(Required=false)]
        public SubmitEmbodiedOperatorTaskRequestParameters Parameters { get; set; }
        public class SubmitEmbodiedOperatorTaskRequestParameters : TeaModel {
            /// <summary>
            /// <para>The dictionary of extended operator parameters, which retains inner key names and original JSON types. Optional for <c>embodied_precheck_mc</c>. Supports adjusting the decision thresholds for <c>R01</c> to <c>R12</c> through <c>DecisionThresholds</c>. For specific fields, refer to the supplementary request parameter descriptions.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;DecisionThresholds&quot;:{&quot;R01&quot;:{&quot;Warning&quot;:0.05,&quot;Fail&quot;:0.1}}}</para>
            /// </summary>
            [NameInMap("Options")]
            [Validation(Required=false)]
            public Dictionary<string, object> Options { get; set; }

            /// <summary>
            /// <para>The maximum allowed runtime in seconds for a single task, calculated from the acceptance time (<c>CreatedAt</c>). This includes queuing, input preparation, and remote computing. Valid values: 60 to 259200 (72 hours). The actual maximum limit is subject to the region configuration. If omitted, the default value of the current region is used (259200 seconds for <c>embodied_precheck_mc</c>). Upon timeout, the platform automatically triggers a cancellation and sets <c>ErrorCode</c> to <c>TaskTimeout</c>. A short delay may occur during cancellation convergence.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3600</para>
            /// </summary>
            [NameInMap("TimeoutSeconds")]
            [Validation(Required=false)]
            public int? TimeoutSeconds { get; set; }

        }

        /// <summary>
        /// <para>The optional target write data source ID. It is used to write task results to a specified customer-owned OSS data source for read-only public datasets or native OSS HTTPS <c>VideoUri</c> without <c>SourceId</c>. If this parameter is not passed, the customer <c>OutputUri</c> cannot be specified; otherwise, <c>403 Forbidden</c> is returned. After this parameter is specified, the platform temporarily stores the input video in the target customer OSS.</para>
        /// 
        /// <b>Example:</b>
        /// <para>esrc_0123456789abcdef</para>
        /// </summary>
        [NameInMap("TargetSourceId")]
        [Validation(Required=false)]
        public string TargetSourceId { get; set; }

    }

}
