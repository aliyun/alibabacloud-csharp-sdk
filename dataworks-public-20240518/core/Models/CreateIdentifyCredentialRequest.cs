// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class CreateIdentifyCredentialRequest : TeaModel {
        /// <summary>
        /// <para>Required when creating an identity credential. You must specify <c>UserId</c> (the DataWorks user ID of the target user), <c>UserType</c>, and <c>DataSource</c>. In <c>DataSource</c>, <c>Type</c>, <c>Role</c>, <c>UserName</c>, <c>Password</c>, and <c>InstanceId</c> are required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///   &quot;UserId&quot;: &quot;1234567890123456&quot;,
        ///   &quot;UserType&quot;: &quot;SubAccount&quot;,
        ///   &quot;DataSource&quot;: {
        ///     &quot;Type&quot;: &quot;starrocks&quot;,
        ///     &quot;Role&quot;: &quot;RegularUser&quot;,
        ///     &quot;UserName&quot;: &quot;example_user&quot;,
        ///     &quot;Password&quot;: &quot;Example-Password-123!&quot;,
        ///     &quot;InstanceId&quot;: &quot;710000000001&quot;
        ///   }
        /// }</para>
        /// </summary>
        [NameInMap("IdentifyCredential")]
        [Validation(Required=false)]
        public IdentifyCredential IdentifyCredential { get; set; }

    }

}
