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
            /// <para>Saves long-term user preferences</para>
            /// </summary>
            [NameInMap("description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The encryption mode selected when creating the memory store. If encryption is omitted, the default value is NONE, which means Key Management Service (KMS) encryption is not enabled for the memory store.</para>
            /// </summary>
            [NameInMap("encryption")]
            [Validation(Required=false)]
            public CreateMemoryStoreRequestBodyEncryption Encryption { get; set; }
            public class CreateMemoryStoreRequestBodyEncryption : TeaModel {
                /// <summary>
                /// <para>Required for the CUSTOMER_MANAGED mode. Specify a stable KMS key ID that belongs to the same account and region and has been authorized.</para>
                /// 
                /// <b>Example:</b>
                /// <para>key-example</para>
                /// </summary>
                [NameInMap("keyId")]
                [Validation(Required=false)]
                public string KeyId { get; set; }

                /// <summary>
                /// <para>The encryption mode. This parameter is required when encryption is specified. NONE indicates that resource-level KMS encryption is not enabled. Memory V2 also supports PLATFORM_MANAGED and CUSTOMER_MANAGED. The available modes depend on the workspace and deployment capabilities.</para>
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

        }

        /// <summary>
        /// <para>The client request token.</para>
        /// 
        /// <b>Example:</b>
        /// <para>memory-store-create-20260909-001</para>
        /// </summary>
        [NameInMap("clientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

    }

}
