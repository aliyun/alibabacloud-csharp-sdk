// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeBinarySecurityPolicyRequest : TeaModel {
        /// <summary>
        /// <para>The policy name.</para>
        /// <remarks>
        /// <para>Note: This parameter is actually required. If it is not provided, the API returns an InvalidParam (HTTP 400) error with the error message &quot;The parameter Name should not be empty&quot;.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>policy-auto-5patxz</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The source IP address of the request. You do not need to specify this parameter because the system automatically retrieves the value.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1.2.XXX.XXX</para>
        /// </summary>
        [NameInMap("SourceIp")]
        [Validation(Required=false)]
        public string SourceIp { get; set; }

    }

}
