// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Aidge20260428.Models
{
    public class GeneralImageGenerationResponseBody : TeaModel {
        /// <summary>
        /// <para>The status code, such as success.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The submission result of the asynchronous task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>&quot;Data&quot;: {
        ///     &quot;Status&quot;: &quot;COMPLETED&quot;,
        ///     &quot;UsageMap&quot;: {
        ///       &quot;OutputProcessedImageCount&quot;: 1,
        ///       &quot;InputProcessedImageCount&quot;: 1,
        ///       &quot;Mode&quot;: &quot;lite&quot;,
        ///       &quot;Resolution&quot;: &quot;1K&quot;
        ///     },</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GeneralImageGenerationResponseBodyData Data { get; set; }
        public class GeneralImageGenerationResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The ID of the asynchronous task, which is used to query the task result by calling QueryAsyncTaskResult.</para>
            /// 
            /// <b>Example:</b>
            /// <para>task_778fa8bd21804828a5d147050e30edac</para>
            /// </summary>
            [NameInMap("TaskId")]
            [Validation(Required=false)]
            public string TaskId { get; set; }

        }

        /// <summary>
        /// <para>The error message. This parameter is not returned for normal calls.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID, which is used to identify a unique request call.</para>
        /// 
        /// <b>Example:</b>
        /// <para>E1AD60F1-BAC7-546B-9533-E7AD02B16E3F</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the call was successful. A value of true indicates success, and a value of false indicates failure.</para>
        /// 
        /// <b>Example:</b>
        /// <para>True</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
