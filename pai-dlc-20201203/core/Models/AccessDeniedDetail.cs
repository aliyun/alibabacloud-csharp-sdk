// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Pai_dlc20201203.Models
{
    public class AccessDeniedDetail : TeaModel {
        /// <summary>
        /// <b>Example:</b>
        /// <para>paidlc:GetPaiDashboard</para>
        /// </summary>
        [NameInMap("AuthAction")]
        [Validation(Required=false)]
        public string AuthAction { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>201432896739125508</para>
        /// </summary>
        [NameInMap("AuthPrincipalDisplayName")]
        [Validation(Required=false)]
        public string AuthPrincipalDisplayName { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>1204093482560110</para>
        /// </summary>
        [NameInMap("AuthPrincipalOwnerId")]
        [Validation(Required=false)]
        public string AuthPrincipalOwnerId { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>SubUser</para>
        /// </summary>
        [NameInMap("AuthPrincipalType")]
        [Validation(Required=false)]
        public string AuthPrincipalType { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>AQIBIAAA</para>
        /// </summary>
        [NameInMap("EncodedDiagnosticMessage")]
        [Validation(Required=false)]
        public string EncodedDiagnosticMessage { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>ImplicitDeny</para>
        /// </summary>
        [NameInMap("NoPermissionType")]
        [Validation(Required=false)]
        public string NoPermissionType { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>AccountLevelIdentityBasedPolicy</para>
        /// </summary>
        [NameInMap("PolicyType")]
        [Validation(Required=false)]
        public string PolicyType { get; set; }

    }

}
