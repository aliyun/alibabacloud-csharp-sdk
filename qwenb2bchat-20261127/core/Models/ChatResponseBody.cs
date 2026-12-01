// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.QwenB2BChat20261127.Models
{
    public class ChatResponseBody : TeaModel {
        /// <summary>
        /// <para>After HTTP audio output is enabled, the complete JSON can return audio frames in <c>audioFrames</c>. When <c>type</c> is <c>audio</c>, <c>data</c> is Base64 audio data, and <c>last</c> is a Boolean identifier for the final frame. When <c>type</c> is <c>error</c>, it may contain <c>code</c>, <c>requestId</c>, and <c>message</c>. It can be empty or omitted when no audio is present.</para>
        /// </summary>
        [NameInMap("audioFrames")]
        [Validation(Required=false)]
        public List<ChatResponseBodyAudioFrames> AudioFrames { get; set; }
        public class ChatResponseBodyAudioFrames : TeaModel {
            /// <summary>
            /// <para>The error code that may be provided when audio processing fails.</para>
            /// 
            /// <b>Example:</b>
            /// <para>DOWNSTREAM_ERROR</para>
            /// </summary>
            [NameInMap("code")]
            [Validation(Required=false)]
            public string Code { get; set; }

            /// <summary>
            /// <para>The Base64 data of the audio frame. The value for the final frame can be an empty string.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SUQz</para>
            /// </summary>
            [NameInMap("data")]
            [Validation(Required=false)]
            public string Data { get; set; }

            /// <summary>
            /// <para>Specifies whether this is the last frame of the current audio stream.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("last")]
            [Validation(Required=false)]
            public bool? Last { get; set; }

            /// <summary>
            /// <para>The error description returned based on the actual error when audio processing fails.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Speech synthesis is temporarily unavailable</para>
            /// </summary>
            [NameInMap("message")]
            [Validation(Required=false)]
            public string Message { get; set; }

            /// <summary>
            /// <para>The ID used to associate the audio error with the current business request.</para>
            /// 
            /// <b>Example:</b>
            /// <para>req-example-001</para>
            /// </summary>
            [NameInMap("requestId")]
            [Validation(Required=false)]
            public string RequestId { get; set; }

            /// <summary>
            /// <para>The frame type. <c>audio</c> indicates audio, and <c>error</c> indicates processing failure.</para>
            /// 
            /// <b>Example:</b>
            /// <para>audio</para>
            /// </summary>
            [NameInMap("type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The information used to associate the response frame with the original business request and session.</para>
        /// </summary>
        [NameInMap("communication")]
        [Validation(Required=false)]
        public ChatResponseBodyCommunication Communication { get; set; }
        public class ChatResponseBodyCommunication : TeaModel {
            /// <summary>
            /// <para>The business request ID to which the current response belongs. When returned, it is consistent with <c>communication.requestId</c> in the request.</para>
            /// 
            /// <b>Example:</b>
            /// <para>req-example-001</para>
            /// </summary>
            [NameInMap("requestId")]
            [Validation(Required=false)]
            public string RequestId { get; set; }

            /// <summary>
            /// <para>The optional integer that serves as the business response frame identifier. It can be 0 for gateway multi-frame aggregation. It does not represent a sequence number that can sort all network frames, nor is it a session or request ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("responseId")]
            [Validation(Required=false)]
            public long? ResponseId { get; set; }

            /// <summary>
            /// <para>The customer session ID to which the current response belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>session-example-001</para>
            /// </summary>
            [NameInMap("sessionId")]
            [Validation(Required=false)]
            public string SessionId { get; set; }

        }

        /// <summary>
        /// <para>The optional business object. Fields appear based on the actual response. For single-frame HTTP audio responses, the <c>data</c> field may directly be a Base64 string. For the complete polymorphic audio structure, refer to the API description. Clients must not assume that all fixed fields are present.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public ChatResponseBodyData Data { get; set; }
        public class ChatResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The optional business debugging information, which can be omitted or null. It may contain <c>intentLabel</c> in supported joint debugging scenarios. Read the specific structure and return timing based on the actual response.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;intentLabel&quot;:&quot;image_search&quot;}</para>
            /// </summary>
            [NameInMap("debug")]
            [Validation(Required=false)]
            public object Debug { get; set; }

            /// <summary>
            /// <para>The optional extended information attached to the business response. <c>inputResources</c> is an array of processing results for the input resources in the current round. Elements may contain <c>contentIndex</c>, <c>type</c>, <c>resourceId</c>, <c>url</c>, and <c>fileName</c>. <c>contentIndex</c> is the zero-based index of the original message <c>content</c> array, and text blocks are also counted.</para>
            /// </summary>
            [NameInMap("extraInfo")]
            [Validation(Required=false)]
            public ChatResponseBodyDataExtraInfo ExtraInfo { get; set; }
            public class ChatResponseBodyDataExtraInfo : TeaModel {
                /// <summary>
                /// <para>Returned only when the response provides the processing results of the input resources in the current round.</para>
                /// </summary>
                [NameInMap("inputResources")]
                [Validation(Required=false)]
                public List<ChatResponseBodyDataExtraInfoInputResources> InputResources { get; set; }
                public class ChatResponseBodyDataExtraInfoInputResources : TeaModel {
                    /// <summary>
                    /// <para>The zero-based index, counted according to the original <c>content</c> array, including text blocks.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("contentIndex")]
                    [Validation(Required=false)]
                    public int? ContentIndex { get; set; }

                    /// <summary>
                    /// <para>Returned when a file name is available.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>cat.png</para>
                    /// </summary>
                    [NameInMap("fileName")]
                    [Validation(Required=false)]
                    public string FileName { get; set; }

                    /// <summary>
                    /// <para>The identifier of the input resource in the current round, used to associate the corresponding resource.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>ws_example_001</para>
                    /// </summary>
                    [NameInMap("resourceId")]
                    [Validation(Required=false)]
                    public string ResourceId { get; set; }

                    /// <summary>
                    /// <para>The resource type corresponding to the original content block.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>image</para>
                    /// </summary>
                    [NameInMap("type")]
                    [Validation(Required=false)]
                    public string Type { get; set; }

                    /// <summary>
                    /// <para>The accessible URL of the input resource in the current round.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para><a href="https://cdn.example.com/uploads/cat.png">https://cdn.example.com/uploads/cat.png</a></para>
                    /// </summary>
                    [NameInMap("url")]
                    [Validation(Required=false)]
                    public string Url { get; set; }

                }

            }

            /// <summary>
            /// <para>The optional array that may contain multiple body, process, or card messages. The <c>multi_load/iframe</c> text is a cumulative snapshot. Do not repeatedly concatenate the full text of each frame. Do not always fetch only <c>messages[0]</c>.</para>
            /// </summary>
            [NameInMap("messages")]
            [Validation(Required=false)]
            public List<ChatResponseBodyDataMessages> Messages { get; set; }
            public class ChatResponseBodyDataMessages : TeaModel {
                /// <summary>
                /// <para>The optional polymorphic content, parsed based on <c>mimeType</c>. The <c>multi_load/iframe</c> content is usually a cumulative text snapshot, and subsequent frames update the current content. Process and card messages are handled according to their respective types. Do not force-cast any <c>content</c> to a string.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Image as follows [(image_waterfall_1)]</para>
                /// </summary>
                [NameInMap("content")]
                [Validation(Required=false)]
                public object Content { get; set; }

                /// <summary>
                /// <para>The optional and extensible message metadata. Body messages can provide cards through <c>multiLoad</c>. Process messages can include <c>sourceSeq</c>, <c>type</c>, <c>barTitle</c>, and <c>content</c> based on the type, which are used to associate and display the corresponding content.</para>
                /// </summary>
                [NameInMap("metaData")]
                [Validation(Required=false)]
                public ChatResponseBodyDataMessagesMetaData MetaData { get; set; }
                public class ChatResponseBodyDataMessagesMetaData : TeaModel {
                    /// <summary>
                    /// <para>The context title used to display the current process. For the processing status, see the <c>status</c> of the corresponding message.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Issue analysis</para>
                    /// </summary>
                    [NameInMap("barTitle")]
                    [Validation(Required=false)]
                    public string BarTitle { get; set; }

                    /// <summary>
                    /// <para>The data structure varies with the module type. In <c>bar/progress</c>, the thinking process uses <c>body</c>, tools and completion prompts use <c>title</c>, and materials or images retrieved during the process use <c>docs</c> and <c>images</c> respectively. For complete keys and examples, refer to the integration guide.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>{&quot;body&quot;:&quot;Analyzing the issue&quot;,&quot;status&quot;:&quot;processing&quot;}</para>
                    /// </summary>
                    [NameInMap("content")]
                    [Validation(Required=false)]
                    public object Content { get; set; }

                    /// <summary>
                    /// <para>The list of structured content associated with the body, such as image-text cards, returned by message type.</para>
                    /// </summary>
                    [NameInMap("multiLoad")]
                    [Validation(Required=false)]
                    public List<ChatResponseBodyDataMessagesMetaDataMultiLoad> MultiLoad { get; set; }
                    public class ChatResponseBodyDataMessagesMetaDataMultiLoad : TeaModel {
                        /// <summary>
                        /// <para>The optional content. The structure varies with the card type. Image-text cards may contain resources.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>{&quot;list&quot;:[{&quot;imageUrl&quot;:&quot;<a href="https://images.example.com/cat.png%22%7D%5D%7D">https://images.example.com/cat.png&quot;}]}</a></para>
                        /// </summary>
                        [NameInMap("content")]
                        [Validation(Required=false)]
                        public object Content { get; set; }

                        /// <summary>
                        /// <para>Associates with the card reference in the body. The same identifier represents the same card.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>image_waterfall_1</para>
                        /// </summary>
                        [NameInMap("sourceSeq")]
                        [Validation(Required=false)]
                        public string SourceSeq { get; set; }

                        /// <summary>
                        /// <para>Selects the card display component based on the type.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>image_waterfall</para>
                        /// </summary>
                        [NameInMap("type")]
                        [Validation(Required=false)]
                        public string Type { get; set; }

                    }

                    /// <summary>
                    /// <para>Associates updates of the same module based on the current request and <c>sourceSeq</c>. A new complete snapshot replaces the old snapshot.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>thinking-1</para>
                    /// </summary>
                    [NameInMap("sourceSeq")]
                    [Validation(Required=false)]
                    public string SourceSeq { get; set; }

                    /// <summary>
                    /// <para>The process module type, such as <c>bar_thinking</c>, <c>bar_tool</c>, <c>bar_think_finish</c>, <c>bar_ref_source_inline</c>, or <c>bar_image_inline</c>. Select the display component based on the actual type.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>bar_thinking</para>
                    /// </summary>
                    [NameInMap("type")]
                    [Validation(Required=false)]
                    public string Type { get; set; }

                }

                /// <summary>
                /// <para>The message type. Parse the body, progress, and optional signals and follow-up questions based on this value. For common types, refer to the integration guide.</para>
                /// 
                /// <b>Example:</b>
                /// <para>multi_load/iframe</para>
                /// </summary>
                [NameInMap("mimeType")]
                [Validation(Required=false)]
                public string MimeType { get; set; }

                /// <summary>
                /// <para>The optional message status, such as <c>processing</c> or <c>complete</c>. The <c>complete</c> status only ends this message and does not replace the SSE <c>event:complete</c>. Neither HTTP 200 nor a single message <c>complete</c> status is sufficient to determine the success of the entire stream.</para>
                /// 
                /// <b>Example:</b>
                /// <para>complete</para>
                /// </summary>
                [NameInMap("status")]
                [Validation(Required=false)]
                public string Status { get; set; }

            }

        }

        /// <summary>
        /// <para>The optional error object. If it appears, handle it as a failure. During the preparation phase, an error HTTP status code and JSON can be returned. For identified business errors, HTTP 200 can be retained, and an error final frame can be used after the first SSE frame is submitted. Prioritize associating with the HTTP <c>X-Request-Id</c>.</para>
        /// </summary>
        [NameInMap("error")]
        [Validation(Required=false)]
        public ChatResponseBodyError Error { get; set; }
        public class ChatResponseBodyError : TeaModel {
            /// <summary>
            /// <para>The optional error code, which can be a string or a number, indicating the specific error type of the service or agent. Programs should make judgments based on <c>code</c> rather than relying on the full text of <c>message</c>. A numeric business code of 500 does not necessarily mean the HTTP status is 500.</para>
            /// 
            /// <b>Example:</b>
            /// <para>INVALID_REQUEST</para>
            /// </summary>
            [NameInMap("code")]
            [Validation(Required=false)]
            public object Code { get; set; }

            /// <summary>
            /// <para>The description text of the business error.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Invalid request parameters</para>
            /// </summary>
            [NameInMap("message")]
            [Validation(Required=false)]
            public string Message { get; set; }

            /// <summary>
            /// <para>The business request correlation ID for failed calls, used to troubleshoot issues.</para>
            /// 
            /// <b>Example:</b>
            /// <para>req-example-001</para>
            /// </summary>
            [NameInMap("requestId")]
            [Validation(Required=false)]
            public string RequestId { get; set; }

        }

        /// <summary>
        /// <para>The optional string or numeric value. A successful business response may return the number 0. Non-zero or failure codes are treated as errors. The absence of this field does not automatically indicate a failure. You must comprehensively evaluate the error, HTTP status, and stream end frame.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("errorCode")]
        [Validation(Required=false)]
        public object ErrorCode { get; set; }

        /// <summary>
        /// <para>The description corresponding to the top-level business status code in the response.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("errorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <para>The optional business request correlation ID at the top level of the response. The POP request ID is provided by the <c>x-acs-request-id</c> response header.</para>
        /// 
        /// <b>Example:</b>
        /// <para>req-example-001</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
