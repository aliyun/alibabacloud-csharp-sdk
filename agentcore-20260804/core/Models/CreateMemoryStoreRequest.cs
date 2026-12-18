// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class CreateMemoryStoreRequest : TeaModel {
        /// <summary>
        /// <para>The request to create a memory store.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public CreateMemoryStoreRequestBody Body { get; set; }
        public class CreateMemoryStoreRequestBody : TeaModel {
            /// <summary>
            /// <para>The description of the memory store. The description can be up to 1,024 characters in length.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Used to store long-term user preferences</para>
            /// </summary>
            [NameInMap("description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The data encryption settings.</para>
            /// </summary>
            [NameInMap("encryption")]
            [Validation(Required=false)]
            public CreateMemoryStoreRequestBodyEncryption Encryption { get; set; }
            public class CreateMemoryStoreRequestBodyEncryption : TeaModel {
                /// <summary>
                /// <para>The customer key ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>key-example</para>
                /// </summary>
                [NameInMap("keyId")]
                [Validation(Required=false)]
                public string KeyId { get; set; }

                /// <summary>
                /// <para>The encryption mode.</para>
                /// 
                /// <b>Example:</b>
                /// <para>NONE</para>
                /// </summary>
                [NameInMap("mode")]
                [Validation(Required=false)]
                public string Mode { get; set; }

            }

            /// <summary>
            /// <para>The custom extraction instructions. The instructions can be up to 4,096 characters in length.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Extract only long-term preferences explicitly expressed by the user</para>
            /// </summary>
            [NameInMap("extractInstructions")]
            [Validation(Required=false)]
            public string ExtractInstructions { get; set; }

            /// <summary>
            /// <para>The name of the memory store. The name must be 1 to 64 characters in length and can contain only lowercase letters, digits, and hyphens (-). The name cannot be modified after creation.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>customer-memory</para>
            /// </summary>
            [NameInMap("memoryStoreName")]
            [Validation(Required=false)]
            public string MemoryStoreName { get; set; }

            /// <summary>
            /// <para>Optional. Select an AgentLoop AgentSpace in the same region as the memory store. The system continuously imports trajectories in the background based on the configuration.</para>
            /// </summary>
            [NameInMap("source")]
            [Validation(Required=false)]
            public CreateMemoryStoreRequestBodySource Source { get; set; }
            public class CreateMemoryStoreRequestBodySource : TeaModel {
                /// <summary>
                /// <para>Required when source is specified. Select an AgentLoop AgentSpace and trajectory filter conditions.</para>
                /// </summary>
                [NameInMap("resource")]
                [Validation(Required=false)]
                public CreateMemoryStoreRequestBodySourceResource Resource { get; set; }
                public class CreateMemoryStoreRequestBodySourceResource : TeaModel {
                    /// <summary>
                    /// <para>Specifies an exact match for the primary agent name. If this parameter is omitted or an empty array is passed, all agents are imported.</para>
                    /// </summary>
                    [NameInMap("agentIds")]
                    [Validation(Required=false)]
                    public List<string> AgentIds { get; set; }

                    /// <summary>
                    /// <para>Matches any agent name in the trajectory. If this parameter is omitted or an empty array is passed, all agents are matched.</para>
                    /// </summary>
                    [NameInMap("agentNames")]
                    [Validation(Required=false)]
                    public List<string> AgentNames { get; set; }

                    /// <summary>
                    /// <para>Required when source is specified. Enter the name of the AgentLoop space to which the source belongs. The space must be in the same region as the workspace to which the memory store belongs. The system resolves the trajectory storage location in the background.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>support-demo</para>
                    /// </summary>
                    [NameInMap("agentSpace")]
                    [Validation(Required=false)]
                    public string AgentSpace { get; set; }

                    /// <summary>
                    /// <para>The start time for reading trajectories based on the trajectory reception time, in ISO 8601 format. If this parameter is omitted, the import starts from the creation time of the memory store.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>2026-12-02T06:00:00Z</para>
                    /// </summary>
                    [NameInMap("beginTime")]
                    [Validation(Required=false)]
                    public string BeginTime { get; set; }

                    /// <summary>
                    /// <para>A non-negative integer. If this parameter is omitted, no limit is applied.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>3</para>
                    /// </summary>
                    [NameInMap("minStepCount")]
                    [Validation(Required=false)]
                    public int? MinStepCount { get; set; }

                    /// <summary>
                    /// <para>Matches any service name. A trailing asterisk (*) is supported in the name. If this parameter is omitted or an empty array is passed, all services are matched.</para>
                    /// </summary>
                    [NameInMap("serviceNames")]
                    [Validation(Required=false)]
                    public List<string> ServiceNames { get; set; }

                }

                /// <summary>
                /// <para>Required when source is specified. Set the value to TRAJECTORY, which indicates that AgentLoop trajectories are imported.</para>
                /// 
                /// <b>Example:</b>
                /// <para>TRAJECTORY</para>
                /// </summary>
                [NameInMap("type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

        }

        /// <summary>
        /// <para>The client token.</para>
        /// 
        /// <b>Example:</b>
        /// <para>memory-store-create-20260909-001</para>
        /// </summary>
        [NameInMap("clientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

    }

}
