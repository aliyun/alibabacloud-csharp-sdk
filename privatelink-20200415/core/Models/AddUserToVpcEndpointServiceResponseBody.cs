// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Privatelink20200415.Models
{
    public class AddUserToVpcEndpointServiceResponseBody : TeaModel {
        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0ED8D006-F706-4D23-88ED-E11ED28DCAC0</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The service whitelist in ARN format that is added in this authorization.</para>
        /// 
        /// <b>Example:</b>
        /// <para>acs:ram:<em>::</em></para>
        /// </summary>
        [NameInMap("userARN")]
        [Validation(Required=false)]
        public string UserARN { get; set; }

        /// <summary>
        /// <para>The service whitelist in UID format that is added in this authorization.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12345678</para>
        /// </summary>
        [NameInMap("userId")]
        [Validation(Required=false)]
        public long? UserId { get; set; }

    }

}
