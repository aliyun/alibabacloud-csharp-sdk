// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Eds_user20210308.Models
{
    public class PrepareMcpAuthorizationShrinkRequest : TeaModel {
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
        public string ResourceShrink { get; set; }

    }

}
