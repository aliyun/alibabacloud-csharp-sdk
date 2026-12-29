// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class UpdateIdentityProviderSCIMRequest : TeaModel {
        /// <summary>
        /// <para>Submit business parameters as described in this operation. The body parameters of public APIs are mapped to backend wrappers by the gateway. Do not mix them with direct backend body wrappers.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public UpdateIdentityProviderSCIMRequestBody Body { get; set; }
        public class UpdateIdentityProviderSCIMRequestBody : TeaModel {
            /// <summary>
            /// <para>When switching methods, set this parameter to JIT or SCIM based on the conflict prompt. You must also pass syncEnabled=false and confirmation. Omit this parameter for normal disabling to retain existing users.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SCIM</para>
            /// </summary>
            [NameInMap("clearSource")]
            [Validation(Required=false)]
            public string ClearSource { get; set; }

            /// <summary>
            /// <para>Pass the summary from the conflict prompt only after confirming deletion. If the user set changes, you must confirm again. Submit the target configuration only after the cleanup task succeeds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef</para>
            /// </summary>
            [NameInMap("confirmation")]
            [Validation(Required=false)]
            public string Confirmation { get; set; }

            /// <summary>
            /// <para>Do not set this parameter to true during CustomSSO initialization. You can only update this parameter later by calling UpdateIdentityProviderSCIM. Determine the result based on operationStatus.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("syncEnabled")]
            [Validation(Required=false)]
            public bool? SyncEnabled { get; set; }

        }

    }

}
