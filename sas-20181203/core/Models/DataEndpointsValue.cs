// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DataEndpointsValue : TeaModel {
        /// <summary>
        /// <para>The shared public network access endpoint domain name, which is used to call the service API of the management center over the Internet.</para>
        /// 
        /// <b>Example:</b>
        /// <para>tds.cn-hangzhou.aliyuncs.com</para>
        /// </summary>
        [NameInMap("ShareEndpoint")]
        [Validation(Required=false)]
        public string ShareEndpoint { get; set; }

        /// <summary>
        /// <para>The VPC internal network access endpoint domain name, which is used to call the service API of the management center from the VPC internal network. This endpoint is paired with the ShareEndpoint.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vpc-endpoint.example.com</para>
        /// </summary>
        [NameInMap("VpcEndpoint")]
        [Validation(Required=false)]
        public string VpcEndpoint { get; set; }

    }

}
