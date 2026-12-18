// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class HttpRouteSystemParameters : TeaModel {
        /// <summary>
        /// <para>The mappings written to the headers of backend requests.</para>
        /// </summary>
        [NameInMap("headerParameters")]
        [Validation(Required=false)]
        public List<HttpRouteSystemParameterMapping> HeaderParameters { get; set; }

        /// <summary>
        /// <para>The mappings written to the query parameters of backend requests.</para>
        /// </summary>
        [NameInMap("queryParameters")]
        [Validation(Required=false)]
        public List<HttpRouteSystemParameterMapping> QueryParameters { get; set; }

    }

}
