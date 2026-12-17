// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DataEndpointsValue : TeaModel {
        /// <summary>
        /// <b>Example:</b>
        /// <para>tds.cn-hangzhou.aliyuncs.com</para>
        /// </summary>
        [NameInMap("ShareEndpoint")]
        [Validation(Required=false)]
        public string ShareEndpoint { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>vpc-endpoint.example.com</para>
        /// </summary>
        [NameInMap("VpcEndpoint")]
        [Validation(Required=false)]
        public string VpcEndpoint { get; set; }

    }

}
