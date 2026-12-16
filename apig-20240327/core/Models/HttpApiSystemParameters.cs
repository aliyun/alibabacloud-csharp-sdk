// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class HttpApiSystemParameters : TeaModel {
        /// <summary>
        /// <para>The backend request header system parameters. If name is omitted or is an empty string, the default name for the source is used.</para>
        /// </summary>
        [NameInMap("headerParameters")]
        [Validation(Required=false)]
        public List<HttpApiSystemParameterMapping> HeaderParameters { get; set; }

        /// <summary>
        /// <para>The backend request query system parameters. If name is omitted or is an empty string, the default name for the source is used.</para>
        /// </summary>
        [NameInMap("queryParameters")]
        [Validation(Required=false)]
        public List<HttpApiSystemParameterMapping> QueryParameters { get; set; }

    }

}
