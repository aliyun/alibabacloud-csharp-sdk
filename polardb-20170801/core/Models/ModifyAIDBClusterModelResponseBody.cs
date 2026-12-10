// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Polardb20170801.Models
{
    public class ModifyAIDBClusterModelResponseBody : TeaModel {
        /// <summary>
        /// <para>Indicates whether the request is a dry run.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("DryRun")]
        [Validation(Required=false)]
        public bool? DryRun { get; set; }

        /// <summary>
        /// <para>The list of container environment variable names removed in this change.</para>
        /// </summary>
        [NameInMap("EnvironmentVariableRemovals")]
        [Validation(Required=false)]
        public List<string> EnvironmentVariableRemovals { get; set; }

        /// <summary>
        /// <para>The container environment variables added or updated in this change. The key is the variable name.</para>
        /// </summary>
        [NameInMap("EnvironmentVariableUpserts")]
        [Validation(Required=false)]
        public Dictionary<string, string> EnvironmentVariableUpserts { get; set; }

        /// <summary>
        /// <para>The list of fields changed in the head component in this update.</para>
        /// </summary>
        [NameInMap("HeadDiffs")]
        [Validation(Required=false)]
        public List<ModifyAIDBClusterModelResponseBodyHeadDiffs> HeadDiffs { get; set; }
        public class ModifyAIDBClusterModelResponseBodyHeadDiffs : TeaModel {
            /// <summary>
            /// <para>The name of the changed field.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ModelParams</para>
            /// </summary>
            [NameInMap("Field")]
            [Validation(Required=false)]
            public string Field { get; set; }

            /// <summary>
            /// <para>The field value after the change.</para>
            /// 
            /// <b>Example:</b>
            /// <para>32768</para>
            /// </summary>
            [NameInMap("NewValue")]
            [Validation(Required=false)]
            public string NewValue { get; set; }

            /// <summary>
            /// <para>The field value before the change.</para>
            /// 
            /// <b>Example:</b>
            /// <para>16384</para>
            /// </summary>
            [NameInMap("OldValue")]
            [Validation(Required=false)]
            public string OldValue { get; set; }

        }

        /// <summary>
        /// <para>The model type of the instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>custom</para>
        /// </summary>
        [NameInMap("ModelType")]
        [Validation(Required=false)]
        public string ModelType { get; set; }

        /// <summary>
        /// <para>Indicates whether the existing head pod is preserved in this update.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("PreserveHeadPod")]
        [Validation(Required=false)]
        public bool? PreserveHeadPod { get; set; }

        /// <summary>
        /// <para>The preview summary segments. This parameter is returned only when DryRun is set to true. The segments are displayed in the order they are returned.</para>
        /// </summary>
        [NameInMap("PreviewSummary")]
        [Validation(Required=false)]
        public List<string> PreviewSummary { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3AA6E0E4-1234-5678-90AB-1234567890AB</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the client-facing invocation name is modified in this change.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("ServedModelNameChanged")]
        [Validation(Required=false)]
        public bool? ServedModelNameChanged { get; set; }

        /// <summary>
        /// <para>The resolved name of the target model.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Qwen3-32B</para>
        /// </summary>
        [NameInMap("TargetModelName")]
        [Validation(Required=false)]
        public string TargetModelName { get; set; }

        /// <summary>
        /// <para>The resolved target OSS path.</para>
        /// 
        /// <b>Example:</b>
        /// <para>/my-model-bucket/models/qwen3</para>
        /// </summary>
        [NameInMap("TargetOssPath")]
        [Validation(Required=false)]
        public string TargetOssPath { get; set; }

        /// <summary>
        /// <para>The ID of the asynchronous task. This value is empty when DryRun is set to true.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123456</para>
        /// </summary>
        [NameInMap("TaskId")]
        [Validation(Required=false)]
        public int? TaskId { get; set; }

        /// <summary>
        /// <para>The number of change batches.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("TotalBatches")]
        [Validation(Required=false)]
        public long? TotalBatches { get; set; }

        /// <summary>
        /// <para>The number of affected model service instances.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("TotalMsds")]
        [Validation(Required=false)]
        public long? TotalMsds { get; set; }

        /// <summary>
        /// <para>The strategy used for this model update.</para>
        /// 
        /// <b>Example:</b>
        /// <para>gatewayOnly</para>
        /// </summary>
        [NameInMap("UpdateStrategy")]
        [Validation(Required=false)]
        public string UpdateStrategy { get; set; }

        /// <summary>
        /// <para>The change warnings returned by the upstream service. The caller must display these warnings.</para>
        /// </summary>
        [NameInMap("Warnings")]
        [Validation(Required=false)]
        public List<string> Warnings { get; set; }

        /// <summary>
        /// <para>The list of fields changed in the worker component in this update.</para>
        /// </summary>
        [NameInMap("WorkerDiffs")]
        [Validation(Required=false)]
        public List<ModifyAIDBClusterModelResponseBodyWorkerDiffs> WorkerDiffs { get; set; }
        public class ModifyAIDBClusterModelResponseBodyWorkerDiffs : TeaModel {
            /// <summary>
            /// <para>The name of the changed field.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ModelParams</para>
            /// </summary>
            [NameInMap("Field")]
            [Validation(Required=false)]
            public string Field { get; set; }

            /// <summary>
            /// <para>The field value after the change.</para>
            /// 
            /// <b>Example:</b>
            /// <para>32768</para>
            /// </summary>
            [NameInMap("NewValue")]
            [Validation(Required=false)]
            public string NewValue { get; set; }

            /// <summary>
            /// <para>The field value before the change.</para>
            /// 
            /// <b>Example:</b>
            /// <para>16384</para>
            /// </summary>
            [NameInMap("OldValue")]
            [Validation(Required=false)]
            public string OldValue { get; set; }

        }

    }

}
