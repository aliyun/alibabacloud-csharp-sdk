// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.QwenB2BChat20261127.Models
{
    public class ChatResponseBody : TeaModel {
        /// <summary>
        /// <para>After HTTP audio output is enabled, the complete JSON can return audio frames in audioFrames. When type is audio, data is Base64-encoded audio data, and last is a Boolean identifier for the final frame. When type is error, it may contain code, requestId, and message. It can be empty or omitted when no audio is available.</para>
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
            /// <para>The Base64-encoded data of the audio frame. The value for the final frame can be an empty string.</para>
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
            /// <para>The ID used to correlate audio errors with the current business request.</para>
            /// 
            /// <b>Example:</b>
            /// <para>req-example-001</para>
            /// </summary>
            [NameInMap("requestId")]
            [Validation(Required=false)]
            public string RequestId { get; set; }

            /// <summary>
            /// <para>The frame type. audio indicates an audio frame, and error indicates a processing failure.</para>
            /// 
            /// <b>Example:</b>
            /// <para>audio</para>
            /// </summary>
            [NameInMap("type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The information used to correlate response frames with the original business request and session.</para>
        /// </summary>
        [NameInMap("communication")]
        [Validation(Required=false)]
        public ChatResponseBodyCommunication Communication { get; set; }
        public class ChatResponseBodyCommunication : TeaModel {
            /// <summary>
            /// <para>The ID of the business request to which the current response belongs. When returned, it is consistent with communication.requestId in the request.</para>
            /// 
            /// <b>Example:</b>
            /// <para>req-example-001</para>
            /// </summary>
            [NameInMap("requestId")]
            [Validation(Required=false)]
            public string RequestId { get; set; }

            /// <summary>
            /// <para>The optional integer that identifies the business response frame. It can be 0 for gateway multi-frame aggregation. It does not represent a sequence number that can sort all network frames, nor is it a session or request ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("responseId")]
            [Validation(Required=false)]
            public long? ResponseId { get; set; }

            /// <summary>
            /// <para>The ID of the customer session to which the current response belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>session-example-001</para>
            /// </summary>
            [NameInMap("sessionId")]
            [Validation(Required=false)]
            public string SessionId { get; set; }

        }

        /// <summary>
        /// <para>The optional business object, with fields appearing based on the actual response. For single-frame HTTP audio responses, the data field may also be a Base64 string directly. For the complete structure of polymorphic audio, refer to the operation description. Clients must not assume that all fixed fields are always present.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public ChatResponseBodyData Data { get; set; }
        public class ChatResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The optional business debugging information, which can be omitted or null. It may contain intentLabel in supported joint debugging scenarios. Read the specific structure and return timing based on the actual response.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;intentLabel&quot;:&quot;image_search&quot;}</para>
            /// </summary>
            [NameInMap("debug")]
            [Validation(Required=false)]
            public object Debug { get; set; }

            /// <summary>
            /// <para>The optional extension information attached to the business response. inputResources is an array of processing results for the input resources in the current round. Elements may contain contentIndex, type, resourceId, url, and fileName. contentIndex is the zero-based index of the original message content array, and text blocks are also counted.</para>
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
                    /// <para>The zero-based index, counted according to the original content array, including text blocks.</para>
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
            /// <para>The optional array that may contain multiple body, process, or card messages. The multi_load/iframe text is a cumulative snapshot, and the full text is not repeatedly concatenated for each frame. Do not always retrieve only messages[0].</para>
            /// </summary>
            [NameInMap("messages")]
            [Validation(Required=false)]
            public List<ChatResponseBodyDataMessages> Messages { get; set; }
            public class ChatResponseBodyDataMessages : TeaModel {
                /// <summary>
                /// <para>The optional polymorphic content, parsed based on the mimeType. The multi_load/iframe content is typically a cumulative text snapshot, and subsequent frames update the current content. Process and card messages are handled according to their respective types. Do not force cast any content to a string.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Images are as follows [(image_waterfall_1)]</para>
                /// </summary>
                [NameInMap("content")]
                [Validation(Required=false)]
                public object Content { get; set; }

                /// <summary>
                /// <para>The optional and extensible message metadata. Body messages can provide cards through multiLoad. Process messages can include sourceSeq, type, barTitle, and content based on the type, which are used to associate and display the corresponding content.</para>
                /// </summary>
                [NameInMap("metaData")]
                [Validation(Required=false)]
                public ChatResponseBodyDataMessagesMetaData MetaData { get; set; }
                public class ChatResponseBodyDataMessagesMetaData : TeaModel {
                    /// <summary>
                    /// <para>The context title used to display the current process. For the processing status, refer to the status of the corresponding message.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Issue analysis</para>
                    /// </summary>
                    [NameInMap("barTitle")]
                    [Validation(Required=false)]
                    public string BarTitle { get; set; }

                    /// <summary>
                    /// <para>The data structure varies based on the module type. In bar/progress, the thinking process uses body, tools and completion prompts use title, and materials or images retrieved during the process use docs and images respectively. For complete keys and examples, refer to the integration guide.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>{&quot;body&quot;:&quot;Analyzing the issue&quot;,&quot;status&quot;:&quot;processing&quot;}</para>
                    /// </summary>
                    [NameInMap("content")]
                    [Validation(Required=false)]
                    public object Content { get; set; }

                    /// <summary>
                    /// <para>The list of structured content associated with the body, such as image and text cards, returned based on the message type.</para>
                    /// </summary>
                    [NameInMap("multiLoad")]
                    [Validation(Required=false)]
                    public List<ChatResponseBodyDataMessagesMetaDataMultiLoad> MultiLoad { get; set; }
                    public class ChatResponseBodyDataMessagesMetaDataMultiLoad : TeaModel {
                        /// <summary>
                        /// <para>The optional content, with a structure that varies based on the card type. Image and text cards may contain a list of resources.</para>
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
                    /// <para>Associates updates of the same module based on the current request and sourceSeq. A new complete snapshot replaces the old snapshot.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>thinking-1</para>
                    /// </summary>
                    [NameInMap("sourceSeq")]
                    [Validation(Required=false)]
                    public string SourceSeq { get; set; }

                    /// <summary>
                    /// <para>The process module type, such as bar_thinking, bar_tool, bar_think_finish, bar_ref_source_inline, or bar_image_inline. Select the display component based on the actual type.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>bar_thinking</para>
                    /// </summary>
                    [NameInMap("type")]
                    [Validation(Required=false)]
                    public string Type { get; set; }

                }

                /// <summary>
                /// <para>The message type. Parse the body, progress, optional signals, and follow-up questions based on this value. For common types, refer to the integration guide.</para>
                /// 
                /// <b>Example:</b>
                /// <para>multi_load/iframe</para>
                /// </summary>
                [NameInMap("mimeType")]
                [Validation(Required=false)]
                public string MimeType { get; set; }

                /// <summary>
                /// <para>The optional message status, such as processing or complete. The complete status only ends the current message and does not replace the SSE event:complete. An HTTP 200 status code or a single message with the complete status is not sufficient to determine the success of the entire stream.</para>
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
        /// <para>The optional error object. If it appears, treat the call as failed. During the preparation phase, an error HTTP status code and JSON can be returned. For identified business errors, HTTP 200 can be retained, and an error final frame can be used after the first SSE frame is submitted. Prioritize using the HTTP X-Request-Id for correlation.</para>
        /// </summary>
        [NameInMap("error")]
        [Validation(Required=false)]
        public ChatResponseBodyError Error { get; set; }
        public class ChatResponseBodyError : TeaModel {
            /// <summary>
            /// <para>The optional error code, which can be a string or a number, indicating the specific error type of the service or agent. Programs should make judgments based on the code and not rely on the full text of the message. A numeric business code of 500 does not necessarily mean that the HTTP status code is 500.</para>
            /// 
            /// <b>Example:</b>
            /// <para>INVALID_REQUEST</para>
            /// </summary>
            [NameInMap("code")]
            [Validation(Required=false)]
            public object Code { get; set; }

            /// <summary>
            /// <para>The descriptive text of the business error.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Invalid request parameters</para>
            /// </summary>
            [NameInMap("message")]
            [Validation(Required=false)]
            public string Message { get; set; }

            /// <summary>
            /// <para>The business request correlation ID for failed calls, used for troubleshooting.</para>
            /// 
            /// <b>Example:</b>
            /// <para>req-example-001</para>
            /// </summary>
            [NameInMap("requestId")]
            [Validation(Required=false)]
            public string RequestId { get; set; }

        }

        /// <summary>
        /// <para>The optional string or numeric value. A value of 0 indicates a successful business response. Non-zero or failure codes are treated as errors. The absence of this field does not automatically indicate a failure. You must comprehensively evaluate the error, HTTP status, and stream end frame.</para>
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
        /// <para>The optional business request correlation ID at the top level of the response. The POP request ID is provided by the x-acs-request-id response header.</para>
        /// 
        /// <b>Example:</b>
        /// <para>req-example-001</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
