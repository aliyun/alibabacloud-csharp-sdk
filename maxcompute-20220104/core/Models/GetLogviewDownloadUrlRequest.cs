// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetLogviewDownloadUrlRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to use the OSS VPC endpoint to generate the download link. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>false: The default OSS endpoint is used.</description></item>
        /// <item><description>true: The OSS VPC endpoint configured on the server is used. The download client must have network access to this endpoint.
        /// Default value: false. If this parameter is set to true and the server does not have an OSS VPC endpoint configured, link generation fails and does not automatically fall back.</description></item>
        /// </list>
        /// </summary>
        [NameInMap("useVpcEndpoint")]
        [Validation(Required=false)]
        public bool? UseVpcEndpoint { get; set; }

    }

}
