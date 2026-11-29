// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Appstream_center20210218.Models
{
    public class GetLatestThirdAppAccessTokenRequest : TeaModel {
        /// <summary>
        /// <para>The WyId of the user used when the token was created. It must correspond to the current account and the target cloud desktop, and cannot be replaced by a username.</para>
        /// 
        /// <b>Example:</b>
        /// <para>f1e2d3c4b5a6****</para>
        /// </summary>
        [NameInMap("AuthorizerId")]
        [Validation(Required=false)]
        public string AuthorizerId { get; set; }

        /// <summary>
        /// <para>The business channel. Valid values: Enterprise and Business. The value is case-insensitive. If omitted, the default value is Enterprise. If an empty string or any other value is explicitly passed, a parameter error is returned. This parameter does not replace user identity verification.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Enterprise</para>
        /// </summary>
        [NameInMap("BusinessChannel")]
        [Validation(Required=false)]
        public string BusinessChannel { get; set; }

        /// <summary>
        /// <para>The convenience username under the current tenant. Used when AuthorizerId is not provided or is empty.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("EndUserId")]
        [Validation(Required=false)]
        public string EndUserId { get; set; }

        /// <summary>
        /// <para>The target single cloud desktop resource. You must provide this object along with ResourceType and ResourceId when calling this operation. Pass it as a JSON object to specify only one cloud desktop. Wildcards or authorization for all cloud desktops are not supported.</para>
        /// </summary>
        [NameInMap("Resource")]
        [Validation(Required=false)]
        public GetLatestThirdAppAccessTokenRequestResource Resource { get; set; }
        public class GetLatestThirdAppAccessTokenRequestResource : TeaModel {
            /// <summary>
            /// <para>The ID of the cloud desktop specified when the token was created. You must provide a non-empty value when calling this operation, and it must be consistent with the value used during creation. Asterisks (*) are not allowed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ecd-7a8b9c0d****</para>
            /// </summary>
            [NameInMap("ResourceId")]
            [Validation(Required=false)]
            public string ResourceId { get; set; }

            /// <summary>
            /// <para>The resource type. This parameter is required when calling this operation. Set the value to DESKTOP, which indicates a cloud desktop. The value is case-insensitive.</para>
            /// 
            /// <b>Example:</b>
            /// <para>DESKTOP</para>
            /// </summary>
            [NameInMap("ResourceType")]
            [Validation(Required=false)]
            public string ResourceType { get; set; }

        }

    }

}
