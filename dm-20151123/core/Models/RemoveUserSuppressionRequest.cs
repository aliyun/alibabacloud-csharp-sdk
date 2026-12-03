// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dm20151123.Models
{
    public class RemoveUserSuppressionRequest : TeaModel {
        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The IDs of the invalid addresses.</para>
        /// <para>Separate multiple values with commas (,).</para>
        /// <para>You can call the ListUserSuppression operation to obtain the suppression ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>59511</para>
        /// </summary>
        [NameInMap("SuppressionIds")]
        [Validation(Required=false)]
        public string SuppressionIds { get; set; }

    }

}
