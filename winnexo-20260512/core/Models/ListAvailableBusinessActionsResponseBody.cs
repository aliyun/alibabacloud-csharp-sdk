// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WinNexo20260512.Models
{
    public class ListAvailableBusinessActionsResponseBody : TeaModel {
        /// <summary>
        /// <para>Indicates whether the directory query is blocked. For related causes, see diagnostics.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("blocked")]
        [Validation(Required=false)]
        public bool? Blocked { get; set; }

        /// <summary>
        /// <para>The response status code of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The list of diagnostic information for the directory query.</para>
        /// </summary>
        [NameInMap("diagnostics")]
        [Validation(Required=false)]
        public List<ListAvailableBusinessActionsResponseBodyDiagnostics> Diagnostics { get; set; }
        public class ListAvailableBusinessActionsResponseBodyDiagnostics : TeaModel {
            /// <summary>
            /// <para>The handling hint corresponding to the diagnostic reason.</para>
            /// 
            /// <b>Example:</b>
            /// <para>The business action directory is temporarily unavailable. Try again later</para>
            /// </summary>
            [NameInMap("hint")]
            [Validation(Required=false)]
            public string Hint { get; set; }

            /// <summary>
            /// <para>The diagnostic reason code.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SOURCE_READ_FAILED</para>
            /// </summary>
            [NameInMap("reasonCode")]
            [Validation(Required=false)]
            public string ReasonCode { get; set; }

        }

        /// <summary>
        /// <para>The list of available business actions on the current page.</para>
        /// </summary>
        [NameInMap("items")]
        [Validation(Required=false)]
        public List<ListAvailableBusinessActionsResponseBodyItems> Items { get; set; }
        public class ListAvailableBusinessActionsResponseBodyItems : TeaModel {
            /// <summary>
            /// <para>The business action ID. After the action is selected, it is sent along with the published version and name in the chat message.</para>
            /// 
            /// <b>Example:</b>
            /// <para>208</para>
            /// </summary>
            [NameInMap("actionId")]
            [Validation(Required=false)]
            public string ActionId { get; set; }

            /// <summary>
            /// <para>The feature description of the business action.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Modify the follow-up status of a specified customer</para>
            /// </summary>
            [NameInMap("description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>Indicates whether the business action matches the specified digital employees. Matched items are displayed first.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("matched")]
            [Validation(Required=false)]
            public bool? Matched { get; set; }

            /// <summary>
            /// <para>The name of the business action. After the action is selected, it is sent along with the action ID and published version in the chat message.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Update customer follow-up status</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The list of operation types included in the business action.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;data_modify&quot;, &quot;mcp&quot;]</para>
            /// </summary>
            [NameInMap("operationKinds")]
            [Validation(Required=false)]
            public List<string> OperationKinds { get; set; }

            /// <summary>
            /// <para>The published version of the business action. After the action is selected, it is sent along with the action ID and name in the chat message.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("publishedVersion")]
            [Validation(Required=false)]
            public long? PublishedVersion { get; set; }

            /// <summary>
            /// <para>The matching rank value of the business action.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("rank")]
            [Validation(Required=false)]
            public long? Rank { get; set; }

            /// <summary>
            /// <para>The list of target object type references for the business action.</para>
            /// </summary>
            [NameInMap("targetRefs")]
            [Validation(Required=false)]
            public List<ListAvailableBusinessActionsResponseBodyItemsTargetRefs> TargetRefs { get; set; }
            public class ListAvailableBusinessActionsResponseBodyItemsTargetRefs : TeaModel {
                /// <summary>
                /// <para>The name of the object graph to which the target object type belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>sales</para>
                /// </summary>
                [NameInMap("graphName")]
                [Validation(Required=false)]
                public string GraphName { get; set; }

                /// <summary>
                /// <para>The name of the target object type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>customer</para>
                /// </summary>
                [NameInMap("objectTypeName")]
                [Validation(Required=false)]
                public string ObjectTypeName { get; set; }

            }

        }

        /// <summary>
        /// <para>The response message of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The page number of the returned results.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("page")]
        [Validation(Required=false)]
        public long? Page { get; set; }

        /// <summary>
        /// <para>The number of items per page for the returned results.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("pageSize")]
        [Validation(Required=false)]
        public long? PageSize { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request, which is used to locate the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>019FF406-1B10-0065-A97D-2D1920C2A03D</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of business actions that meet the query conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("total")]
        [Validation(Required=false)]
        public long? Total { get; set; }

    }

}
