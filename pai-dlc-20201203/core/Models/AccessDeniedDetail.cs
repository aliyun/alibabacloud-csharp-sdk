// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Pai_dlc20201203.Models
{
    public class AccessDeniedDetail : TeaModel {
        /// <summary>
        /// <para>The denied RAM action.</para>
        /// 
        /// <b>Example:</b>
        /// <para>paidlc:GetPaiDashboard</para>
        /// </summary>
        [NameInMap("AuthAction")]
        [Validation(Required=false)]
        public string AuthAction { get; set; }

        /// <summary>
        /// <para>The display name of the authentication principal.</para>
        /// 
        /// <b>Example:</b>
        /// <para>201432896739125508</para>
        /// </summary>
        [NameInMap("AuthPrincipalDisplayName")]
        [Validation(Required=false)]
        public string AuthPrincipalDisplayName { get; set; }

        /// <summary>
        /// <para>The Alibaba Cloud account ID of the authentication principal.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1204093482560110</para>
        /// </summary>
        [NameInMap("AuthPrincipalOwnerId")]
        [Validation(Required=false)]
        public string AuthPrincipalOwnerId { get; set; }

        /// <summary>
        /// <para>The authentication principal type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SubUser</para>
        /// </summary>
        [NameInMap("AuthPrincipalType")]
        [Validation(Required=false)]
        public string AuthPrincipalType { get; set; }

        /// <summary>
        /// <para>The encoded diagnostic message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AQIBIAAA</para>
        /// </summary>
        [NameInMap("EncodedDiagnosticMessage")]
        [Validation(Required=false)]
        public string EncodedDiagnosticMessage { get; set; }

        /// <summary>
        /// <para>The permission denial type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ImplicitDeny</para>
        /// </summary>
        [NameInMap("NoPermissionType")]
        [Validation(Required=false)]
        public string NoPermissionType { get; set; }

        /// <summary>
        /// <para>The hit policy type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AccountLevelIdentityBasedPolicy</para>
        /// </summary>
        [NameInMap("PolicyType")]
        [Validation(Required=false)]
        public string PolicyType { get; set; }

    }

}
