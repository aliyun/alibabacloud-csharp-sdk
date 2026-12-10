// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetLogviewTableDownloadUrlRequest : TeaModel {
        /// <summary>
        /// <para>The JSON string of extended parameters. Both keys and values are strings. You can use the version key to specify the version of the LogView table data.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;version&quot;:&quot;detail&quot;}</para>
        /// </summary>
        [NameInMap("extendParams")]
        [Validation(Required=false)]
        public string ExtendParams { get; set; }

        /// <summary>
        /// <para>Specifies whether to generate a VPC download URL. A value of true indicates that a VPC endpoint is used. Default value: false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("useVpcEndpoint")]
        [Validation(Required=false)]
        public bool? UseVpcEndpoint { get; set; }

    }

}
