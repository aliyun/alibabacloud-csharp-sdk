// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WinNexo20260512.Models
{
    public class CreatePersonalAlidingKnowledgeBaseRequest : TeaModel {
        /// <summary>
        /// <para>The platform application token issued by the console. If provided, the operation is performed as the user specified by opsUserId or opsUserCode.</para>
        /// 
        /// <b>Example:</b>
        /// <para>wn_app_xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx</para>
        /// </summary>
        [NameInMap("appToken")]
        [Validation(Required=false)]
        public string AppToken { get; set; }

        /// <summary>
        /// <para>The directory ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>exampleDirectoryId</para>
        /// </summary>
        [NameInMap("directoryId")]
        [Validation(Required=false)]
        public string DirectoryId { get; set; }

        /// <summary>
        /// <para>The display name of the knowledge base. If not provided, it is automatically populated with the root node name retrieved from the remote end.</para>
        /// 
        /// <b>Example:</b>
        /// <para>string_value</para>
        /// </summary>
        [NameInMap("kbName")]
        [Validation(Required=false)]
        public string KbName { get; set; }

        /// <summary>
        /// <para>The publicly accessible URL of the DingTalk knowledge base.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://example.com/winnexo/resource">https://example.com/winnexo/resource</a></para>
        /// </summary>
        [NameInMap("kbUrl")]
        [Validation(Required=false)]
        public string KbUrl { get; set; }

        /// <summary>
        /// <para>The object bindings.</para>
        /// </summary>
        [NameInMap("objectBindings")]
        [Validation(Required=false)]
        public List<CreatePersonalAlidingKnowledgeBaseRequestObjectBindings> ObjectBindings { get; set; }
        public class CreatePersonalAlidingKnowledgeBaseRequestObjectBindings : TeaModel {
            /// <summary>
            /// <para>The ID of the recommended item. The value can be a <b>feedId</b> or a micro-app ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2676</para>
            /// </summary>
            [NameInMap("objectId")]
            [Validation(Required=false)]
            public string ObjectId { get; set; }

            /// <summary>
            /// <para>The advanced field type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>table</para>
            /// </summary>
            [NameInMap("objectType")]
            [Validation(Required=false)]
            public string ObjectType { get; set; }

        }

        /// <summary>
        /// <para>The name of the digital employee, which is the operating object name. This parameter is optional.</para>
        /// 
        /// <b>Example:</b>
        /// <para>string_value</para>
        /// </summary>
        [NameInMap("operatingObjectName")]
        [Validation(Required=false)]
        public string OperatingObjectName { get; set; }

        /// <summary>
        /// <para>The proxy user identifier, which corresponds to the identifier configured in the application credentials, such as winnexo_uid, source_uid, or user attribute code. Pass either this parameter or opsUserId. If both are passed, opsUserId takes precedence.</para>
        /// 
        /// <b>Example:</b>
        /// <para>alice</para>
        /// </summary>
        [NameInMap("opsUserCode")]
        [Validation(Required=false)]
        public string OpsUserCode { get; set; }

        /// <summary>
        /// <para>The proxy user identifier, which corresponds to the identifier configured in the application credentials, such as winnexo_uid, source_uid, or user attribute code. Pass either this parameter or opsUserCode. If both are passed, opsUserId takes precedence.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10001</para>
        /// </summary>
        [NameInMap("opsUserId")]
        [Validation(Required=false)]
        public string OpsUserId { get; set; }

        /// <summary>
        /// <para>The list of JSON strings for resource tags applied to all child sources created during knowledge base synchronization.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;Important&quot;,&quot;Knowledge base&quot;]</para>
        /// </summary>
        [NameInMap("sourceTags")]
        [Validation(Required=false)]
        public string SourceTags { get; set; }

        /// <summary>
        /// <para>The synchronization settings.</para>
        /// </summary>
        [NameInMap("syncConfig")]
        [Validation(Required=false)]
        public CreatePersonalAlidingKnowledgeBaseRequestSyncConfig SyncConfig { get; set; }
        public class CreatePersonalAlidingKnowledgeBaseRequestSyncConfig : TeaModel {
            /// <summary>
            /// <para>The cron expression for the timed scheduling node.</para>
            /// 
            /// <b>Example:</b>
            /// <para>string_value</para>
            /// </summary>
            [NameInMap("cron")]
            [Validation(Required=false)]
            public string Cron { get; set; }

            /// <summary>
            /// <para>Specifies whether to <b>enable or disable</b> the feature.</para>
            /// 
            /// <b>Example:</b>
            /// <para>False</para>
            /// </summary>
            [NameInMap("enabled")]
            [Validation(Required=false)]
            public bool? Enabled { get; set; }

        }

        /// <summary>
        /// <para>The tenant ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PiPklI1iSRTm6VFFqlY9VzbgiEiE</para>
        /// </summary>
        [NameInMap("tenantId")]
        [Validation(Required=false)]
        public string TenantId { get; set; }

    }

}
