// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Aidge20260428.Models
{
    public class VideoGenerationResponseBody : TeaModel {
        /// <summary>
        /// <para>The response code. A value of success indicates that the call is successful, and a value of failed indicates that the call fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The struct information of the returned result.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public VideoGenerationResponseBodyData Data { get; set; }
        public class VideoGenerationResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The downstream task ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>778fa8bd21804828a5d147050e30edac</para>
            /// </summary>
            [NameInMap("TaskId")]
            [Validation(Required=false)]
            public string TaskId { get; set; }

            /// <summary>
            /// <para>The metering and usage information. For the camera_motion mode, ProcessedVideoDurationSeconds indicates the total duration of the actually generated video: 5 seconds when a single stream is successfully generated, and 10 seconds when both streams are successfully generated. It is not calculated based on the value of Output.Duration in the request.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;ProcessedVideoDurationSeconds&quot;:10}</para>
            /// </summary>
            [NameInMap("UsageMap")]
            [Validation(Required=false)]
            public Dictionary<string, long?> UsageMap { get; set; }

        }

        /// <summary>
        /// <para>The returned message. An error message is returned when the call fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Success</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID, which is used to identify a unique request call.</para>
        /// 
        /// <b>Example:</b>
        /// <para>70CBEFDF-BB17-1EB3-8A21-569F3124738F</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the call is successful. A value of true indicates success, and a value of false indicates failure.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
