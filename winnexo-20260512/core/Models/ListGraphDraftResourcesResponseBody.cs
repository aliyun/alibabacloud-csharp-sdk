// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WinNexo20260512.Models
{
    public class ListGraphDraftResourcesResponseBody : TeaModel {
        /// <summary>
        /// <para>The status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The list of MCP cards.</para>
        /// </summary>
        [NameInMap("items")]
        [Validation(Required=false)]
        public List<ListGraphDraftResourcesResponseBodyItems> Items { get; set; }
        public class ListGraphDraftResourcesResponseBodyItems : TeaModel {
            /// <summary>
            /// <para>The hash of the draft content itself. The value is a 64-character SHA-256 hexadecimal string.</para>
            /// 
            /// <b>Example:</b>
            /// <para>e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855</para>
            /// </summary>
            [NameInMap("baseContentHash")]
            [Validation(Required=false)]
            public string BaseContentHash { get; set; }

            /// <summary>
            /// <para>The version number of the active schema on which the draft is based.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1.2.0</para>
            /// </summary>
            [NameInMap("baseSchemaVersion")]
            [Validation(Required=false)]
            public string BaseSchemaVersion { get; set; }

            /// <summary>
            /// <para>The unique ID of the draft change, which is referenced when revoking or publishing the draft.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>401001</para>
            /// </summary>
            [NameInMap("draftChangeId")]
            [Validation(Required=false)]
            public long? DraftChangeId { get; set; }

            /// <summary>
            /// <para>The online content hash on which the draft was based when it was saved, which serves as the starting point of the draft. The value is a 64-character SHA-256 hexadecimal string.</para>
            /// 
            /// <b>Example:</b>
            /// <para>a591a6d40bf420404a011733cfb7b190d62c65bf0bcda32b57b277d9ad9f146e</para>
            /// </summary>
            [NameInMap("draftContentHash")]
            [Validation(Required=false)]
            public string DraftContentHash { get; set; }

            /// <summary>
            /// <para>The edit mode. The current implementation is always YAML, which corresponds to sourceType.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ADVANCED</para>
            /// </summary>
            [NameInMap("editMode")]
            [Validation(Required=false)]
            public string EditMode { get; set; }

            /// <summary>
            /// <para>The actual publishing effect relative to the current online state. After a draft is saved, the online graph may have changed, and the operation intent is adjusted based on the current online state.</para>
            /// 
            /// <b>Example:</b>
            /// <para>UPDATE</para>
            /// </summary>
            [NameInMap("effectiveOperation")]
            [Validation(Required=false)]
            public string EffectiveOperation { get; set; }

            /// <summary>
            /// <para>The element type. Only text is supported.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>indicator</para>
            /// </summary>
            [NameInMap("elementType")]
            [Validation(Required=false)]
            public string ElementType { get; set; }

            /// <summary>
            /// <para>The creation time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-09-07T09:00:00+00:00</para>
            /// </summary>
            [NameInMap("gmtCreate")]
            [Validation(Required=false)]
            public string GmtCreate { get; set; }

            /// <summary>
            /// <para>The update time in ISO 8601 format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-09-08T10:30:00+00:00</para>
            /// </summary>
            [NameInMap("gmtModified")]
            [Validation(Required=false)]
            public string GmtModified { get; set; }

            /// <summary>
            /// <para>Specifies whether the draft baseline has expired. If the online content hash when the draft was saved is inconsistent with the current active content hash, the value is true, which indicates an ONLINE_CHANGED risk during publishing. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true: The draft baseline has expired.</description></item>
            /// <item><description>false: The draft baseline has not expired.</description></item>
            /// </list>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("hasOnlineChanged")]
            [Validation(Required=false)]
            public bool? HasOnlineChanged { get; set; }

            /// <summary>
            /// <para>The operation type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>UPDATE</para>
            /// </summary>
            [NameInMap("operationType")]
            [Validation(Required=false)]
            public string OperationType { get; set; }

            /// <summary>
            /// <para>The resource name in the agent runtime.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>customer_contract_amount</para>
            /// </summary>
            [NameInMap("resourceName")]
            [Validation(Required=false)]
            public string ResourceName { get; set; }

            /// <summary>
            /// <para>The resource type.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>element</para>
            /// </summary>
            [NameInMap("resourceType")]
            [Validation(Required=false)]
            public string ResourceType { get; set; }

            /// <summary>
            /// <para>The aggregated JSON text of online risks, including risk_code and risk_message. If no risk exists, the value is null.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;risk_code&quot;: &quot;ONLINE_CHANGED&quot;, &quot;risk_message&quot;: &quot;The online content has changed&quot;}</para>
            /// </summary>
            [NameInMap("risk")]
            [Validation(Required=false)]
            public string Risk { get; set; }

            /// <summary>
            /// <para>The skill source type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>YAML</para>
            /// </summary>
            [NameInMap("sourceType")]
            [Validation(Required=false)]
            public string SourceType { get; set; }

        }

        /// <summary>
        /// <para>The message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ok</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>019FF406-1B10-0065-A97D-2D1920C2A03D</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
