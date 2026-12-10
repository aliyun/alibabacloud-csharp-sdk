// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ims20190815.Models
{
    public class RemoveClientIdFromOIDCProviderRequest : TeaModel {
        /// <summary>
        /// <para>The specified client ID.</para>
        /// <para>Format: The value can contain letters, digits, and the following special characters: <c>.-_:/</c>. It cannot start with a special character.</para>
        /// <para>Length: The value can be up to 128 characters in length.</para>
        /// <para>The <c>ClientId</c> must be bound to the OIDC IdP specified by <c>OIDCProviderName</c>. If the client ID is not bound, call <c>CreateOIDCProvider</c> and set <c>ClientIds</c>, or call <c>AddClientIdToOIDCProvider</c> to bind the client ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>498469743454717****</para>
        /// </summary>
        [NameInMap("ClientId")]
        [Validation(Required=false)]
        public string ClientId { get; set; }

        /// <summary>
        /// <para>The name of the existing OIDC IdP to which the target <c>ClientId</c> is bound. If the OIDC IdP is not created or the client ID is not bound, call <c>CreateOIDCProvider</c> and set <c>ClientIds</c>, or call <c>AddClientIdToOIDCProvider</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>TestOIDCProvider</para>
        /// </summary>
        [NameInMap("OIDCProviderName")]
        [Validation(Required=false)]
        public string OIDCProviderName { get; set; }

    }

}
