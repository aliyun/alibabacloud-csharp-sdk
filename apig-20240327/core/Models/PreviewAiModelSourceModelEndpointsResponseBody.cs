// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class PreviewAiModelSourceModelEndpointsResponseBody : TeaModel {
        /// <summary>
        /// <para>The result code for the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Ok</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The preview results. Previewing does not modify model cards or publish APIs.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public PreviewAiModelSourceModelEndpointsResponseBodyData Data { get; set; }
        public class PreviewAiModelSourceModelEndpointsResponseBodyData : TeaModel {
            /// <summary>
            /// <para>Indicates whether this is a draft preview. Draft results are for display only. Re-preview after binding the model source.</para>
            /// </summary>
            [NameInMap("draft")]
            [Validation(Required=false)]
            public bool? Draft { get; set; }

            /// <summary>
            /// <para>The model endpoint preview results returned in the order of the request.</para>
            /// </summary>
            [NameInMap("items")]
            [Validation(Required=false)]
            public List<PreviewAiModelSourceModelEndpointsResponseBodyDataItems> Items { get; set; }
            public class PreviewAiModelSourceModelEndpointsResponseBodyDataItems : TeaModel {
                /// <summary>
                /// <para>The candidate endpoints added compared to the current model card.</para>
                /// </summary>
                [NameInMap("added")]
                [Validation(Required=false)]
                public List<PreviewAiModelSourceModelEndpointsResponseBodyDataItemsAdded> Added { get; set; }
                public class PreviewAiModelSourceModelEndpointsResponseBodyDataItemsAdded : TeaModel {
                    /// <summary>
                    /// <para>The conversion target path. Populated with /v1/chat/completions only during new Messages conversion.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>/v1/chat/completions</para>
                    /// </summary>
                    [NameInMap("convertTo")]
                    [Validation(Required=false)]
                    public string ConvertTo { get; set; }

                    /// <summary>
                    /// <para>The request path added relative to the current declaration of the model card.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>/v1/messages</para>
                    /// </summary>
                    [NameInMap("path")]
                    [Validation(Required=false)]
                    public string Path { get; set; }

                    /// <summary>
                    /// <para>The client-facing protocol type of the added endpoint.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>AnthropicCompatible</para>
                    /// </summary>
                    [NameInMap("type")]
                    [Validation(Required=false)]
                    public string Type { get; set; }

                }

                /// <summary>
                /// <para>The candidate endpoints available for the current model and connection. Only converted endpoints include convertTo.</para>
                /// </summary>
                [NameInMap("availablePaths")]
                [Validation(Required=false)]
                public List<PreviewAiModelSourceModelEndpointsResponseBodyDataItemsAvailablePaths> AvailablePaths { get; set; }
                public class PreviewAiModelSourceModelEndpointsResponseBodyDataItemsAvailablePaths : TeaModel {
                    /// <summary>
                    /// <para>The conversion target path. Populated with /v1/chat/completions only during new Messages conversion.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>/v1/chat/completions</para>
                    /// </summary>
                    [NameInMap("convertTo")]
                    [Validation(Required=false)]
                    public string ConvertTo { get; set; }

                    /// <summary>
                    /// <para>The request path supported by the current model and connection.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>/v1/messages</para>
                    /// </summary>
                    [NameInMap("path")]
                    [Validation(Required=false)]
                    public string Path { get; set; }

                    /// <summary>
                    /// <para>The protocol type used by the client when calling this endpoint.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>AnthropicCompatible</para>
                    /// </summary>
                    [NameInMap("type")]
                    [Validation(Required=false)]
                    public string Type { get; set; }

                }

                /// <summary>
                /// <para>The basis for capability confirmation after binding the model source. Pass expectedEndpointBasis as is when saving the new declaration. Re-preview if it expires.</para>
                /// 
                /// <b>Example:</b>
                /// <para>c3a9ef417bd28e6081f502db7a3649eaf2b804cd93a16f7e48d5b03cb7926ef1</para>
                /// </summary>
                [NameInMap("endpointBasis")]
                [Validation(Required=false)]
                public string EndpointBasis { get; set; }

                /// <summary>
                /// <para>The endpoint declaration version generated during preview. Version 2 distinguishes between native and converted calls.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("endpointSchemaVersion")]
                [Validation(Required=false)]
                public int? EndpointSchemaVersion { get; set; }

                /// <summary>
                /// <para>The invocation mode for Messages. native indicates native mode, and convert indicates conversion mode. Omitted when unavailable.</para>
                /// 
                /// <b>Example:</b>
                /// <para>convert</para>
                /// </summary>
                [NameInMap("messagesMode")]
                [Validation(Required=false)]
                public string MessagesMode { get; set; }

                /// <summary>
                /// <para>Indicates whether a declaration version upgrade or invocation mode change occurred when both the old and new declarations include Messages.</para>
                /// </summary>
                [NameInMap("messagesModeChanged")]
                [Validation(Required=false)]
                public bool? MessagesModeChanged { get; set; }

                /// <summary>
                /// <para>The reason why Messages is unavailable or connection information is pending confirmation.</para>
                /// 
                /// <b>Example:</b>
                /// <para>messages_binding_unconfirmed</para>
                /// </summary>
                [NameInMap("messagesReason")]
                [Validation(Required=false)]
                public string MessagesReason { get; set; }

                /// <summary>
                /// <para>The ID of the existing model card. Omitted when previewing by model name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>msc-d00000000000000000000</para>
                /// </summary>
                [NameInMap("modelCardId")]
                [Validation(Required=false)]
                public string ModelCardId { get; set; }

                /// <summary>
                /// <para>The name of the model.</para>
                /// 
                /// <b>Example:</b>
                /// <para>doubao-seed-2-1-lite-260915</para>
                /// </summary>
                [NameInMap("modelName")]
                [Validation(Required=false)]
                public string ModelName { get; set; }

                /// <summary>
                /// <para>The API routes that reference this model card and their statuses, used to confirm the impact of changes.</para>
                /// </summary>
                [NameInMap("references")]
                [Validation(Required=false)]
                public List<PreviewAiModelSourceModelEndpointsResponseBodyDataItemsReferences> References { get; set; }
                public class PreviewAiModelSourceModelEndpointsResponseBodyDataItemsReferences : TeaModel {
                    /// <summary>
                    /// <para>The ID of the API that references this model card.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>api-d00000000000000000000</para>
                    /// </summary>
                    [NameInMap("apiId")]
                    [Validation(Required=false)]
                    public string ApiId { get; set; }

                    /// <summary>
                    /// <para>The ID of the logical model that references this model card.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>vm-d00000000000000000000</para>
                    /// </summary>
                    [NameInMap("logicalModelId")]
                    [Validation(Required=false)]
                    public string LogicalModelId { get; set; }

                    /// <summary>
                    /// <para>The ID of the referenced model card from the model source.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>msc-d00000000000000000000</para>
                    /// </summary>
                    [NameInMap("modelCardId")]
                    [Validation(Required=false)]
                    public string ModelCardId { get; set; }

                    /// <summary>
                    /// <para>The ID of the referenced object. When objectType is LogicalModel, the value is the logical model ID.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>vm-d00000000000000000000</para>
                    /// </summary>
                    [NameInMap("objectId")]
                    [Validation(Required=false)]
                    public string ObjectId { get; set; }

                    /// <summary>
                    /// <para>The object type used to locate new LogicalModel references. Omitted for legacy API references.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>LogicalModel</para>
                    /// </summary>
                    [NameInMap("objectType")]
                    [Validation(Required=false)]
                    public string ObjectType { get; set; }

                    /// <summary>
                    /// <para>The role of the model card in the reference. SelectedModel indicates a directly selected model, Target indicates the target of a logical model, Fallback indicates a fallback model, and Service indicates a service reference.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Target</para>
                    /// </summary>
                    [NameInMap("role")]
                    [Validation(Required=false)]
                    public string Role { get; set; }

                    /// <summary>
                    /// <para>The ID of the publish route entry for the published routing that references this model card.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>route-d00000000000000000000</para>
                    /// </summary>
                    [NameInMap("routeId")]
                    [Validation(Required=false)]
                    public string RouteId { get; set; }

                    /// <summary>
                    /// <para>The ID of the corresponding service when the model is referenced through a service.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>svc-d00000000000000000000</para>
                    /// </summary>
                    [NameInMap("serviceId")]
                    [Validation(Required=false)]
                    public string ServiceId { get; set; }

                    /// <summary>
                    /// <para>The configuration state of the reference. Draft indicates a draft state, and Published indicates a published state.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Published</para>
                    /// </summary>
                    [NameInMap("state")]
                    [Validation(Required=false)]
                    public string State { get; set; }

                }

                /// <summary>
                /// <para>The endpoints declared in the current model card that are no longer available.</para>
                /// </summary>
                [NameInMap("removed")]
                [Validation(Required=false)]
                public List<PreviewAiModelSourceModelEndpointsResponseBodyDataItemsRemoved> Removed { get; set; }
                public class PreviewAiModelSourceModelEndpointsResponseBodyDataItemsRemoved : TeaModel {
                    /// <summary>
                    /// <para>The conversion target path. Populated with /v1/chat/completions only during new Messages conversion.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>/v1/chat/completions</para>
                    /// </summary>
                    [NameInMap("convertTo")]
                    [Validation(Required=false)]
                    public string ConvertTo { get; set; }

                    /// <summary>
                    /// <para>The request path declared in the model card that is no longer available.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>/v1/messages</para>
                    /// </summary>
                    [NameInMap("path")]
                    [Validation(Required=false)]
                    public string Path { get; set; }

                    /// <summary>
                    /// <para>The client protocol type originally used by the endpoint that is no longer available.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>AnthropicCompatible</para>
                    /// </summary>
                    [NameInMap("type")]
                    [Validation(Required=false)]
                    public string Type { get; set; }

                }

                /// <summary>
                /// <para>The version number of the existing model card during preview. Used for concurrency validation during updates.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("version")]
                [Validation(Required=false)]
                public long? Version { get; set; }

            }

        }

        /// <summary>
        /// <para>The description of the request processing result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>01234567-89AB-4CDE-8F01-23456789ABCD</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
