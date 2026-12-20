// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Eds_user20210308.Models
{
    public class PrepareMcpAuthorizationRequest : TeaModel {
        /// <summary>
        /// <para>The business channel. Valid values: ENTERPRISE and BUSINESS. Default value: ENTERPRISE.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ENTERPRISE</para>
        /// </summary>
        [NameInMap("BusinessChannel")]
        [Validation(Required=false)]
        public string BusinessChannel { get; set; }

        /// <summary>
        /// <para>The ID of the end user. If the user does not exist, automatic creation of a convenience account is performed.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>user01</para>
        /// </summary>
        [NameInMap("EndUserId")]
        [Validation(Required=false)]
        public string EndUserId { get; set; }

        /// <summary>
        /// <para>The validity period of the token, in seconds. Default value: 15552000 (180 days). Valid values: 1 to 15552000.</para>
        /// 
        /// <b>Example:</b>
        /// <para>15552000</para>
        /// </summary>
        [NameInMap("Expiration")]
        [Validation(Required=false)]
        public int? Expiration { get; set; }

        /// <summary>
        /// <para>The authorized resource. Currently, only a single cloud desktop pool (DESKTOP_GROUP) is supported.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Resource")]
        [Validation(Required=false)]
        public PrepareMcpAuthorizationRequestResource Resource { get; set; }
        public class PrepareMcpAuthorizationRequestResource : TeaModel {
            /// <summary>
            /// <para>The resource ID, which is the cloud desktop pool ID.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dg-2i8qxpv6t1a03****</para>
            /// </summary>
            [NameInMap("ResourceId")]
            [Validation(Required=false)]
            public string ResourceId { get; set; }

            /// <summary>
            /// <para>The resource type. Currently, only DESKTOP_GROUP is supported.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>DESKTOP_GROUP</para>
            /// </summary>
            [NameInMap("ResourceType")]
            [Validation(Required=false)]
            public string ResourceType { get; set; }

        }

    }

}
