// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.FC20230330.Models
{
    public class CreateSessionManagedIdentityConfig : TeaModel {
        /// <summary>
        /// <para>OAuth resource credential settings for the managed identity, including M2M and user-delegated OAuth options and the user identity used for user-delegated flows.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;m2mOptions&quot;:{&quot;example-m2m-provider&quot;:{&quot;scopes&quot;:[&quot;read&quot;],&quot;customParameters&quot;:{&quot;audience&quot;:&quot;<a href="https://api.example.com%22%7D%7D%7D%7D">https://api.example.com&quot;}}}}</a></para>
        /// </summary>
        [NameInMap("oauth")]
        [Validation(Required=false)]
        public CreateSessionManagedIdentityOAuthConfig Oauth { get; set; }

        /// <summary>
        /// <para>Role settings for temporary credentials. Omitted or null uses the default settings.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;failStrategy&quot;:&quot;Block&quot;,&quot;domains&quot;:[&quot;*.aliyuncs.com&quot;]}</para>
        /// </summary>
        [NameInMap("role")]
        [Validation(Required=false)]
        public CreateSessionManagedIdentityRoleConfig Role { get; set; }

        /// <summary>
        /// <para>The workload identity name used to obtain temporary credentials.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example-workload</para>
        /// </summary>
        [NameInMap("workloadIdentityName")]
        [Validation(Required=false)]
        public string WorkloadIdentityName { get; set; }

    }

}
