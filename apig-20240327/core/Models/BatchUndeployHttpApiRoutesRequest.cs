// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class BatchUndeployHttpApiRoutesRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to undeploy the routes asynchronously. Default value: true. If this parameter is set to true, the acceptance result of the current request is returned. If this parameter is set to false, the system waits until the batch processing is complete.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("async")]
        [Validation(Required=false)]
        public bool? Async { get; set; }

        /// <summary>
        /// <para>The list of route IDs to be undeployed. You can query the IDs by calling ListHttpApiRoutes. If undeployAll is false or not specified, you must specify at least one route ID that belongs to the HTTP API. Duplicate IDs are processed only once.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;hr-cr82undlhtgr01****&quot;,&quot;hr-cr82undlhtgr02****&quot;]</para>
        /// </summary>
        [NameInMap("routeIds")]
        [Validation(Required=false)]
        public List<string> RouteIds { get; set; }

        /// <summary>
        /// <para>Specifies whether to undeploy all routes under the HTTP API. Default value: false. If this parameter is set to false, routes are selected based on routeIds. If this parameter is set to true, all routes are processed even if routeIds is specified.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("undeployAll")]
        [Validation(Required=false)]
        public bool? UndeployAll { get; set; }

    }

}
