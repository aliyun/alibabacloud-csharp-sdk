// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Imm20200930.Models
{
    public class CredentialConfig : TeaModel {
        /// <summary>
        /// <para>The list of authorization chains. All roles in the array must be granted the <c>sts:AssumeRole</c> permission. Only the last role in the array requires additional permissions for actual access, such as read and write permissions on OSS. You can grant permissions in the Resource Access Management (RAM) console.</para>
        /// </summary>
        [NameInMap("Chain")]
        [Validation(Required=false)]
        public List<CredentialConfigChain> Chain { get; set; }
        public class CredentialConfigChain : TeaModel {
            /// <summary>
            /// <para>The ID of the account that provides authorization.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10232100246xxxxx</para>
            /// </summary>
            [NameInMap("AssumeRoleFor")]
            [Validation(Required=false)]
            public string AssumeRoleFor { get; set; }

            /// <summary>
            /// <para>The RAM role that is allowed to be assumed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>AliyunOSSRole</para>
            /// </summary>
            [NameInMap("Role")]
            [Validation(Required=false)]
            public string Role { get; set; }

            /// <summary>
            /// <para>The role type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>user: Alibaba Cloud account.</description></item>
            /// <item><description>service: Alibaba Cloud service.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>user</para>
            /// </summary>
            [NameInMap("RoleType")]
            [Validation(Required=false)]
            public string RoleType { get; set; }

        }

        /// <summary>
        /// <para>The access policy required for the role specified by the ServiceRole parameter, such as a policy that allows access to OSS. This parameter is optional.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Statement&quot;: [{&quot;Action&quot;: &quot;oss:<em>&quot;,&quot;Effect&quot;: &quot;Allow&quot;,&quot;Resource&quot;: &quot;</em>&quot;}],&quot;Version&quot;: &quot;1&quot;}</para>
        /// </summary>
        [NameInMap("Policy")]
        [Validation(Required=false)]
        public string Policy { get; set; }

        /// <summary>
        /// <para>The service role. The account that calls the IMM API operation must create a role that has the <c>sts:AssumeRole</c> permission. You can configure the role in the Resource Access Management (RAM) console.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AliyunSTSAssumeForIMMServiceRole</para>
        /// </summary>
        [NameInMap("ServiceRole")]
        [Validation(Required=false)]
        public string ServiceRole { get; set; }

    }

}
